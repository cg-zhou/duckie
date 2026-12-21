using Duckie.Shared.Utils.Ui;
using Duckie.Shared.Services.UserConfigs;
using Duckie.Services;
using Duckie.Shared.Utils.Localization;
using System.Net;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using Duckie.Shared.Views.Common;
using static Duckie.Services.NetworkRoutes;
using static Duckie.Shared.Utils.Localization.LocKey;

namespace Duckie.Views;

public partial class NetworkView : UserControl
{
    private NetworkSettings settings;
    private string editing;
    private static LocalProxyService Proxy => LocalProxyService.Instance;

    public NetworkView()
    {
        InitializeComponent();
        Upstream.SelectionChanged += (_, _) => Auth.IsEnabled = Upstream.SelectedValue as string != Direct;
        IsVisibleChanged += (_, _) => { if (IsVisible) Refresh(); };
    }

    private void Refresh_Click(object sender, RoutedEventArgs e) => Refresh();

    private void Refresh()
    {
        settings = Load();
        RefreshApps();
        Routes.Children.Clear();
        foreach (var route in settings.Choices())
        {
            bool local = route.Id == Local;
            string description = route.Address ?? Network_AutoInterface.Text();
            if (local)
                description += " → " + settings.Resolve(settings.UpstreamId).Name + " · " +
                    (Proxy.IsRunning ? RouteRunning : Forward_Stopped).Text();

            var actions = new WrapPanel();
            var result = AddRow(Routes, route.Name, description, actions);
            if (local)
            {
                if (!Proxy.IsRunning && !string.IsNullOrEmpty(Proxy.LastError)) Status(result, Proxy.LastError, false);
                ActionButton(actions, Proxy.IsRunning ? Forward_Stop : Forward_Start, () =>
                {
                    if (Proxy.IsRunning)
                    {
                        if (!ProxyExitGuard.Confirm()) return;
                        Proxy.Dispose();
                    }
                    else settings.Start();
                    Refresh();
                }, result);
            }
            TestButton(actions, result, () => TestRoute(route, NpmUrl));
            if (route.Id != Direct)
                ActionButton(actions, Btn_Edit, () => Edit(route), result).IsEnabled = !local || !Proxy.IsRunning;
            if (!local && route.Id != Direct)
                ActionButton(actions, Btn_Delete, () => Delete(route), result);
        }
    }

    private static TextBlock AddRow(StackPanel panel, string title, string description, WrapPanel actions)
    {
        if (panel.Children.Count > 0)
            panel.Children.Add(new Border { Style = (Style)panel.FindResource("DesignDivider") });
        panel.Children.Add(new SettingRow { Title = title, Description = description, Content = actions });
        var result = new TextBlock { Margin = new Thickness(16, 0, 16, 10), TextWrapping = TextWrapping.Wrap,
            Visibility = Visibility.Collapsed };
        panel.Children.Add(result);
        return result;
    }

    private static void Status(TextBlock block, string message, bool? success = null)
    {
        block.Visibility = Visibility.Visible;
        block.Text = message;
        block.SetResourceReference(ForegroundProperty, success == null ? "DesignMutedBrush" :
            success.Value ? "DesignSuccessBrush" : "DesignErrorBrush");
    }

    private static Button ActionButton(Panel panel, LocKey label, Action action, TextBlock error)
    {
        var button = new Button { Content = label.Text() };
        button.SetResourceReference(StyleProperty, "DesignQuietButton");
        button.Click += (_, _) =>
        {
            try { action(); }
            catch (Exception ex) { Status(error, ex.Message, false); }
        };
        panel.Children.Add(button);
        return button;
    }

    private void Add_Click(object sender, RoutedEventArgs e) => Edit(null);

