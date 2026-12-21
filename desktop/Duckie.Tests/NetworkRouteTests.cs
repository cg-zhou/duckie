using Duckie.Services;
using Duckie.Shared.Services.UserConfigs;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Xml.Serialization;
using Xunit;

namespace Duckie.Tests;

public class NetworkRouteTests
{
    [Fact]
    public void RoutesRoundTripAndUpdatesUseTheSelectedProxy()
    {
        var route = new NetworkRoute { Name = "Office", Address = NetworkRoutes.Address("192.0.2.17", 8080) };
        var config = new UserConfig
        {
            Network = new NetworkSettings
            {
                Routes = [route], AppRoute = route.Id, UpstreamId = route.Id,
                WindowsAuth = false, OverrideAgent = false, Port = 9100
            }
        };
        var serializer = new XmlSerializer(typeof(UserConfig));
        using var buffer = new MemoryStream();
        serializer.Serialize(buffer, config);
        buffer.Position = 0;
        var settings = ((UserConfig)serializer.Deserialize(buffer)).Network;
        Assert.Equal("Office", settings.Resolve(settings.UpstreamId).Name);
        Assert.False(settings.WindowsAuth);
        Assert.False(settings.OverrideAgent);
        Assert.Equal("http://127.0.0.1:9100", settings.LocalAddress());
        using var handler = NetworkRoutes.Handler(settings);
        Assert.Equal(new Uri("http://192.0.2.17:8080"), ((WebProxy)handler.Proxy).Address);
        Assert.False(handler.AllowAutoRedirect);
        settings.AppRoute = NetworkRoutes.Direct;
        using var direct = NetworkRoutes.Handler(settings);
        Assert.False(direct.UseProxy);
        using var system = NetworkRoutes.Handler(new NetworkSettings());
        Assert.True(system.UseProxy);
        Assert.Null(system.Proxy);
    }

    [Fact]
    public void RejectsLoopsAndUnsafeAgent()
    {
        using var service = new LocalProxyService();
        Assert.Throws<ArgumentException>(() => service.Start("http://127.0.0.1:8200", 8200));
        Assert.Throws<ArgumentException>(() => service.Start(null, 8200, false, "agent\r\nX: value"));
        Assert.Throws<ArgumentException>(() => new NetworkSettings { UpstreamId = NetworkRoutes.Local }.Start());
    }

    private static int FreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        try { return ((IPEndPoint)listener.LocalEndpoint).Port; }
        finally { listener.Stop(); }
    }

    [Theory(Timeout = 15000)]
    [InlineData(null, "client-agent")]
    [InlineData("Mozilla/5.0", "Mozilla/5.0")]
    public async Task DirectHttpUsesConfiguredOrOriginalAgent(string agent, string expected)
    {
        var server = new TcpListener(IPAddress.Loopback, 0);
        server.Start();
        try
        {
            using var service = new LocalProxyService();
            int port = FreePort();
            service.Start(null, port, false, agent);
            using var client = new TcpClient();
            await client.ConnectAsync(IPAddress.Loopback, port);
            var request = Encoding.ASCII.GetBytes($"GET http://{server.LocalEndpoint}/ HTTP/1.1\r\nUser-Agent: client-agent\r\n\r\n");
            await client.GetStream().WriteAsync(request, 0, request.Length, TestContext.Current.CancellationToken);
            using var peer = await server.AcceptTcpClientAsync();
            using var received = new StreamReader(peer.GetStream());
            var lines = new List<string>();
            while (await received.ReadLineAsync() is { Length: > 0 } line) lines.Add(line);
            Assert.Contains("User-Agent: " + expected, lines);
            var response = Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Length: 0\r\nConnection: close\r\n\r\n");
            await peer.GetStream().WriteAsync(response, 0, response.Length, TestContext.Current.CancellationToken);
            using var reply = new StreamReader(client.GetStream());
            Assert.Equal("HTTP/1.1 200 OK", await reply.ReadLineAsync());
        }
        finally { server.Stop(); }
    }

    [Theory(Timeout = 15000)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    public async Task ConnectForwardsDirectlyOrStopsAtChallengeWhenAuthDisabled(bool direct, bool agent)
    {
        var server = new TcpListener(IPAddress.Loopback, 0);
        server.Start();
        try
        {
            int target = ((IPEndPoint)server.LocalEndpoint).Port;
            using var service = new LocalProxyService();
            int port = FreePort();
            service.Start(direct ? null : $"http://127.0.0.1:{target}", port, false,
                agent ? NetworkSettings.BrowserAgent : null);
            using var client = new TcpClient();
            await client.ConnectAsync(IPAddress.Loopback, port);
            var request = Encoding.ASCII.GetBytes($"CONNECT 127.0.0.1:{(direct ? target : 443)} HTTP/1.1\r\n\r\n");
            await client.GetStream().WriteAsync(request, 0, request.Length, TestContext.Current.CancellationToken);
            using var peer = await server.AcceptTcpClientAsync();
            using var received = new StreamReader(peer.GetStream());
            using var reply = new StreamReader(client.GetStream());
            if (direct)
            {
                Assert.Equal("HTTP/1.1 200 Connection Established", await reply.ReadLineAsync());
                var payload = Encoding.ASCII.GetBytes("ping\r\n");
                await client.GetStream().WriteAsync(payload, 0, payload.Length, TestContext.Current.CancellationToken);
                Assert.Equal("ping", await received.ReadLineAsync());
                return;
            }
            var lines = new List<string>();
            while (await received.ReadLineAsync() is { Length: > 0 } line) lines.Add(line);
            Assert.Equal("CONNECT 127.0.0.1:443 HTTP/1.1", lines[0]);
            Assert.Equal(agent, lines.Any(value => value.StartsWith("User-Agent: Mozilla/5.0")));
            Assert.DoesNotContain(lines, value => value.StartsWith("Proxy-Authorization:"));
            var challenge = Encoding.ASCII.GetBytes("HTTP/1.1 407 Proxy Authentication Required\r\nProxy-Authenticate: NTLM\r\nContent-Length: 0\r\n\r\n");
            await peer.GetStream().WriteAsync(challenge, 0, challenge.Length, TestContext.Current.CancellationToken);
            Assert.Equal("HTTP/1.1 502 Bad Gateway", await reply.ReadLineAsync());
            Assert.Equal("Proxy authentication required.", service.LastError);
        }
        finally { server.Stop(); }
    }
}
