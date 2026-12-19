using Duckie.Shared.Services.UserConfigs;
using Duckie.Services;
using Duckie.Shared.Utils.Localization;
using System.Net;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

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
            ShowStatus(ForwardStatus, "http://127.0.0.1:" + settings.Port);
        }
        else if (!string.IsNullOrEmpty(LocalProxyService.Instance.LastError))
            ShowStatus(ForwardStatus, LocalProxyService.Instance.LastError, false);
    }

    private void ForwardSave_Click(object sender, RoutedEventArgs e)
    {
        try { SaveSettings(); ShowStatus(ForwardStatus, LocKey.Forward_Saved.Text()); }
        catch (Exception ex) { ShowStatus(ForwardStatus, ex.Message, false); }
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
            ShowStatus(ForwardStatus, "http://127.0.0.1:" + port);
        }
        catch (Exception ex) { ShowStatus(ForwardStatus, ex.Message, false); }
    }

    private void ForwardStop_Click(object sender, RoutedEventArgs e)
    {
        if (!ProxyExitGuard.Confirm()) return;
        RefreshTools();
        foreach (var name in PackageProxySettings.Names) ToolResult(name).Text = "";
        LocalProxyService.Instance.Dispose();
        ForwardUpstream.IsEnabled = ForwardPort.IsEnabled = ForwardStart.IsEnabled = true;
        ShowStatus(ForwardStatus, LocKey.Forward_Stopped.Text());
    }

    private static void ShowStatus(TextBlock block, string message, bool? success = null)
    {
        block.Text = StatusPrefix(success) + message;
        block.Foreground = StatusBrush(block, success);
    }

    private static string StatusPrefix(bool? success) => success == true ? "✓  " : success == false ? "✕  " : "";

    private static Brush StatusBrush(TextBlock block, bool? success) =>
        (Brush)block.FindResource(success == true ? "DesignSuccessBrush"
            : success == false ? "DesignErrorBrush" : "DesignMutedBrush");

    private static void AppendStatus(TextBlock block, string message, bool? success)
    {
        block.Inlines.Add(new Run(StatusPrefix(success) + message)
        {
            Foreground = StatusBrush(block, success)
        });
    }

    private static async Task<(bool Success, string Message)> ProbeAsync(string address, string url)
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

    private async void ForwardTest_Click(object sender, RoutedEventArgs e)
    {
        ForwardTest.IsEnabled = false;
        try
        {
            if (!LocalProxyService.Instance.IsRunning || !int.TryParse(ForwardPort.Text, out int port))
                throw new InvalidOperationException(LocKey.Forward_Stopped.Text());
            ShowStatus(ForwardStatus, LocKey.Forward_Testing.Text());
            string address = "http://127.0.0.1:" + port;
            var results = await Task.WhenAll(
                ProbeAsync(address, "https://api.nuget.org/v3/index.json"),
                ProbeAsync(address, "https://registry.npmjs.org/npm/latest"));
            if (LocalProxyService.Instance.IsRunning && int.TryParse(ForwardPort.Text, out int currentPort) && currentPort == port)
            {
                ForwardStatus.Inlines.Clear();
                foreach (var result in results)
                {
                    if (ForwardStatus.Inlines.Count > 0) ForwardStatus.Inlines.Add(new LineBreak());
                    AppendStatus(ForwardStatus, result.Message, result.Success);
                }
            }
        }
        catch (Exception ex)
        {
            ShowStatus(ForwardStatus, ex.Message, false);
        }
        finally { ForwardTest.IsEnabled = true; }
    }
}
