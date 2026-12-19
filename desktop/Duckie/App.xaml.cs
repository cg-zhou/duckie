using Duckie.Services.PacManager;
using Duckie.Services;
using Duckie.Shared.Services.UserConfigs;
using Duckie.Shared.Utils.Localization;
using Duckie.Shared.Utils.Ui;
using Duckie.Utils.HotKeys;
using System.Windows;
using System.Windows.Threading;

namespace Duckie;

public partial class App : Application
{
    private SingleInstanceService singleInstance;

    private void Application_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        UiUtils.Warning($"Exception: {e.Exception.Message}{e.Exception.InnerException?.Message}", "Warning");
        e.Handled = true;
    }

    private void Application_Startup(object sender, StartupEventArgs e)
    {
        if (UpdateService.RunHelper(e.Args))
        {
            Shutdown();
            return;
        }
        singleInstance = new SingleInstanceService(() =>
        {
            if (!Dispatcher.HasShutdownStarted)
                Dispatcher.BeginInvoke(new Action(() => (MainWindow as Duckie.MainWindow)?.ShowWindow()));
        });
        if (!singleInstance.IsPrimary)
        {
            Shutdown();
            return;
        }

        LocUtils.Initialize();

        var forwardSettings = UserConfigService.Get().Forward ?? new ForwardSettings();
        if (forwardSettings.StartWithDuckie)
        {
            try { LocalProxyService.Instance.Start(forwardSettings.Upstream, forwardSettings.Port); }
            catch (Exception ex) { LocalProxyService.Instance.RecordError(ex.Message); }
        }

        // 创建主窗口
        var mainWindow = new MainWindow();
        MainWindow = mainWindow;

        NotifyIconUtils.Initialize(() =>
        {
            if (ProxyExitGuard.Confirm()) ProxyExitGuard.Shutdown();
        });
        NotifyIconUtils.RefreshContextMenu();

        HotKeyManager.RegisterServices();

        PacManagerService.RefreshIconBadge();

        // 检查是否启动时最小化
        var appSettings = UserConfigService.GetAppSettings();
        if (appSettings.StartMinimized)
        {
            // 不显示主窗口，直接最小化到托盘
            mainWindow.WindowState = WindowState.Minimized;
            mainWindow.ShowInTaskbar = false;
        }
        else
        {
            // 正常显示主窗口
            mainWindow.Show();
        }
        UpdateService.SignalReady(e.Args);
        _ = Task.Run(UpdateService.Cleanup);
    }

    private void Application_Exit(object sender, ExitEventArgs e)
    {
        if (singleInstance?.IsPrimary == true) NotifyIconUtils.Release();
        LocalProxyService.Instance.Dispose();
        singleInstance?.Dispose();
    }
}
