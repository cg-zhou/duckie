using Duckie.Services;
using Duckie.Shared.Services.UserConfigs;
using Duckie.Shared.Utils.Localization;
using System.Windows;
using System.Windows.Controls;
using static Duckie.Services.NetworkRoutes;
using static Duckie.Shared.Utils.Localization.LocKey;

namespace Duckie.Views;

public partial class RouteEditContent : UserControl
{
    private readonly string editing;

    internal RouteEditContent(NetworkSettings settings, NetworkRoute route)
    {
        InitializeComponent();
        editing = route?.Id;
        Upstream.SelectionChanged += (_, _) => Auth.IsEnabled = Upstream.SelectedValue as string != Direct;
        bool local = editing == Local;
        LocalFields.Visibility = local ? Visibility.Visible : Visibility.Collapsed;
        ExternalFields.Visibility = local ? Visibility.Collapsed : Visibility.Visible;
        RouteName.Text = route?.Name ?? "";
        var uri = route == null ? null : new Uri(route.Address);
        Host.Text = uri?.Host ?? "";
        Port.Text = (uri?.Port ?? 8080).ToString();
        Upstream.ItemsSource = settings.Choices().Where(x => x.Id != Local).ToArray();
        Upstream.SelectedValue = settings.UpstreamId;
        Auth.IsEnabled = settings.UpstreamId != Direct;
        Auth.IsChecked = settings.WindowsAuth;
        OverrideAgent.IsChecked = settings.OverrideAgent;
        Agent.Text = settings.Agent;
        AutoStart.IsChecked = settings.StartWithDuckie;
        Loaded += (_, _) => (local ? Port : RouteName).Focus();
    }

    internal NetworkSettings BuildSettings()
    {
        var next = Load();
        if (!int.TryParse(Port.Text, out int port) || port < 1 || port > 65535)
            throw new ArgumentException(RouteInvalid.Text());
        if (editing == Local)
        {
            if (LocalProxyService.Instance.IsRunning) throw new InvalidOperationException(RouteUsed.Text());
            if (port < 1024 || Upstream.SelectedItem is not NetworkRoute upstream ||
                next.Routes.Any(x => IsLocal(x.Address, port)))
                throw new ArgumentException(RouteInvalid.Text());
            if (next.Port != port) EnsureUnused(next.LocalAddress());
            next.Port = port;
            next.UpstreamId = upstream.Id;
            next.WindowsAuth = Auth.IsChecked == true;
            next.OverrideAgent = OverrideAgent.IsChecked == true;
            next.Agent = Agent.Text.Trim();
            if (next.OverrideAgent && (next.Agent.Length == 0 || next.Agent.Any(c => c < 32 || c > 126)))
                throw new ArgumentException("Invalid User-Agent.");
            next.StartWithDuckie = AutoStart.IsChecked == true;
        }
        else
        {
            var name = RouteName.Text.Trim();
            string address = Address(Host.Text.Trim(), port);
            if (name.Length == 0 || name == RouteSystem.Text() || IsLocal(address, next.Port) ||
                next.Choices().Any(x => x.Id != editing &&
                    (name.Equals(x.Name, StringComparison.OrdinalIgnoreCase) || address == x.Address)))
                throw new ArgumentException(RouteInvalid.Text());
            var route = editing == null ? new NetworkRoute() : next.Resolve(editing);
            if (editing == null) next.Routes = next.Routes.Concat(new[] { route }).ToArray();
            else if (route.Address != address)
            {
                if (next.UpstreamId == editing && LocalProxyService.Instance.IsRunning) throw new InvalidOperationException(RouteUsed.Text());
                EnsureUnused(route.Address);
            }
            route.Name = name;
            route.Address = address;
        }
        return next;
    }

    internal static void EnsureUnused(string address)
    {
        if (PackageProxySettings.Names.SelectMany(PackageProxySettings.ForTool)
            .Any(file => file.Read().Take(2).Any(value => string.Equals(value, address, StringComparison.OrdinalIgnoreCase))))
            throw new InvalidOperationException(RouteUsed.Text());
    }

    private static bool IsLocal(string address, int port)
    {
        var uri = new Uri(address);
        return uri.IsLoopback && uri.Port == port;
    }
}
