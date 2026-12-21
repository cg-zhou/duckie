using Duckie.Shared.Utils.Ui;
using Duckie.Services;
using Duckie.Shared.Services.UserConfigs;
using Duckie.Shared.Utils.Localization;
using System.Windows;
using System.Windows.Controls;
using static Duckie.Services.NetworkRoutes;
using static Duckie.Shared.Utils.Localization.LocKey;

namespace Duckie.Views;

public partial class NetworkView
{
    private const string NpmUrl = "https://registry.npmjs.org/is-number/latest";
    private readonly List<Func<Task>> tests = new();

    private void RefreshApps()
    {
        Apps.Children.Clear();
        tests.Clear();
        AddApp("Duckie", RouteUpdates.Text(), settings.AppRoute, null);
        foreach (var name in PackageProxySettings.Names)
        {
            try
            {
                var files = PackageProxySettings.ForTool(name);
                var values = files.Select(file => file.Read()).ToArray();
                var description = name == "NuGet" ? "HTTP(S)  " + PackageProxySettings.Display(values[0][0])
                    : name == "Yarn" && !values[0].SequenceEqual(values[1])
                    ? "Yarn 1  " + ProxyDescription(values[0]) + "\nYarn 2+  " + ProxyDescription(values[1])
                    : ProxyDescription(values[0]);
                var selected = settings.Choices().FirstOrDefault(route => values.All(row =>
                    row.Take(name == "NuGet" ? 1 : 2).All(value =>
                        string.Equals(value, route.Address, StringComparison.OrdinalIgnoreCase))));
                AddApp(name, description, selected?.Id, files);
            }
            catch (Exception ex) { AddRow(Apps, name, ex.Message, new WrapPanel()); }
        }
    }

    private static string ProxyDescription(string[] values) => string.Equals(values[0], values[1], StringComparison.Ordinal)
        ? "HTTP(S)  " + PackageProxySettings.Display(values[0])
        : "HTTP  " + PackageProxySettings.Display(values[0]) + "\nHTTPS  " + PackageProxySettings.Display(values[1]);

    private void AddApp(string name, string description, string current, PackageProxySettings[] files)
    {
        var choices = settings.Choices().ToList();
        if (files == null) choices.Insert(0, new NetworkRoute { Id = SystemDefault, Name = RouteSystem.Text() });
        var actions = new WrapPanel();
        var result = AddRow(Apps, name, description, actions);
        var picker = new ComboBox { Width = 148, VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 6, 0), ItemsSource = choices, SelectedValuePath = "Id", SelectedValue = current };
        picker.SetResourceReference(StyleProperty, "DesignSelect");
        System.Windows.Automation.AutomationProperties.SetName(picker, name);
        actions.Children.Add(picker);
        var apply = ActionButton(actions, RouteApply, () =>
        {
            if (picker.SelectedItem is not NetworkRoute route) throw new InvalidOperationException(RouteUnknown.Text());
            CheckRunning(route);
            if (files == null)
            {
                var next = Load();
                next.AppRoute = route.Id;
                Save(next);
            }
            else
            {
                PackageProxySettings.ApplyAll(files, route.Address);
                RefreshApps();
            }
            UiUtils.ShowToast(Forward_Saved.Text());
        }, result);
        apply.IsEnabled = false;
        picker.SelectionChanged += (_, _) =>
        {
            apply.IsEnabled = picker.SelectedItem is NetworkRoute selected && selected.Id != current;
            result.Visibility = Visibility.Collapsed;
        };
        if (files != null)
            ActionButton(actions, Forward_Restore, () =>
            {
                PackageProxySettings.RestoreAll(files);
                RefreshApps();
                UiUtils.ShowToast(RouteRestored.Text());
            }, result).IsEnabled = files.Any(file => file.CanRestore);

        tests.Add(TestButton(actions, result, async () =>
        {
            if (apply.IsEnabled) throw new InvalidOperationException(RouteUnknown.Text());
            if (files == null)
            {
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
                var release = await UpdateService.CheckAsync(timeout.Token);
                return (true, release.Tag);
            }
            if (current == null) throw new InvalidOperationException(RouteUnknown.Text());
            var route = settings.Resolve(current);
            if (files.Any(file => !string.Equals(file.Read()[name == "NuGet" ? 0 : 1], route.Address,
                StringComparison.OrdinalIgnoreCase))) throw new InvalidOperationException(RouteUnknown.Text());
            return await TestRoute(route, name == "NuGet" ? "https://api.nuget.org/v3/index.json" : NpmUrl);
        }));
    }

    private static void CheckRunning(NetworkRoute route)
    {
        if (route.Id == Local && !Proxy.IsRunning) throw new InvalidOperationException(Forward_StartFirst.Text());
    }

    private static Task<(bool, string)> TestRoute(NetworkRoute route, string url)
    {
        CheckRunning(route);
        return ProbeAsync(route.Address, url);
    }

    private static Func<Task> TestButton(Panel panel, TextBlock result, Func<Task<(bool, string)>> probe)
    {
        var button = new Button { Content = Forward_Test.Text() };
        button.SetResourceReference(StyleProperty, "DesignQuietButton");
        panel.Children.Add(button);
        async Task Run()
        {
            if (!button.IsEnabled) return;
            button.IsEnabled = false;
            Status(result, Forward_Testing.Text());
            try
            {
                var (ok, message) = await probe();
                Status(result, message, ok);
            }
            catch (Exception ex) { Status(result, ex.Message, false); }
            finally { button.IsEnabled = true; }
        }
        button.Click += async (_, _) => await Run();
        return Run;
    }

    private async void TestAll_Click(object sender, RoutedEventArgs e)
    {
        TestAllTools.IsEnabled = false;
        try { await Task.WhenAll(tests.Select(test => test())); }
        finally { TestAllTools.IsEnabled = true; }
    }
}
