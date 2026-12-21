using System.IO;
using System.Net;
using System.Text;

namespace Duckie.Services;

internal sealed partial class LocalProxyService
{
    private static readonly HashSet<string> HopHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Connection", "Proxy-Connection", "Proxy-Authorization", "Proxy-Authenticate",
        "Keep-Alive", "Transfer-Encoding", "TE", "Trailer", "Upgrade", "Expect", "Host", "Content-Length"
    };

    private static async Task<bool> ForwardHttpAsync(Stream client, Uri proxy, string[] request, string header, bool windowsAuth, string agent)
    {
        if (!Uri.TryCreate(request[1], UriKind.Absolute, out var target) ||
            target.Scheme != Uri.UriSchemeHttp || target.UserInfo.Length != 0)
            throw new IOException("Expected an absolute HTTP URL.");

        var headers = header.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries).Skip(1)
            .Select(line => line.Split(new[] { ':' }, 2)).ToArray();
        if (headers.Any(pair => pair.Length != 2)) throw new IOException("Invalid HTTP headers.");
        var lengths = headers.Where(pair => pair[0].Equals("Content-Length", StringComparison.OrdinalIgnoreCase)).ToArray();
        int length = 0;
        if (headers.Any(pair => pair[0].Equals("Transfer-Encoding", StringComparison.OrdinalIgnoreCase)) ||
            lengths.Length > 1 || (lengths.Length == 1 && (!int.TryParse(lengths[0][1], out length) || length < 0 || length > 16 * 1024 * 1024)))
        {
            await ReplyAsync(client, "501 Unsupported Request Body");
            return true;
        }

        var outgoing = (HttpWebRequest)WebRequest.Create(target);
        outgoing.Method = request[0];
        outgoing.Proxy = proxy == null ? null : new WebProxy(proxy) { Credentials = windowsAuth ? CredentialCache.DefaultNetworkCredentials : null };
        outgoing.AllowAutoRedirect = false;
        outgoing.KeepAlive = true;
        var hop = new HashSet<string>(HopHeaders, StringComparer.OrdinalIgnoreCase);
        foreach (var pair in headers.Where(pair => pair[0].Equals("Connection", StringComparison.OrdinalIgnoreCase)))
            foreach (var name in pair[1].Split(',')) hop.Add(name.Trim());

        foreach (var pair in headers)
        {
            string name = pair[0], value = pair[1].Trim();
            if (hop.Contains(name)) continue;
            switch (name.ToLowerInvariant())
            {
                case "accept": outgoing.Accept = value; break;
                case "content-type": outgoing.ContentType = value; break;
                case "user-agent": outgoing.UserAgent = value; break;
                case "referer": outgoing.Referer = value; break;
                case "if-modified-since":
                    if (DateTime.TryParse(value, out var date)) outgoing.IfModifiedSince = date;
                    break;
                default:
                    if (!WebHeaderCollection.IsRestricted(name)) outgoing.Headers.Add(name, value);
                    break;
            }
        }

        if (agent != null) outgoing.UserAgent = agent;
        using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        using var registration = deadline.Token.Register(outgoing.Abort);
        if (lengths.Length > 0) outgoing.ContentLength = length;
        if (length > 0)
        {
            if (headers.Any(pair => pair[0].Equals("Expect", StringComparison.OrdinalIgnoreCase) &&
                pair[1].Trim().Equals("100-continue", StringComparison.OrdinalIgnoreCase)))
                await WriteAsync(client, "HTTP/1.1 100 Continue\r\n\r\n");
            byte[] body = new byte[length];
            for (int offset = 0; offset < length;)
            {
                var reading = client.ReadAsync(body, offset, length - offset);
                if (await Task.WhenAny(reading, Task.Delay(Timeout.Infinite, deadline.Token)) != reading)
                    throw new IOException("HTTP request body timed out.");
                int count = await reading;
                if (count == 0) throw new EndOfStreamException();
                offset += count;
            }
            using var stream = await outgoing.GetRequestStreamAsync();
            await stream.WriteAsync(body, 0, body.Length, deadline.Token);
        }

        HttpWebResponse response;
        try { response = (HttpWebResponse)await outgoing.GetResponseAsync(); }
        catch (WebException ex) when (ex.Response is HttpWebResponse errorResponse) { response = errorResponse; }
        using (response)
        {
            if (response.StatusCode == HttpStatusCode.ProxyAuthenticationRequired)
                throw new IOException(windowsAuth ? "Windows authentication was rejected by the upstream proxy." : "Proxy authentication required.");
            var result = new StringBuilder($"HTTP/1.1 {(int)response.StatusCode} {response.StatusDescription}\r\nConnection: close\r\n");
            foreach (var name in response.Headers.AllKeys)
            {
                if (HopHeaders.Contains(name) && !name.Equals("Content-Length", StringComparison.OrdinalIgnoreCase)) continue;
                foreach (var value in response.Headers.GetValues(name))
                    result.Append(name).Append(": ").Append(value).Append("\r\n");
            }
            await WriteAsync(client, result.Append("\r\n").ToString());
            using var body = response.GetResponseStream();
            if (body != null && request[0] != "HEAD")
            {
                try { await body.CopyToAsync(client, 81920, deadline.Token); }
                catch (IOException) { }
                catch (OperationCanceledException) { }
            }
        }
        return true;
    }
}
