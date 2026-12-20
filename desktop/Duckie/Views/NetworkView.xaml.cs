using Duckie.Services;
using Duckie.Shared;
using Duckie.Shared.Utils;
using Duckie.Shared.Utils.Localization;
using Duckie.Shared.Views.Common;
using System.IO;
using System.Net.NetworkInformation;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using static Duckie.Shared.Utils.Localization.LocKey;
using static Duckie.Shared.Utils.Localization.LocUtils;

namespace Duckie.Views;

public class NetworkNavView : INavView
{
    public IconType IconType => IconType.Earth;
    public LocKey NameLocKey => Network_Title;
    public NavMenuPosition NavMenuPosition => NavMenuPosition.Top;
    public int NavMenuOrder => 0;
    public UserControl CreateView() => new NetworkView();
}

public partial class NetworkView : UserControl
{
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(5) };
    private NetworkPreferences preferences = new();
    private bool busy;
    private static string FileName => Path.Combine(AppUtils.AppDataFolder, "network-overview.txt");

    public NetworkView()
    {
        InitializeComponent();
        foreach (var panel in new[] { AdaptersList, ProxiesList, AppsList })
            panel.SizeChanged += (_, _) =>
            {
                foreach (Expander row in panel.Children)
                    ((Grid)row.Header).Width = Math.Max(0, panel.ActualWidth - 44);
            };
        Apps.Text = string.Join(", ", preferences.Apps);
        try
        {
            if (File.Exists(FileName))
            {
                var lines = File.ReadAllLines(FileName);
                if (lines.Length != 2 || !NetworkPreferences.TryParse(lines[0], lines[1], out var saved))
                    throw new IOException();
                preferences = saved;
                Apps.Text = lines[0];
                Aliases.Text = lines[1];
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Editor.IsExpanded = true;
            Error.Text = GetString(Network_LoadError);
        }

        timer.Tick += Refresh_Click;
        IsVisibleChanged += (_, _) =>
        {
            if (IsVisible)
            {
                timer.Start();
                NetworkChange.NetworkAddressChanged += AddressChanged;
                Refresh_Click(null, null);
            }
            else
            {
                timer.Stop();
                NetworkChange.NetworkAddressChanged -= AddressChanged;
            }
        };
    }

    private void AddressChanged(object sender, EventArgs args) =>
        Dispatcher.BeginInvoke(new Action(() => Refresh_Click(null, null)));

    private void Save_Click(object sender, RoutedEventArgs args)
    {
        if (!NetworkPreferences.TryParse(Apps.Text, Aliases.Text, out var updated))
        {
            Error.Text = GetString(Network_Invalid);
            return;
        }
        try
        {
            Directory.CreateDirectory(AppUtils.AppDataFolder);
            File.WriteAllLines(FileName, new[] { Apps.Text, Aliases.Text });
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Error.Text = GetString(Network_SaveError);
            return;
        }
        preferences = updated;
        Error.Text = "";
        Editor.IsExpanded = false;
        Refresh_Click(null, null);
    }

    private async void Refresh_Click(object sender, EventArgs args)
    {
        if (!IsVisible || busy) return;
        busy = true;
        try
        {
            var snapshot = await Task.Run(NetworkSnapshot.Capture);
            if (!IsVisible) return;
            Render(snapshot);
        }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException
            or UnauthorizedAccessException or NotSupportedException)
        {
            Status.Text = GetString(Network_Failed);
        }
        finally { busy = false; }
    }

    private static string Join<T>(IEnumerable<T> values) => string.Join(" / ", values);

    internal void Render(NetworkSnapshot snapshot)
    {
        Status.Text = GetString(Network_Time, DateTime.Now.ToString("HH:mm:ss"));
        var adapters = new List<Row>();
        var visible = ShowOffline.IsChecked == true || !snapshot.Interfaces.Any(n => n.Up)
            ? snapshot.Interfaces : snapshot.Interfaces.Where(n => n.Up);
        foreach (var n in visible.OrderByDescending(a => a.Up).ThenByDescending(a => a.Gateways.Length > 0).ThenBy(a => a.Name))
        {
            var v4 = n.Addresses.FirstOrDefault(a => a.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);
            adapters.Add(new Row(n.Name, (n.Up && v4 != null ? v4 + "    " : "") + GetString(n.Up ? Network_Up : Network_Down),
                $"IP   {Join(n.Addresses)}\n{GetString(Network_Gateway)}   {Join(n.Gateways)}\nDNS   {Join(n.Dns)}", n.Up));
        }
        UpdateRows(AdaptersList, adapters);

        var services = new List<Row>();
        var ports = new HashSet<int>(preferences.Labels.Keys);
        foreach (string key in new[] { "HTTP_PROXY", "HTTPS_PROXY", "ALL_PROXY" })
            if (NetworkPreferences.LocalProxyPort(Environment.GetEnvironmentVariable(key)) is int port)
                ports.Add(port);
        var links = snapshot.WatchedLinks(preferences.Apps, ports).ToArray();
        foreach (var link in links) ports.Add(link.Server.Local.Port);
        if (LocalProxyService.Instance.ListeningPort is int ownPort) ports.Add(ownPort);

        string ServiceName(int port, int pid) =>
            preferences.Labels.TryGetValue(port, out var label) ? label : snapshot.Name(pid);

        using var current = System.Diagnostics.Process.GetCurrentProcess();
        foreach (int port in ports.OrderBy(p => p))
        {
            var listeners = snapshot.Rows.Where(r => r.Remote == null && r.Local.Port == port)
                .GroupBy(r => r.Pid).ToList();
            if (listeners.Count == 0)
                services.Add(new Row(preferences.Labels.TryGetValue(port, out var name) ? name : "TCP",
                    $":{port}    {GetString(Network_Missing)}", "", false));
            foreach (var process in listeners)
            {
                bool manual = preferences.Labels.ContainsKey(port);
                bool own = LocalProxyService.Instance.ListeningPort == port && process.Key == current.Id;
                var status = manual || own ? Network_Listening : Network_Candidate;
                var detail = (manual ? GetString(Network_Manual) + " · " : "") + snapshot.Name(process.Key)
                    + $" (PID {process.Key})\n" + Join(process.Select(l => l.Local));
                if (!own) detail += "\n" + GetString(Network_Notes);
                services.Add(new Row(ServiceName(port, process.Key), $":{port}    {GetString(status)}", detail, own || manual));
            }
        }
        UpdateRows(ProxiesList, services);

        var apps = new List<Row>();
        foreach (string app in preferences.Apps)
        {
            var pids = snapshot.Processes.Where(p => app.Equals(p.Value, StringComparison.OrdinalIgnoreCase))
                .Select(p => p.Key).ToArray();
            int before = apps.Count;
            foreach (var group in links.Where(l => pids.Contains(l.Client.Pid))
                .GroupBy(l => (l.Server.Pid, l.Server.Local.Port)))
            {
                var (pid, port) = group.Key;
                string networks = Join(snapshot.Networks(pid));
                var target = ServiceName(port, pid) + ":" + port;
                var path = "→  " + target + (networks.Length > 0 ? "   ···   " + networks : "");
                var detail = $"{GetString(Network_Local)} · {group.Count()} → {snapshot.Name(pid)} (PID {pid})";
                if (networks.Length > 0) detail += "\n" + GetString(Network_Via);
                apps.Add(new Row(app, path, detail, true));
            }
            var direct = pids.SelectMany(snapshot.Networks).Distinct().ToArray();
            if (direct.Length > 0)
                apps.Add(new Row(app, "→  " + Join(direct), GetString(Network_Source), true));
            if (before == apps.Count)
                apps.Add(new Row(app, GetString(pids.Length == 0 ? Network_Stopped : Network_Idle), "", false));
        }
        UpdateRows(AppsList, apps, Network_NoApp);
    }

    private sealed class Row(string title, string status, string details, bool active)
    {
        public readonly string Title = title, Status = status, Details = details;
        public readonly bool Active = active;
    }

    private void UpdateRows(StackPanel panel, List<Row> rows, LocKey empty = Network_Empty)
    {
        if (rows.Count == 0) rows.Add(new Row(GetString(empty), "", "", false));
        while (panel.Children.Count > rows.Count) panel.Children.RemoveAt(rows.Count);

        for (int i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            if (panel.Children.Count == i)
            {
                var header = new Grid();
                if (panel.ActualWidth > 0) header.Width = Math.Max(0, panel.ActualWidth - 44);
                header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
                header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(3, GridUnitType.Star) });
                var title = new TextBlock { Style = (Style)FindResource("DesignRowTitle"), TextWrapping = TextWrapping.Wrap };
                var status = new TextBlock { Margin = new Thickness(10, 0, 0, 0), TextWrapping = TextWrapping.Wrap, HorizontalAlignment = HorizontalAlignment.Right };
                Grid.SetColumn(status, 1);
                header.Children.Add(title);
                header.Children.Add(status);
                panel.Children.Add(new Expander
                {
                    Header = header, HorizontalContentAlignment = HorizontalAlignment.Stretch,
                    Padding = new Thickness(4, 8, 4, 8),
                    Content = new TextBlock { Style = (Style)FindResource("DesignDescription"),
                        TextWrapping = TextWrapping.Wrap, Margin = new Thickness(28, 0, 8, 10) }
                });
            }
            var item = (Expander)panel.Children[i];
            var fields = ((Grid)item.Header).Children;
            var caption = (TextBlock)fields[0];
            var value = (TextBlock)fields[1];
            if (caption.Text != row.Title || row.Details.Length == 0) item.IsExpanded = false;
            caption.Text = row.Title;
            value.Text = row.Status;
            value.Foreground = row.Active ? Brushes.Teal : Brushes.SlateGray;
            item.IsEnabled = row.Details.Length > 0;
            ((TextBlock)item.Content).Text = row.Details;
        }
    }
}
