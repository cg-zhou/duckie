using Duckie.Shared.Services.UserConfigs;
using Duckie.Shared.Utils.Localization;
using Duckie.Shared.Utils.Ui;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Media.Imaging;

namespace Duckie.Shared;

public sealed class SystemShortcut
{
    public static readonly SystemShortcut[] All =
    [
        new(LocKey.Shortcuts_System, "环境变量", "Environment Variables", "rundll32.exe", "sysdm.cpl,EditEnvironmentVariables"),
        new(LocKey.Shortcuts_System, "系统属性", "System Properties", "sysdm.cpl"),
        new(LocKey.Shortcuts_System, "服务管理", "Services", "services.msc"),
        new(LocKey.Shortcuts_System, "任务计划程序", "Task Scheduler", "taskschd.msc"),
        new(LocKey.Shortcuts_System, "计算机管理", "Computer Management", "compmgmt.msc"),
        new(LocKey.Shortcuts_System, "用户证书", "User Certificates", "certmgr.msc"),
        new(LocKey.Shortcuts_System, "控制面板", "Control Panel", "control.exe"),
        new(LocKey.Shortcuts_Network, "网络适配器", "Network Adapters", "ncpa.cpl"),
        new(LocKey.Shortcuts_Network, "代理设置", "Proxy Settings", "ms-settings:network-proxy"),
        new(LocKey.Shortcuts_Network, "Internet 选项", "Internet Options", "inetcpl.cpl"),
        new(LocKey.Shortcuts_Network, "Windows 防火墙", "Windows Firewall", "firewall.cpl"),
        new(LocKey.Shortcuts_Apps, "卸载程序", "Programs and Features", "appwiz.cpl"),
        new(LocKey.Shortcuts_Apps, "已安装的应用", "Installed Apps", "ms-settings:appsfeatures"),
        new(LocKey.Shortcuts_Apps, "启动应用", "Startup Apps", "ms-settings:startupapps"),
        new(LocKey.Shortcuts_Apps, "设备管理器", "Device Manager", "devmgmt.msc"),
        new(LocKey.Shortcuts_Apps, "磁盘管理", "Disk Management", "diskmgmt.msc"),
        new(LocKey.Shortcuts_Apps, "声音", "Sound", "mmsys.cpl"),
        new(LocKey.Shortcuts_Apps, "电源选项", "Power Options", "powercfg.cpl"),
        new(LocKey.Shortcuts_Diagnostics, "事件查看器", "Event Viewer", "eventvwr.msc"),
        new(LocKey.Shortcuts_Diagnostics, "任务管理器", "Task Manager", "taskmgr.exe"),
        new(LocKey.Shortcuts_Diagnostics, "资源监视器", "Resource Monitor", "resmon.exe"),
        new(LocKey.Shortcuts_Diagnostics, "可靠性监视器", "Reliability Monitor", "perfmon.exe", "/rel"),
        new(LocKey.Shortcuts_Diagnostics, "系统配置", "System Configuration", "msconfig.exe"),
        new(LocKey.Shortcuts_Diagnostics, "系统信息", "System Information", "msinfo32.exe")
    ];

    public LocKey Group { get; }
    private readonly string chinese;
    private readonly string english;
    private readonly string arguments;
    public string Target { get; }
    public string Command => (Target + " " + arguments).TrimEnd();
    public string Name => LocUtils.CurrentCulture.TwoLetterISOLanguageName == "zh" ? chinese : english;

    private SystemShortcut(LocKey group, string chinese, string english, string target, string arguments = "")
    {
        Group = group;
        this.chinese = chinese;
        this.english = english;
        Target = target;
        this.arguments = arguments;
    }

    public bool Matches(string query) =>
        new[] { chinese, english, Command }.Any(value => value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);

    public static SystemShortcut[] Favorites(UserConfig config)
    {
        // Missing in older profiles. An explicit empty array means the user removed every favorite.
        string[] ids = config.SystemFavorites ??
            ["rundll32.exe", "ncpa.cpl", "eventvwr.msc", "appwiz.cpl"];
        return ids.Distinct().Select(id => All.FirstOrDefault(tool => tool.Target == id))
            .Where(tool => tool != null).ToArray();
    }

    // Only accessed by the WPF and tray menus on the application UI thread.
    private BitmapSource pageIcon;
    private Bitmap trayIcon;
    private bool iconLoaded;

    public BitmapSource PageIcon
    {
        get
        {
            LoadIcon();
            return pageIcon;
        }
    }

    internal Bitmap TrayIcon
    {
        get
        {
            LoadIcon();
            return trayIcon;
        }
    }

    private void LoadIcon()
    {
        if (iconLoaded) return;
        iconLoaded = true;

        // Shell commands and URI targets have no associated tool icon of their own.
        string file = Target switch
        {
            "rundll32.exe" => "sysdm.cpl",
            "ms-settings:network-proxy" => "inetcpl.cpl",
            "ms-settings:appsfeatures" => "appwiz.cpl",
            "ms-settings:startupapps" => "taskmgr.exe",
            _ => Target
        };
        try
        {
            using var icon = Icon.ExtractAssociatedIcon(Path.Combine(Environment.SystemDirectory, file));
            if (icon == null) return;
            pageIcon = Imaging.CreateBitmapSourceFromHIcon(icon.Handle, System.Windows.Int32Rect.Empty,
                BitmapSizeOptions.FromEmptyOptions());
            pageIcon.Freeze();
            using var bitmap = icon.ToBitmap();
            trayIcon = new Bitmap(bitmap, 16, 16);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException
            or ExternalException or InvalidOperationException or NotSupportedException)
        {
            Trace.TraceWarning($"Cannot load icon for {file}: {ex.Message}");
        }
    }

    internal void ReleaseIcon()
    {
        trayIcon?.Dispose();
        trayIcon = null;
        pageIcon = null;
        iconLoaded = false;
    }

    public void Open()
    {
        var path = Target.StartsWith("ms-settings:", StringComparison.Ordinal)
            ? Target : Path.Combine(Environment.SystemDirectory, Target);
        try
        {
            using var process = Process.Start(new ProcessStartInfo(path, arguments)
            {
                UseShellExecute = true,
                WorkingDirectory = Environment.SystemDirectory
            });
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == 1223) { } // UAC cancelled
        catch (Win32Exception ex) { UiUtils.Error(ex, Name); }
    }
}
