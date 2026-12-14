using Duckie.Services;
using Duckie.Shared.Views.Common;
using Duckie.Shared.Utils.Localization;
using System.Net;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;

namespace Duckie.Views;

public partial class ForwardView
{
    private PackageProxySettings ToolSettings(string name) => new(name, ModernYarn.IsChecked == true);

    private TextBlock ToolResult(string name) => (TextBlock)FindName(name + "Result");

    private void RefreshTools_Click(object sender, RoutedEventArgs e) => RefreshTools();

    private void RefreshTools()
    {
        foreach (string name in PackageProxySettings.Names)
        {
            var display = (SettingRow)FindName(name + "Config");
            var restore = (Button)FindName(name + "Restore");
            if (display == null || restore == null) continue;
            try
            {
                var settings = ToolSettings(name);
                string[] values = settings.Read();
                display.Description = name == "NuGet"
                    ? "HTTP / HTTPS  " + PackageProxySettings.Display(values[0])
                    : "HTTP  " + PackageProxySettings.Display(values[0]) +
                      "    HTTPS  " + PackageProxySettings.Display(values[1]);
                restore.IsEnabled = settings.CanRestore;
            }
            catch (Exception ex)
            {
                display.Description = ex.Message;
                restore.IsEnabled = false;
            }
        }
    }

    private string LocalAddress() => int.TryParse(ForwardPort.Text, out int port) && port >= 1024 && port <= 65535
        ? $"http://127.0.0.1:{port}"
        : throw new ArgumentException(LocKey.Forward_Port.Text());

    private void ApplyTool_Click(object sender, RoutedEventArgs e)
    {
        string name = (string)((Button)sender).Tag;
        try
        {
            // Persist the chosen port so the applied tool address stays consistent after restart.
            SaveSettings();
            ToolSettings(name).Apply(LocalAddress());
            ToolResult(name).Text = LocKey.Forward_Saved.Text();
        }
        catch (Exception ex) { ToolResult(name).Text = ex is FormatException ? LocKey.Forward_Upstream.Text() : ex.Message; }
        RefreshTools();
    }

    private void RestoreTool_Click(object sender, RoutedEventArgs e)
    {
        string name = (string)((Button)sender).Tag;
        try
        {
            ToolSettings(name).Restore();
            ToolResult(name).Text = "";
        }
        catch (Exception ex) { ToolResult(name).Text = ex.Message; }
        RefreshTools();
    }

    private async void TestTool_Click(object sender, RoutedEventArgs e)
    {
        var button = (Button)sender;
        string name = (string)button.Tag;
        var result = ToolResult(name);
        button.IsEnabled = false;
        result.Text = LocKey.Forward_Testing.Text();
        try
        {
            string address = LocalAddress();
            var settings = ToolSettings(name).Read();
            if (!LocalProxyService.Instance.IsRunning ||
                !string.Equals(settings[name == "NuGet" ? 0 : 1], address, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(LocKey.Forward_ApplyFirst.Text());

            string url = name == "NuGet" ? "https://api.nuget.org/v3/index.json"
                : name == "Yarn" && ModernYarn.IsChecked != true ? "https://registry.yarnpkg.com/is-number/latest"
                : "https://registry.npmjs.org/is-number/latest";
            using var handler = new HttpClientHandler { Proxy = new WebProxy(address), UseProxy = true };
            using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(20) };
            using var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();
            if (response.Content.Headers.ContentType?.MediaType?.IndexOf("json", StringComparison.OrdinalIgnoreCase) < 0 ||
                response.Content.Headers.ContentType == null)
                throw new InvalidOperationException(LocKey.Forward_UnexpectedResponse.Text());
            result.Text = LocKey.Forward_Ready.Text() + $" · HTTP {(int)response.StatusCode}";
        }
        catch (Exception ex) { result.Text = ex.Message; }
        finally { button.IsEnabled = true; }
    }
}
