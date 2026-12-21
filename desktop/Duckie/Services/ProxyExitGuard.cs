using Duckie.Shared.Utils.Localization;
using System.Windows;

namespace Duckie.Services;

internal static class ProxyExitGuard
{
    internal static bool ShuttingDown { get; private set; }

    internal static void Shutdown()
    {
        ShuttingDown = true;
        Application.Current.Shutdown();
    }

    internal enum Decision { Cancel, Keep, Restore }

    internal static bool Resolve(IEnumerable<PackageProxySettings> files, Decision decision)
    {
        if (decision == Decision.Restore) PackageProxySettings.RestoreAll(files);
        return decision == Decision.Restore || decision == Decision.Keep;
    }

    internal static bool Confirm()
    {
        try
        {
            var local = NetworkRoutes.Load().LocalAddress();
            var tools = PackageProxySettings.Names
                .Select(name => (Name: name, Files: PackageProxySettings.ForTool(name)))
                .Where(tool => tool.Files.Any(file => file.CanRestore && file.Read().FirstOrDefault() == local)).ToArray();
            if (tools.Length == 0) return true;

            var names = string.Join(", ", tools.Select(tool => tool.Name));
            var answer = MessageBox.Show(LocKey.Forward_ConfirmStop.Text(names),
                "Duckie", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning, MessageBoxResult.Cancel);
            return Resolve(tools.SelectMany(tool => tool.Files), answer switch
            {
                MessageBoxResult.Yes => Decision.Restore,
                MessageBoxResult.No => Decision.Keep,
                _ => Decision.Cancel
            });
        }
        catch (Exception error)
        {
            MessageBox.Show(LocKey.Forward_RestoreFailed.Text() + Environment.NewLine + error.Message,
                "Duckie", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
    }
}
