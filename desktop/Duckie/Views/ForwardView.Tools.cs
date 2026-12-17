using Duckie.Services;
using Duckie.Shared.Views.Common;
using Duckie.Shared.Utils.Localization;
using System.Windows;
using System.Windows.Controls;

namespace Duckie.Views;

public partial class ForwardView
{
    private PackageProxySettings[] ToolSettings(string name) => name == "Yarn"
        ? new[] { new PackageProxySettings(name), new PackageProxySettings(name, true) }
        : new[] { new PackageProxySettings(name) };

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
                display.Description = string.Join("\n", settings.Select((setting, index) =>
                {
                    string[] values = setting.Read();
                    string prefix = name == "Yarn" ? (index == 0 ? "Yarn 1  " : "Yarn 2+  ") : "";
                    return prefix + (name == "NuGet"
                        ? "HTTP / HTTPS  " + PackageProxySettings.Display(values[0])
                        : "HTTP  " + PackageProxySettings.Display(values[0]) +
                          "    HTTPS  " + PackageProxySettings.Display(values[1]));
                }));
                restore.IsEnabled = settings.Any(setting => setting.CanRestore);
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
            string address = LocalAddress();
            foreach (var settings in ToolSettings(name)) settings.Apply(address);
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
            foreach (var settings in ToolSettings(name).Where(setting => setting.CanRestore)) settings.Restore();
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
            var settings = ToolSettings(name);
            if (!LocalProxyService.Instance.IsRunning ||
                settings.Any(setting => !string.Equals(setting.Read()[name == "NuGet" ? 0 : 1], address, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException(LocKey.Forward_ApplyFirst.Text());

            string url = name == "NuGet" ? "https://api.nuget.org/v3/index.json"
                : "https://registry.npmjs.org/is-number/latest";
            result.Text = await ProbeAsync(address, url);
        }
        catch (Exception ex) { result.Text = ex.Message; }
        finally { button.IsEnabled = true; }
    }
}
