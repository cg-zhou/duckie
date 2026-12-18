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
                var values = settings.Select(setting => setting.Read()).ToArray();
                if (name == "NuGet")
                    display.Description = "HTTP(S)  " + PackageProxySettings.Display(values[0][0]);
                else if (name == "Yarn" && !values[0].SequenceEqual(values[1]))
                    display.Description = "Yarn 1  " + ProxyDescription(values[0]) + "\nYarn 2+  " + ProxyDescription(values[1]);
                else
                    display.Description = ProxyDescription(values[0]);
                restore.IsEnabled = settings.Any(setting => setting.CanRestore);
            }
            catch (Exception ex)
            {
                display.Description = ex.Message;
                restore.IsEnabled = false;
            }
        }
    }

    private static string ProxyDescription(string[] values) => string.Equals(values[0], values[1], StringComparison.Ordinal)
        ? "HTTP(S)  " + PackageProxySettings.Display(values[0])
        : "HTTP  " + PackageProxySettings.Display(values[0]) + "\nHTTPS  " + PackageProxySettings.Display(values[1]);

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
            ShowStatus(ToolResult(name), LocKey.Forward_Saved.Text());
        }
        catch (Exception ex) { ShowStatus(ToolResult(name), ex is FormatException ? LocKey.Forward_Upstream.Text() : ex.Message, false); }
        RefreshTools();
    }

    private void RestoreTool_Click(object sender, RoutedEventArgs e)
    {
        string name = (string)((Button)sender).Tag;
        try
        {
            foreach (var settings in ToolSettings(name).Where(setting => setting.CanRestore)) settings.Restore();
            ShowStatus(ToolResult(name), "");
        }
        catch (Exception ex) { ShowStatus(ToolResult(name), ex.Message, false); }
        RefreshTools();
    }

    private async void TestTool_Click(object sender, RoutedEventArgs e)
    {
        await TestToolAsync((string)((Button)sender).Tag);
    }

    private async void TestAllTools_Click(object sender, RoutedEventArgs e)
    {
        TestAllTools.IsEnabled = false;
        try { await Task.WhenAll(PackageProxySettings.Names.Select(TestToolAsync)); }
        finally { TestAllTools.IsEnabled = true; }
    }

    private async Task TestToolAsync(string name)
    {
        var button = (Button)FindName(name + "Test");
        if (!button.IsEnabled) return;
        var result = ToolResult(name);
        button.IsEnabled = false;
        ShowStatus(result, LocKey.Forward_Testing.Text());
        try
        {
            string address = LocalAddress();
            var settings = ToolSettings(name);
            if (!LocalProxyService.Instance.IsRunning)
                throw new InvalidOperationException(LocKey.Forward_Stopped.Text());
            if (settings.Any(setting => !string.Equals(setting.Read()[name == "NuGet" ? 0 : 1], address, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException(LocKey.Forward_ApplyFirst.Text());

            string url = name == "NuGet" ? "https://api.nuget.org/v3/index.json"
                : "https://registry.npmjs.org/is-number/latest";
            var probe = await ProbeAsync(address, url);
            ShowStatus(result, probe.Message, probe.Success);
        }
        catch (Exception ex) { ShowStatus(result, ex.Message, false); }
        finally { button.IsEnabled = true; }
    }
}
