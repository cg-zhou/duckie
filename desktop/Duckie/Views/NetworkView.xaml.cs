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
    private static LocalProxyService Proxy => LocalProxyService.Instance;

    public NetworkView()
    {
        InitializeComponent();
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

            var row = AddRow(Routes, route.Name, description);
            if (local)
            {
                if (!Proxy.IsRunning && !string.IsNullOrEmpty(Proxy.LastError)) row.ShowResult(Proxy.LastError, false);
                row.AddAction(Proxy.IsRunning ? Forward_Stop : Forward_Start, () =>
                {
                    if (Proxy.IsRunning)
                    {
                        if (!ProxyExitGuard.Confirm()) return;
                        Proxy.Dispose();
                    }
                    else settings.Start();
                    Refresh();
                });
            }
            row.AddTest(() => TestRoute(route, NpmUrl));
            if (route.Id != Direct)
                row.AddAction(Btn_Edit, () => Edit(route)).IsEnabled = !local || !Proxy.IsRunning;
            if (!local && route.Id != Direct)
                row.AddAction(Btn_Delete, () => Delete(route));
        }
    }

    private static NetworkRow AddRow(StackPanel panel, string title, string description)
    {
        if (panel.Children.Count > 0)
            panel.Children.Add(new Border { Style = (Style)panel.FindResource("DesignDivider") });
        var row = new NetworkRow(title, description);
        panel.Children.Add(row);
        return row;
    }

    private void Add_Click(object sender, RoutedEventArgs e) => Edit(null);

    private void Edit(NetworkRoute route)
    {
        var content = new RouteEditContent(settings, route);
        var title = route == null ? RouteAddTitle : RouteEditTitle;
        var dialog = DialogEx.Create(title.Text(), content, DialogButtons.OKCancel, d =>
        {
            try
            {
                Save(content.BuildSettings());
                d.DialogResult = true;
            }
            catch (Exception ex) { content.EditorError.Text = ex.Message; }
        });
        if (dialog.ShowEditor() == true) UiUtils.ShowToast(Forward_Saved.Text());
    }

    private void Delete(NetworkRoute route)
    {
        if (settings.AppRoute == route.Id || settings.UpstreamId == route.Id)
            throw new InvalidOperationException(RouteUsed.Text());
        RouteEditContent.EnsureUnused(route.Address);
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
