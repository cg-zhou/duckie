using Duckie.Shared.Utils.Ui;
using Duckie.Services;
using Duckie.Shared.Services.UserConfigs;
using Duckie.Shared.Utils.Localization;
using System.Windows;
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
            catch (Exception ex) { AddRow(Apps, name, ex.Message); }
        }
    }

    private static string ProxyDescription(string[] values) => string.Equals(values[0], values[1], StringComparison.Ordinal)
        ? "HTTP(S)  " + PackageProxySettings.Display(values[0])
        : "HTTP  " + PackageProxySettings.Display(values[0]) + "\nHTTPS  " + PackageProxySettings.Display(values[1]);

    private void AddApp(string name, string description, string current, PackageProxySettings[] files)
    {
        var choices = settings.Choices().ToList();
        if (files == null) choices.Insert(0, new NetworkRoute { Id = SystemDefault, Name = RouteSystem.Text() });
        var row = AddRow(Apps, name, description);
        var picker = row.Picker;
        picker.Visibility = Visibility.Visible;
        picker.ItemsSource = choices;
        picker.SelectedValue = current;
        picker.SelectionChanged += (_, _) =>
        {
            if (picker.SelectedItem is not NetworkRoute route || route.Id == current) return;
            try
            {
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
            }
            catch (Exception ex)
            {
                RefreshApps();
                UiUtils.ShowToast(ex.Message, true);
            }
        };

        if (files != null)
            row.AddAction(Forward_Restore, () =>
            {
                PackageProxySettings.RestoreAll(files);
                RefreshApps();
                UiUtils.ShowToast(RouteRestored.Text());
            }).IsEnabled = files.Any(file => file.CanRestore);

        tests.Add(row.AddTest(async () =>
        {
            if (files == null)
            {
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
                var release = await UpdateService.CheckAsync(timeout.Token);
                return (true, UpdateService.ReleasePage + " · " + release.Tag);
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

    private async void TestAll_Click(object sender, RoutedEventArgs e)
    {
        TestAllTools.IsEnabled = false;
        try { await Task.WhenAll(tests.Select(test => test())); }
        finally { TestAllTools.IsEnabled = true; }
    }
}
