using System.ComponentModel;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;

namespace Duckie.Services;

internal sealed class NetworkSnapshot
{
    internal sealed class SocketRow
    {
        public int Pid;
        public IPEndPoint Local, Remote; // Remote is null for listeners.
    }

    internal sealed class Adapter
    {
        public string Name;
        public bool Up;
        public IPAddress[] Addresses, Gateways, Dns;
    }

    internal readonly List<Adapter> Interfaces = new();
    internal readonly List<SocketRow> Rows = new();
    internal readonly Dictionary<int, string> Processes = new();

    internal static NetworkSnapshot Capture()
    {
        var result = new NetworkSnapshot();
        foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
            var p = nic.GetIPProperties();
            result.Interfaces.Add(new Adapter
            {
                Name = nic.Name,
                Up = nic.OperationalStatus == OperationalStatus.Up,
                Addresses = p.UnicastAddresses.Select(a => a.Address).ToArray(),
                Gateways = p.GatewayAddresses.Select(a => a.Address).ToArray(),
                Dns = p.DnsAddresses.ToArray()
            });
        }

        result.ReadTable(false);
        if (System.Net.Sockets.Socket.OSSupportsIPv6) result.ReadTable(true);
        foreach (var process in Process.GetProcesses())
        {
            using (process)
            {
                try { result.Processes[process.Id] = process.ProcessName; }
                catch (InvalidOperationException) { } // Exited during capture.
                catch (Win32Exception) { } // Protected process.
            }
        }
        return result;
    }

    [DllImport("iphlpapi.dll")]
    private static extern int GetExtendedTcpTable(IntPtr table, ref int size, bool sort,
        int family, int tableClass, int reserved);

    private void ReadTable(bool ipv6)
    {
        const int OwnerPidAll = 5, InsufficientBuffer = 122;
        int family = ipv6 ? 23 : 2;
        int size = 0;
        int error = GetExtendedTcpTable(IntPtr.Zero, ref size, false, family, OwnerPidAll, 0);
        // Socket counts can grow between the size query and the read.
        for (int attempt = 0; attempt < 4 && error == InsufficientBuffer; attempt++)
        {
            var buffer = Marshal.AllocHGlobal(size);
            try
            {
                error = GetExtendedTcpTable(buffer, ref size, false, family, OwnerPidAll, 0);
                if (error != 0) continue;
                int count = Marshal.ReadInt32(buffer);
                int stride = ipv6 ? 56 : 24; // MIB_TCP6ROW_OWNER_PID / MIB_TCPROW_OWNER_PID
                for (int i = 0; i < count; i++)
                {
                    var row = buffer + 4 + i * stride;
                    int state = Marshal.ReadInt32(row, ipv6 ? 48 : 0);
                    if (state != (int)TcpState.Listen && state != (int)TcpState.Established) continue;
                    Rows.Add(new SocketRow
                    {
                        Pid = Marshal.ReadInt32(row, stride - 4),
                        Local = Endpoint(row + (ipv6 ? 0 : 4), ipv6),
                        Remote = state == (int)TcpState.Listen ? null : Endpoint(row + (ipv6 ? 24 : 12), ipv6)
                    });
                }
            }
            finally { Marshal.FreeHGlobal(buffer); }
        }
        if (error != 0) throw new Win32Exception(error);
    }

    private static IPEndPoint Endpoint(IntPtr pointer, bool ipv6)
    {
        var bytes = new byte[ipv6 ? 16 : 4];
        Marshal.Copy(pointer, bytes, 0, bytes.Length);
        var address = ipv6 ? new IPAddress(bytes, (uint)Marshal.ReadInt32(pointer, 16)) : new IPAddress(bytes);
        int port = (ushort)IPAddress.NetworkToHostOrder(Marshal.ReadInt16(pointer, ipv6 ? 20 : 4));
        return new IPEndPoint(address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address, port);
    }

    internal string Name(int pid) => Processes.TryGetValue(pid, out var name) ? name : $"PID {pid}";

    internal bool IsLocal(IPAddress ip) =>
        IPAddress.IsLoopback(ip) || Interfaces.Any(n => n.Addresses.Contains(ip));

    internal IEnumerable<string> Networks(int pid) =>
        Rows.Where(r => r.Pid == pid && r.Remote != null && !IsLocal(r.Remote.Address))
            .SelectMany(r => Interfaces.Where(n => n.Addresses.Contains(r.Local.Address)))
            .Select(n => n.Name).Distinct();

    internal IEnumerable<(SocketRow Client, SocketRow Server)> WatchedLinks(string[] apps, ISet<int> configured)
    {
        foreach (var link in LocalLinks())
        {
            var app = Name(link.Client.Pid);
            if (!apps.Contains(app, StringComparer.OrdinalIgnoreCase)) continue;
            // Ignore same-app IPC unless the user or proxy settings identify the port.
            if (app.Equals(Name(link.Server.Pid), StringComparison.OrdinalIgnoreCase)
                && !configured.Contains(link.Server.Local.Port)) continue;
            yield return link;
        }
    }

    internal IEnumerable<(SocketRow Client, SocketRow Server)> LocalLinks()
    {
        var established = Rows.Where(r => r.Remote != null && IsLocal(r.Remote.Address)).ToArray();
        var peers = established.ToLookup(r => (r.Local, r.Remote));
        var listeners = Rows.Where(r => r.Remote == null).ToLookup(r => (r.Pid, r.Local.Port));
        foreach (var client in established)
        foreach (var server in peers[(client.Remote, client.Local)])
        {
            if (client.Pid == server.Pid) continue;
            if (listeners[(server.Pid, server.Local.Port)].Any(l => Binds(l.Local.Address, server.Local.Address)))
                yield return (client, server);
        }
    }

    internal static bool Binds(IPAddress bind, IPAddress address) =>
        bind.Equals(address) || bind.Equals(IPAddress.Any) || bind.Equals(IPAddress.IPv6Any);
}
