using Duckie.Shared.Services.UserConfigs;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Duckie.Services;

internal sealed partial class LocalProxyService : IDisposable
{
    public static LocalProxyService Instance { get; } = new();
    private readonly ConcurrentDictionary<TcpClient, byte> clients = new();
    private TcpListener listener;
    public bool IsRunning => listener != null;
    public void RecordError(string message) => LastError = message;
    public string LastError { get; private set; } = "";

    public void Start(string address, int port, bool windowsAuth = true, string agent = NetworkSettings.BrowserAgent)
    {
        Uri uri = null;
        if (agent != null && (string.IsNullOrWhiteSpace(agent) || agent.Any(c => c < 32 || c > 126)))
            throw new ArgumentException("Invalid User-Agent.");
        if (address != null && (!Uri.TryCreate(address, UriKind.Absolute, out uri) || uri.Scheme != "http" ||
            !string.IsNullOrEmpty(uri.UserInfo) || uri.AbsolutePath != "/" ||
            !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment) || (uri.IsLoopback && uri.Port == port)))
            throw new ArgumentException("Enter an HTTP upstream address without credentials or a path.");
        if (port < 1024 || port > 65535) throw new ArgumentException("Local port must be between 1024 and 65535.");
        if (IsRunning) throw new InvalidOperationException("Stop the running forwarder first.");
        var server = new TcpListener(IPAddress.Loopback, port);
        server.Start();
        listener = server;
        LastError = "";
        _ = AcceptAsync(server, uri, windowsAuth, agent);
    }

    public void Dispose()
    {
        var server = listener;
        listener = null;
        server?.Stop();
        foreach (var client in clients.Keys) client.Dispose();
    }

    private async Task AcceptAsync(TcpListener server, Uri proxy, bool windowsAuth, string agent)
    {
        try
        {
            while (listener == server)
            {
                var client = await server.AcceptTcpClientAsync().ConfigureAwait(false);
                if (listener != server) { client.Dispose(); break; }
                clients.TryAdd(client, 0);
                _ = ForwardAsync(client, proxy, windowsAuth, agent);
            }
        }
        catch (ObjectDisposedException) { }
        catch (SocketException ex)
        {
            if (listener == server) LastError = ex.Message;
        }
    }

    private async Task ForwardAsync(TcpClient client, Uri proxy, bool windowsAuth, string agent)
    {
        bool tunnelStarted = false;
        using (client)
        using (var remote = new TcpClient())
        {
            clients.TryAdd(remote, 0);
            try
            {
                client.ReceiveTimeout = client.SendTimeout = 15000;
                var input = client.GetStream();
                string header = await ReadHeaderAsync(input);
                string[] request = header.Split(new[] { "\r\n" }, StringSplitOptions.None)[0].Split(' ');
                if (request.Length != 3) throw new IOException("Invalid request.");
                // HTTPS clients retain end-to-end TLS. Duckie never installs a certificate.
                if (request[0] != "CONNECT")
                {
                    tunnelStarted = await ForwardHttpAsync(input, proxy, request, header, windowsAuth, agent);
                    return;
                }
                if (!Uri.TryCreate("https://" + request[1], UriKind.Absolute, out var target) ||
                    target.Port < 1 || target.UserInfo.Length != 0 || target.AbsolutePath != "/")
                    throw new IOException("Invalid CONNECT target.");
                var destination = proxy ?? target;
                var connecting = remote.ConnectAsync(destination.DnsSafeHost, destination.Port);
                if (await Task.WhenAny(connecting, Task.Delay(10000)) != connecting)
                    throw new IOException("Upstream connection timed out.");
                await connecting;
                var output = remote.GetStream();
                if (proxy != null) await OpenTunnelAsync(output, target, proxy, windowsAuth, agent);
                await ReplyAsync(input, "200 Connection Established");
                tunnelStarted = true;
                var sending = input.CopyToAsync(output);
                var receiving = output.CopyToAsync(input);
                await Task.WhenAny(sending, receiving);
                client.Dispose();
                remote.Dispose();
                try { await Task.WhenAll(sending, receiving); } catch (IOException) { } catch (ObjectDisposedException) { }
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                if (!tunnelStarted)
                    try { await ReplyAsync(client.GetStream(), "502 Bad Gateway"); } catch { }
            }
            finally
            {
                clients.TryRemove(client, out _);
                clients.TryRemove(remote, out _);
            }
        }
    }

    private static async Task OpenTunnelAsync(Stream output, Uri target, Uri proxy, bool windowsAuth, string agent)
    {
        string authority = $"{target.Host}:{target.Port}";
        using (var authentication = windowsAuth ? new WindowsProxyAuthentication() : null)
        {
            string token = null;
            for (int attempt = 0; attempt < 3; attempt++)
            {
                string authorization = token == null ? "" : "Proxy-Authorization: NTLM " + token + "\r\n";
                await WriteAsync(output, "CONNECT " + authority + " HTTP/1.1\r\nHost: " + authority +
                    "\r\nProxy-Connection: Keep-Alive\r\n" + (agent == null ? "" : "User-Agent: " + agent + "\r\n") + authorization + "\r\n");
                string response = await ReadHeaderAsync(output);
                string[] lines = response.Split(new[] { "\r\n" }, StringSplitOptions.None);
                string[] status = lines[0].Split(' ');
                if (status.Length > 1 && status[1] == "200")
                {
                    return;
                }
                if (status.Length < 2 || status[1] != "407")
                    throw new IOException("Upstream CONNECT failed: " + lines[0]);
                if (!windowsAuth) throw new IOException("Proxy authentication required.");
                string challenge = lines.FirstOrDefault(line =>
                    line.StartsWith("Proxy-Authenticate: NTLM", StringComparison.OrdinalIgnoreCase));
                if (challenge == null) throw new IOException("Upstream did not offer NTLM.");
                if (lines.Any(line => line.Equals("Connection: close", StringComparison.OrdinalIgnoreCase)))
                    throw new IOException("Upstream closed the NTLM connection.");
                string lengthHeader = lines.FirstOrDefault(line => line.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase));
                if (lengthHeader == null || !int.TryParse(lengthHeader.Substring(15).Trim(), out int length) || length < 0 || length > 1024 * 1024)
                    throw new IOException("Unsupported NTLM response body framing.");
                byte[] body = new byte[4096];
                while (length > 0)
                {
                    int read = await ReadWithTimeoutAsync(output, body, Math.Min(body.Length, length));
                    if (read == 0) throw new EndOfStreamException();
                    length -= read;
                }
                string encoded = challenge.Substring("Proxy-Authenticate: NTLM".Length).Trim();
                token = authentication.NextToken(encoded.Length == 0 ? null : encoded, proxy.Host);
            }
            throw new IOException("Windows authentication was rejected by the upstream proxy.");
        }
    }

    private static async Task<int> ReadWithTimeoutAsync(Stream stream, byte[] buffer, int count)
    {
        var reading = stream.ReadAsync(buffer, 0, count);
        if (await Task.WhenAny(reading, Task.Delay(15000)) != reading) throw new IOException("Handshake timed out.");
        return await reading;
    }

    private static async Task<string> ReadHeaderAsync(Stream stream)
    {
        var bytes = new List<byte>();
        byte[] next = new byte[1];
        while (bytes.Count < 32768)
        {
            if (await ReadWithTimeoutAsync(stream, next, 1) == 0) throw new EndOfStreamException();
            bytes.Add(next[0]);
            int n = bytes.Count;
            if (n >= 4 && bytes[n - 4] == 13 && bytes[n - 3] == 10 && bytes[n - 2] == 13 && bytes[n - 1] == 10)
                return Encoding.ASCII.GetString(bytes.ToArray());
        }
        throw new IOException("Headers exceed 32 KB.");
    }

    private static Task WriteAsync(Stream stream, string text)
    {
        byte[] bytes = Encoding.ASCII.GetBytes(text);
        return stream.WriteAsync(bytes, 0, bytes.Length);
    }

    private static Task ReplyAsync(Stream stream, string status) =>
        WriteAsync(stream, "HTTP/1.1 " + status + "\r\n\r\n");
}
