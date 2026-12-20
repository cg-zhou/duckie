using Duckie.Services;
using System.Net;
using System.Net.Sockets;
using Xunit;
using static Duckie.Services.NetworkSnapshot;

namespace Duckie.Tests;

public class NetworkOverviewTests
{
    [Fact]
    public void NativeTableIdentifiesBothEndsAndListener()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        try
        {
            using var client = new TcpClient();
            client.Connect((IPEndPoint)listener.LocalEndpoint);
            using var accepted = listener.AcceptTcpClient();
            var snapshot = NetworkSnapshot.Capture();
            Assert.Contains(snapshot.Rows, r => r.Remote == null && r.Local.Equals(listener.LocalEndpoint));
            Assert.Contains(snapshot.Rows, r => r.Local.Equals(client.Client.LocalEndPoint)
                && r.Remote?.Equals(accepted.Client.LocalEndPoint) == true);
        }
        finally { listener.Stop(); }
    }

    [Fact]
    public void MatchesReversePairOnlyWhenServerOwnsListener()
    {
        var snapshot = new NetworkSnapshot();
        var client = new IPEndPoint(IPAddress.Loopback, 51000);
        var server = new IPEndPoint(IPAddress.Loopback, 8200);
        snapshot.Processes[1] = "editor";
        snapshot.Processes[2] = "helper";
        snapshot.Rows.Add(new SocketRow { Pid = 1, Local = client, Remote = server });
        snapshot.Rows.Add(new SocketRow { Pid = 2, Local = server, Remote = client });
        var listener = new SocketRow { Pid = 3, Local = server };
        snapshot.Rows.Add(listener);
        Assert.Empty(snapshot.LocalLinks());
        listener.Pid = 2;
        var apps = new[] { "Editor" };
        var ports = new HashSet<int>();
        Assert.Equal(2, Assert.Single(snapshot.WatchedLinks(apps, ports)).Server.Pid);
        snapshot.Processes[2] = "editor";
        Assert.Empty(snapshot.WatchedLinks(apps, ports));
        ports.Add(8200);
        Assert.Single(snapshot.WatchedLinks(apps, ports));
    }

    [Fact]
    public void SameNameDoesNotMixInterfacesAcrossProcesses()
    {
        var snapshot = new NetworkSnapshot();
        var ip = IPAddress.Parse("192.0.2.5");
        snapshot.Interfaces.Add(new Adapter { Name = "Test", Addresses = new[] { ip } });
        snapshot.Processes[1] = snapshot.Processes[2] = "helper";
        snapshot.Rows.Add(new SocketRow { Pid = 1, Local = new IPEndPoint(ip, 55555),
            Remote = new IPEndPoint(IPAddress.Parse("192.0.2.10"), 443) });
        Assert.Empty(snapshot.Networks(2));
        Assert.Equal("Test", Assert.Single(snapshot.Networks(1)));
    }

    [Theory]
    [InlineData("http://localhost:8100", 8100)]
    [InlineData("http://[::1]:8080", 8080)]
    [InlineData("http://proxy.example.org:8080", null)]
    [InlineData("bad", null)]
    public void ReadsOnlyLoopbackProxyPorts(string value, int? expected) =>
        Assert.Equal(expected, NetworkPreferences.LocalProxyPort(value));

    [Fact]
    public void NormalizesPreferencesAndRejectsDuplicatePorts()
    {
        Assert.True(NetworkPreferences.TryParse("Editor.exe，editor", "8100=Office", out var prefs));
        Assert.Equal("Editor", Assert.Single(prefs.Apps));
        Assert.Equal("Office", prefs.Labels[8100]);
        Assert.False(NetworkPreferences.TryParse("", "8100=A,8100=B", out _));
        Assert.False(NetworkPreferences.TryParse("", "65536=A", out _));
    }
}