    private void Edit(NetworkRoute route)
    {
        editing = route?.Id;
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
        EditorError.Text = "";
        Editor.Visibility = Visibility.Visible;
        Routes.IsEnabled = AddRoute.IsEnabled = false;
        Editor.BringIntoView();
        (local ? Port : RouteName).Focus();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => CloseEditor();

    private void CloseEditor()
    {
        Editor.Visibility = Visibility.Collapsed;
        Routes.IsEnabled = AddRoute.IsEnabled = true;
    }

    private static void EnsureUnused(string address)
    {
        if (PackageProxySettings.Names.SelectMany(PackageProxySettings.ForTool)
            .Any(file => file.Read().Take(2).Any(value => string.Equals(value, address, StringComparison.OrdinalIgnoreCase))))
            throw new InvalidOperationException(RouteUsed.Text());
    }

    private void Delete(NetworkRoute route)
    {
        if (settings.AppRoute == route.Id || settings.UpstreamId == route.Id)
            throw new InvalidOperationException(RouteUsed.Text());
        EnsureUnused(route.Address);
        if (MessageBox.Show(RouteDelete.Text(route.Name), "Duckie", MessageBoxButton.YesNo,
            MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        var next = Load();
        next.Routes = next.Routes.Where(x => x.Id != route.Id).ToArray();
        Save(next);
        UiUtils.ShowToast(RouteDeleted.Text());
    }

    private void Save(NetworkSettings next)
    {
        var config = UserConfigService.Get();
        config.Network = next;
        UserConfigService.Set(config);
        Refresh();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var next = Load();
            if (!int.TryParse(Port.Text, out int port) || port < 1 || port > 65535)
                throw new ArgumentException(RouteInvalid.Text());
            if (editing == Local)
            {
                if (Proxy.IsRunning) throw new InvalidOperationException(RouteUsed.Text());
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
                    if (next.UpstreamId == editing && Proxy.IsRunning) throw new InvalidOperationException(RouteUsed.Text());
                    EnsureUnused(route.Address);
                }
                route.Name = name;
                route.Address = address;
            }
            Save(next);
            CloseEditor();
            UiUtils.ShowToast(Forward_Saved.Text());
        }
        catch (Exception ex) { EditorError.Text = ex.Message; }
    }

    private static bool IsLocal(string address, int port)
    {
        var uri = new Uri(address);
        return uri.IsLoopback && uri.Port == port;
    }

    private static async Task<(bool Success, string Message)> ProbeAsync(string address, string url)
    {
        var target = new Uri(url);
        string label = target.Host + " · ";
        try
        {
            using var handler = new HttpClientHandler
            {
                UseProxy = address != null,
                Proxy = address == null ? null : new WebProxy(address),
                AllowAutoRedirect = false
            };
            using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(20) };
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            var current = target;
            for (int redirects = 0; redirects <= 5; redirects++)
            {
                using var response = await client.GetAsync(current, HttpCompletionOption.ResponseHeadersRead, deadline.Token);
                string status = label + $"HTTP {(int)response.StatusCode}";
                var location = response.Headers.Location;
                if ((int)response.StatusCode / 100 == 3 && location != null)
                {
                    var next = new Uri(current, location);
                    if (next.Scheme == Uri.UriSchemeHttps && string.IsNullOrEmpty(next.UserInfo) && redirects < 5)
                    {
                        current = next;
                        continue;
                    }
                }
                if (!response.IsSuccessStatusCode)
                    return (false, status + " " + response.ReasonPhrase);
                string mediaType = response.Content.Headers.ContentType?.MediaType ?? "";
                if (mediaType.IndexOf("json", StringComparison.OrdinalIgnoreCase) < 0)
                    return (false, status + " · " + LocKey.Forward_UnexpectedResponse.Text());
                return (true, status + " · " + LocKey.Forward_Ready.Text());
            }
            return (false, label + LocKey.Forward_UnexpectedResponse.Text());
        }
        catch (TaskCanceledException) { return (false, label + LocKey.Forward_Timeout.Text()); }
        catch (HttpRequestException ex) { return (false, label + ex.GetBaseException().Message); }
    }

}
