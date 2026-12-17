using Duckie.Shared.Services.UserConfigs;
using Duckie.Services;
using Duckie.Shared.Utils.Localization;
using System.Net;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;

namespace Duckie.Views;

public partial class ForwardView : UserControl
{
    public ForwardView()
    {
        InitializeComponent();
        IsVisibleChanged += (_, _) => { if (IsVisible) RefreshTools(); };
        var settings = UserConfigService.Get().Forward ?? new ForwardSettings();
        ForwardUpstream.Text = settings.Upstream;
        ForwardPort.Text = settings.Port.ToString();
        ForwardAutoStart.IsChecked = settings.StartWithDuckie;
        if (LocalProxyService.Instance.IsRunning)
        {
            ForwardUpstream.IsEnabled = ForwardPort.IsEnabled = ForwardStart.IsEnabled = false;
            ForwardStatus.Text = "http://127.0.0.1:" + settings.Port;
        }
        else if (!string.IsNullOrEmpty(LocalProxyService.Instance.LastError))
            ForwardStatus.Text = LocalProxyService.Instance.LastError;
    }

    private void ForwardSave_Click(object sender, RoutedEventArgs e)
    {
        try { SaveSettings(); ForwardStatus.Text = LocKey.Forward_Saved.Text(); }
        catch (Exception ex) { ForwardStatus.Text = ex.Message; }
    }

    private void SaveSettings()
    {
        if (!int.TryParse(ForwardPort.Text, out int port) || port < 1024 || port > 65535)
            throw new ArgumentException(LocKey.Forward_Port.Text());
        var address = ForwardUpstream.Text.Trim();
        if (!Uri.TryCreate(address, UriKind.Absolute, out var uri) || uri.Scheme != "http" ||
            !string.IsNullOrEmpty(uri.UserInfo) || uri.AbsolutePath != "/" ||
            !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment))
            throw new ArgumentException(LocKey.Forward_Upstream.Text());
        var config = UserConfigService.Get();
        config.Forward = new ForwardSettings { Upstream = address, Port = port, StartWithDuckie = ForwardAutoStart.IsChecked == true };
        UserConfigService.Set(config);
    }

    private void ForwardStart_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!int.TryParse(ForwardPort.Text, out int port))
                throw new ArgumentException(LocKey.Forward_Port.Text());
            SaveSettings();
            LocalProxyService.Instance.Start(ForwardUpstream.Text.Trim(), port);
            ForwardUpstream.IsEnabled = ForwardPort.IsEnabled = ForwardStart.IsEnabled = false;
            ForwardStatus.Text = "http://127.0.0.1:" + port;
        }
        catch (Exception ex) { ForwardStatus.Text = ex.Message; }
    }

    private void ForwardStop_Click(object sender, RoutedEventArgs e)
    {
        LocalProxyService.Instance.Dispose();
        ForwardUpstream.IsEnabled = ForwardPort.IsEnabled = ForwardStart.IsEnabled = true;
        ForwardStatus.Text = LocKey.Forward_Stopped.Text();
    }

    private static async Task<string> ProbeAsync(string address, string url)
    {
        var target = new Uri(url);
        string label = target.Host + " · ";
        try
        {
            using var handler = new HttpClientHandler
            {
                Proxy = new WebProxy(address),
                AllowAutoRedirect = false
            };
            using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(20) };
            using var response = await client.GetAsync(target, HttpCompletionOption.ResponseHeadersRead);
            string status = label + $"HTTP {(int)response.StatusCode}";
            if (!response.IsSuccessStatusCode)
            {
                var location = response.Headers.Location;
                if ((int)response.StatusCode / 100 == 3 && location != null &&
                    new Uri(target, location).AbsolutePath.Equals("/block.cgi", StringComparison.OrdinalIgnoreCase))
                    return status + " · " + LocKey.Forward_Blocked.Text();
                return status + " " + response.ReasonPhrase;
            }
            string mediaType = response.Content.Headers.ContentType?.MediaType ?? "";
            if (mediaType.IndexOf("json", StringComparison.OrdinalIgnoreCase) < 0)
                return status + " · " + LocKey.Forward_UnexpectedResponse.Text();
            return status + " · " + LocKey.Forward_Ready.Text();
        }
        catch (TaskCanceledException) { return label + LocKey.Forward_Timeout.Text(); }
        catch (HttpRequestException ex) { return label + ex.GetBaseException().Message; }
    }

    private async void ForwardTest_Click(object sender, RoutedEventArgs e)
    {
        ForwardTest.IsEnabled = false;
        try
        {
            if (!LocalProxyService.Instance.IsRunning || !int.TryParse(ForwardPort.Text, out int port))
                throw new InvalidOperationException(LocKey.Forward_Stopped.Text());
            ForwardStatus.Text = LocKey.Forward_Testing.Text();
            string address = "http://127.0.0.1:" + port;
            var results = await Task.WhenAll(
                ProbeAsync(address, "https://api.nuget.org/v3/index.json"),
                ProbeAsync(address, "https://registry.npmjs.org/npm/latest"));
            if (LocalProxyService.Instance.IsRunning && int.TryParse(ForwardPort.Text, out int currentPort) && currentPort == port)
                ForwardStatus.Text = string.Join(Environment.NewLine, results);
        }
        catch (Exception ex)
        {
            ForwardStatus.Text = ex.Message;
        }
        finally { ForwardTest.IsEnabled = true; }
    }
}
