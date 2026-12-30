namespace Duckie.Shared.Services.UserConfigs;

[Serializable]
public class UserConfig
{
    public string[] SystemFavorites { get; set; }
    public string Language { get; set; } = "en-US";
    public AppSettings App { get; set; } = new AppSettings();
    // Read the selected external route from pre-0.17 profiles only.
    [System.Xml.Serialization.XmlAnyElement("Network")]
    public System.Xml.XmlElement LegacyNetwork
    {
        get => null;
        set
        {
            var id = value?["AppRoute"]?.InnerText;
            if (string.IsNullOrEmpty(id) || id is "system" or "local" or "direct") return;
            foreach (System.Xml.XmlElement route in value.SelectNodes("Routes/NetworkRoute"))
                if (route["Id"]?.InnerText == id && IsValidUpdateProxy(route["Address"]?.InnerText))
                    UpdateProxy = route["Address"].InnerText;
        }
    }

    private string updateProxy = "";
    public string UpdateProxy
    {
        get => updateProxy;
        set => updateProxy = value is null or "direct" ? "" : value;
    }

    public static bool IsValidUpdateProxy(string address) =>
        address == "" ||
        (Uri.TryCreate(address, UriKind.Absolute, out var uri) &&
         uri.Scheme == Uri.UriSchemeHttp && uri.Port > 0 && uri.UserInfo.Length == 0 &&
         uri.PathAndQuery == "/" && uri.Fragment.Length == 0 && !address.Contains("@"));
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
