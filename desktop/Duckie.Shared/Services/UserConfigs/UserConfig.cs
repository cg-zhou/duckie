namespace Duckie.Shared.Services.UserConfigs;

[Serializable]
public class UserConfig
{
    public string[] SystemFavorites { get; set; }
    public PacConfig[] Pacs { get; set; } = [];
    public string Language { get; set; } = "en-US";
    public AppSettings App { get; set; } = new AppSettings();
    public NetworkSettings Network { get; set; } = new NetworkSettings();
    public LauncherConfig[] Launchers { get; set; } = [];
    public HotKeyConfig[] HotKeys { get; set; } = [];
}

public class HotKeyConfig
{
    public string ActionId { get; set; }
    public Duckie.Utils.HotKeys.HotKeyBinding Binding { get; set; } = new();
}

[Serializable]
public class LauncherConfig
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string Target { get; set; } = "";
    public string Arguments { get; set; } = "";
    public string WorkingDirectory { get; set; } = "";
    public bool HideConsole { get; set; }
}

[Serializable]
public class AppSettings
{
    /// <summary>
    /// 启动时最小化到托盘
    /// </summary>
    public bool StartMinimized { get; set; } = false;
    
    /// <summary>
    /// 关闭时最小化到托盘
    /// </summary>
    public bool MinimizeToTrayOnClose { get; set; } = false;
}

[Serializable]
public class NetworkSettings
{
    public const string BrowserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36";
    public NetworkRoute[] Routes { get; set; } = [];
    public string AppRoute { get; set; } = "system";
    public string UpstreamId { get; set; } = "direct";
    public bool WindowsAuth { get; set; } = true;
    public bool OverrideAgent { get; set; } = true;
    public string Agent { get; set; } = BrowserAgent;
    public int Port { get; set; } = 8200;
    public bool StartWithDuckie { get; set; }
}
[Serializable]
public class NetworkRoute
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; }
    public string Address { get; set; }
    public override string ToString() => Name;
}
