namespace Duckie.Shared.Services.UserConfigs;

[Serializable]
public class UserConfig
{
    public string[] SystemFavorites { get; set; }
    public PacConfig[] Pacs { get; set; } = [];
    public string Language { get; set; } = "en-US";
    public AppSettings App { get; set; } = new AppSettings();
    public ForwardSettings Forward { get; set; } = new ForwardSettings();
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
public class ForwardSettings
{
    public string Upstream { get; set; } = "";
    public int Port { get; set; } = 8200;
    public bool StartWithDuckie { get; set; }
}