namespace Duckie.Shared.Utils.Localization;

public enum LocKey
{
    [Cn("系统直达")]
    [En("System shortcuts")]
    Shortcuts_Title,

    [Cn("全部系统工具")]
    [En("All system tools")]
    Shortcuts_More,

    [Cn("搜索名称或命令")]
    [En("Search names or commands")]
    Shortcuts_Search,

    [Cn("没有匹配的系统工具")]
    [En("No matching tools")]
    Shortcuts_Empty,

    [Cn("收藏到托盘")]
    [En("Add to tray")]
    Shortcuts_Pin,

    [Cn("取消收藏")]
    [En("Remove from tray")]
    Shortcuts_Unpin,

    [Cn("常用")]
    [En("Favorites")]
    Shortcuts_Favorites,

    [Cn("系统管理")]
    [En("System administration")]
    Shortcuts_System,

    [Cn("网络")]
    [En("Network")]
    Shortcuts_Network,

    [Cn("应用和设备")]
    [En("Apps and devices")]
    Shortcuts_Apps,

    [Cn("诊断和维护")]
    [En("Diagnostics and maintenance")]
    Shortcuts_Diagnostics,

    [Cn("开发工具代理")]
    [En("Developer proxy")]
    Forward_Title,

    [Cn("代理连接（预览）")]
    [En("Proxy connection (preview)")]
    Forward_Connection,

    [Cn("开发工具")]
    [En("Development tools")]
    Forward_Tools,

    [Cn("包源未返回预期的 JSON 响应。")]
    [En("The registry did not return the expected JSON response.")]
    Forward_UnexpectedResponse,

    [Cn("连接超时")]
    [En("Connection timed out")]
    Forward_Timeout,

    [Cn("显示用户级配置。项目设置和环境变量可能覆盖这些值。测试访问工具的官方包源。")]
    [En("Shows user settings. Project settings and environment variables can override them. Tests use each tool’s public registry.")]
    Forward_ToolScope,

    [Cn("使用 Duckie")]
    [En("Use Duckie")]
    Forward_Use,

    [Cn("恢复原配置")]
    [En("Restore")]
    Forward_Restore,

    [Cn("刷新配置")]
    [En("Refresh")]
    Forward_Refresh,

    [Cn("正在测试…")]
    [En("Testing…")]
    Forward_Testing,

    [Cn("全部测试")]
    [En("Test all")]
    Forward_TestAll,

    [Cn("设置已保存")]
    [En("Settings saved")]
    Forward_Saved,

    [Cn("请先为此工具选择「使用 Duckie」。")]
    [En("Select “Use Duckie” for this tool first.")]
    Forward_ApplyFirst,

    [Cn("保存")]
    [En("Save")]
    Forward_Save,

    [Cn("随 Duckie 启动代理")]
    [En("Start forwarding when Duckie starts")]
    Forward_AutoStart,

    [Cn("使用当前 Windows 登录凭据连接上游代理地址。支持 HTTP 和 HTTPS。退出 Duckie 后停止。")]
    [En("Connect to an upstream HTTP proxy using your Windows identity. Supports HTTP and HTTPS. Stops when Duckie exits.")]
    Forward_Hint,

    [Cn("上游代理地址")]
    [En("Upstream HTTP address")]
    Forward_Upstream,

    [Cn("本地端口")]
    [En("Local port")]
    Forward_Port,

    [Cn("启动")]
    [En("Start")]
    Forward_Start,

    [Cn("停止")]
    [En("Stop")]
    Forward_Stop,

    [Cn("测试连接")]
    [En("Test connection")]
    Forward_Test,

    [Cn("未启动")]
    [En("Stopped")]
    Forward_Stopped,

    [Cn("请先启动代理，再为工具应用配置。")]
    [En("Start forwarding before applying tool settings.")]
    Forward_StartFirst,

    [Cn("以下工具有 Duckie 保存的代理备份：{0}。\n\n停止转发后，仍指向本地端口的工具将无法通过它联网。要先恢复原配置吗？\n\n是：恢复并继续　否：保留配置并继续　取消：返回")]
    [En("Duckie has saved proxy settings for {0}.\n\nTools using the local port may lose connectivity when forwarding stops. Restore their original settings first?\n\nYes: restore and continue. No: keep settings and continue. Cancel: go back.")]
    Forward_ConfirmStop,

    [Cn("无法安全恢复代理配置，操作已取消。请在开发工具代理页面检查配置。")]
    [En("Could not safely restore the proxy settings. Operation cancelled. Review Developer proxy settings.")]
    Forward_RestoreFailed,

    [Cn("连接测试成功")]
    [En("Connection test succeeded")]
    Forward_Ready,

    [Cn("运行")]
    [En("Run")]
    Launcher_Run,

    [Cn("暂无快捷启动项")]
    [En("No quick launch items yet")]
    Launcher_Empty,

    [Cn("添加应用程序或脚本，并可为其设置快捷键。")]
    [En("Add an application or script, then optionally assign a hotkey.")]
    Launcher_EmptyHint,

    [Cn("目标文件")]
    [En("Target file")]
    Launcher_Target,

    [Cn("浏览…")]
    [En("Browse…")]
    Launcher_Browse,

    [Cn("所有文件 (*.*)|*.*")]
    [En("All files (*.*)|*.*")]
    Launcher_FileFilter,

    [Cn("请输入名称并选择存在的目标文件。")]
    [En("Enter a name and select an existing target file.")]
    Launcher_InvalidInput,

    [Cn("启动失败")]
    [En("Launch failed")]
    Launcher_LaunchFailed,

    [Cn("启动项不存在。")]
    [En("The launch item does not exist.")]
    Launcher_NotFound,

    [Cn("目标文件不存在，请重新选择。")]
    [En("The target file does not exist. Please select it again.")]
    Launcher_TargetMissing,

    [Cn("确定删除“{0}”吗？")]
    [En("Delete ‘{0}’?")]
    Launcher_ConfirmDelete,

    [Cn("删除启动项")]
    [En("Delete launch item")]
    Launcher_DeleteTitle,

    [Cn("删除失败")]
    [En("Delete failed")]
    Launcher_DeleteFailed,

    [Cn("添加启动项")]
    [En("Add launch item")]
    Launcher_AddTitle,

    [Cn("编辑启动项")]
    [En("Edit launch item")]
    Launcher_EditTitle,

    [Cn("保存失败")]
    [En("Save failed")]
    Launcher_SaveFailed,

    [Cn("右键菜单")]
    [En("Context Menu")]
    Nav_ContextMenu,

    [Cn("当前配置")]
    [En("Current configuration")]
    ContextMenu_Current,

    [Cn("选择一种菜单样式，确认后会重启资源管理器。")]
    [En("Choose a menu style. File Explorer restarts after confirmation.")]
    ContextMenu_SelectionHint,

    [Cn("经典菜单")]
    [En("Classic menu")]
    ContextMenu_ClassicState,

    [Cn("系统默认")]
    [En("System default")]
    ContextMenu_DefaultState,

    [Cn("Windows 11 菜单")]
    [En("Windows 11 menu")]
    ContextMenu_DefaultPreview,

    [Cn("使用经典菜单")]
    [En("Use classic menu")]
    ContextMenu_ClassicAction,

    [Cn("恢复系统默认")]
    [En("Restore system default")]
    ContextMenu_DefaultAction,

    [Cn("切换到{0}")]
    [En("Switch to {0}")]
    ContextMenu_Note,

    [Cn("切换到{0}会重启资源管理器，是否继续？")]
    [En("Switching to {0} will restart File Explorer. Continue?")]
    ContextMenu_Confirm,

    [Cn("需要 Windows 11")]
    [En("Requires Windows 11")]
    ContextMenu_Unsupported,

    [Cn("正在切换…")]
    [En("Switching…")]
    ContextMenu_Applying,

    [Cn("已切换到{0}")]
    [En("Switched to {0}")]
    ContextMenu_Applied,

    [Cn("操作失败：{0}")]
    [En("Operation failed: {0}")]
    ContextMenu_Failed,

    // Unknown
    [Cn("Unknown {0}")]
    [En("Unknown {0}")]
    UnknownKey,

    // Application Title
    [Cn("Duckie")]
    [En("Duckie")]
    AppTitle,

    [Cn("一个轻巧的 Windows 工具箱。")]
    [En("A compact Windows toolbox.")]
    AppDescription,

    [Cn("Duckie 官网")]
    [En("Duckie website")]
    About_Website,

    [Cn("联系作者")]
    [En("Contact")]
    About_Contact,

    [Cn("轻量级开源实用工具")]
    [En("A lightweight open-source utility")]
    AppSubtitle,

    // Tray menu
    [Cn("设置 PAC")]
    [En("Set PAC")]
    Tray_SetPac,

    [Cn("无")]
    [En("None")]
    Tray_None,

    [Cn("应用 PAC 配置失败")]
    [En("Failed to apply PAC configuration")]
    Tray_FailedToApplyPac,

    [Cn("开机启动")]
    [En("Launch On Startup")]
    Tray_LaunchOnStartup,

    [Cn("语言")]
    [En("Language")]
    Tray_Language,

    [Cn("退出")]
    [En("Exit")]
    Tray_Exit,

    // Navigation Items
    [Cn("切换侧边菜单")]
    [En("Toggle sidebar")]
    Nav_ToggleSidebar,

    [Cn("音量")]
    [En("Volume")]
    Nav_Volume,

    [Cn("快捷键")]
    [En("Hotkey")]
    Nav_Hotkey,

    [Cn("快捷启动")]
    [En("Quick Launch")]
    Nav_Launcher,

    [Cn("PAC")]
    [En("PAC")]
    Nav_PAC,

    [Cn("音量")]
    [En("Volume")]
    Nav_VolumeControl,

    [Cn("关于")]
    [En("About")]
    Nav_About,

    [Cn("设置")]
    [En("Settings")]
    Nav_Settings,

    [Cn("语言")]
    [En("Language")]
    Nav_Language,

    // Window Titles
    [Cn("Duckie - PAC管理")]
    [En("Duckie - PAC Management")]
    Title_PAC,

    [Cn("Duckie - 音量控制")]
    [En("Duckie - Volume Control")]
    Title_VolumeControl,

    [Cn("Duckie - 热键管理")]
    [En("Duckie - Hotkey Management")]
    Title_HotkeyManagement,

    [Cn("Duckie - 代码生成")]
    [En("Duckie - Code Generation")]
    Title_CodeGeneration,

    [Cn("Duckie - 关于")]
    [En("Duckie - About")]
    Title_About,

    [Cn("Duckie - 设置")]
    [En("Duckie - Settings")]
    Title_Settings,

    // PAC Management
    [Cn("添加代理")]
    [En("Add PAC")]
    Btn_AddPAC,

    [Cn("编辑")]
    [En("Edit")]
    Btn_Edit,

    [Cn("删除")]
    [En("Delete")]
    Btn_Delete,

    [Cn("无代理")]
    [En("No PAC")]
    Label_NoPAC,

    [Cn("直接连接")]
    [En("Direct Connection")]
    Label_DirectConnection,

    // Dialog Titles
    [Cn("添加PAC配置")]
    [En("Add PAC Configuration")]
    Dialog_AddPAC,

    [Cn("编辑PAC配置")]
    [En("Edit PAC Configuration")]
    Dialog_EditPAC,

    [Cn("语言设置")]
    [En("Language Settings")]
    Dialog_LanguageSettings,

    [Cn("确认删除")]
    [En("Confirm Delete")]
    Dialog_ConfirmDelete,

    // Form Labels
    [Cn("配置名称：")]
    [En("Configuration Name:")]
    Label_ConfigName,

    [Cn("PAC地址：")]
    [En("PAC URL:")]
    Label_PACURL,

    [Cn("支持的格式：")]
    [En("Supported formats:")]
    Label_SupportedFormats,

    [Cn("• 网络地址：http://example.com/proxy.pac")]
    [En("• Network URL: http://example.com/proxy.pac")]
    Label_NetworkURL,

    [Cn("• 本地文件：file:///C:/proxy.pac")]
    [En("• Local file: file:///C:/proxy.pac")]
    Label_LocalFile,

    [Cn("选择语言：")]
    [En("Select Language:")]
    Label_SelectLanguage,

    [Cn("注意：语言更改将立即生效。")]
    [En("Note: Language changes will take effect immediately.")]
    Label_LanguageNote,

    [Cn("某些界面元素可能需要重启应用程序才能完全更新。")]
    [En("Some UI elements may require application restart to fully update.")]
    Label_LanguageRestart,

    // Status Messages
    [Cn("就绪")]
    [En("Ready")]
    Status_Ready,

    [Cn("PAC配置 '{0}' 添加成功")]
    [En("PAC configuration '{0}' added successfully")]
    Status_PACAdded,

    [Cn("PAC配置 '{0}' 更新成功")]
    [En("PAC configuration '{0}' updated successfully")]
    Status_PACUpdated,

    [Cn("PAC配置 '{0}' 删除成功")]
    [En("PAC configuration '{0}' deleted successfully")]
    Status_PACDeleted,

    [Cn("已清除代理")]
    [En("PAC cleared")]
    Status_PACCleared,

    [Cn("已切换到：{0}")]
    [En("Switched to: {0}")]
    Status_PACSwitch,

    [Cn("代理操作失败：{0}")]
    [En("PAC operation failed: {0}")]
    Status_PACFailed,

    // Error Messages
    [Cn("警告")]
    [En("Warning")]
    Error_Warning,

    [Cn("错误")]
    [En("Error")]
    Error_Error,

    [Cn("异常：{0}")]
    [En("Exception: {0}")]
    Error_Exception,

    [Cn("添加PAC失败。名称或URL可能已存在。")]
    [En("Failed to add PAC. Name or URL may already exist.")]
    Error_FailedToAddPAC,

    [Cn("更新PAC配置失败")]
    [En("Failed to update PAC configuration")]
    Error_FailedToUpdatePAC,

    [Cn("删除PAC配置失败")]
    [En("Failed to delete PAC configuration")]
    Error_FailedToDeletePAC,

    [Cn("加载PAC配置失败")]
    [En("Failed to load PAC configurations")]
    Error_FailedToLoadPAC,

    // Success Messages
    // Common Buttons
    [Cn("确定")]
    [En("OK")]
    Btn_OK,

    [Cn("取消")]
    [En("Cancel")]
    Btn_Cancel,

    [Cn("是")]
    [En("Yes")]
    Btn_Yes,

    [Cn("否")]
    [En("No")]
    Btn_No,

    // Confirmation Messages
    [Cn("确定要删除PAC配置 '{0}' 吗？")]
    [En("Are you sure you want to delete PAC configuration '{0}'?")]
    Confirm_DeletePAC,

    // Version Info
    [Cn("版本 {0}")]
    [En("Version {0}")]
    Version,

    [Cn("MSIX包：{0}")]
    [En("MSIX Package: {0}")]
    MSIXPackage,

    [Cn("由于Microsoft Store限制，某些功能可能受限")]
    [En("Some features may be limited due to Microsoft Store restrictions")]
    MSIXRestriction,

    [Cn("设置 - 语言")]
    [En("Settings - Language")]
    Settings_Language,

    [Cn("设置 - 快捷键")]
    [En("Settings - HotKeys")]
    Settings_HotKeys,

    [Cn("设置 - 应用程序")]
    [En("Settings - Application")]
    Settings_Application,

    [Cn("开机启动")]
    [En("Start with Windows")]
    Settings_StartWithWindows,

    [Cn("启动时最小化")]
    [En("Start minimized")]
    Settings_StartMinimized,

    [Cn("关闭时最小化到托盘")]
    [En("Minimize to tray on close")]
    Settings_MinimizeToTrayOnClose,

    [Cn("应用程序将在系统启动时自动运行")]
    [En("Application will automatically run when system starts")]
    Settings_StartWithWindows_Tooltip,

    [Cn("启动时不显示主窗口，直接最小化到托盘")]
    [En("Hide main window on startup and minimize to tray")]
    Settings_StartMinimized_Tooltip,

    [Cn("点击关闭按钮时最小化到托盘而不是退出")]
    [En("Minimize to tray instead of exit when close button is clicked")]
    Settings_MinimizeToTrayOnClose_Tooltip,

    [Cn("未设置")]
    [En("Not assigned")]
    Settings_HotKey_Unassigned,

    [Cn("已注册")]
    [En("Registered")]
    Settings_HotKey_Registered,

    [Cn("未注册，可能存在按键冲突")]
    [En("Not registered; the key combination may be in use")]
    Settings_HotKey_Unregistered,

    [Cn("循环切换快捷键")]
    [En("Cycle PAC hotkey")]
    PAC_CycleHotKey,

    [Cn("显示／隐藏 Duckie")]
    [En("Show/hide Duckie")]
    HotKey_ToggleWindow,

    [Cn("切换菜单风格")]
    [En("Toggle context menu style")]
    HotKey_ToggleContextMenu,

    [Cn("循环切换 PAC")]
    [En("Cycle PAC")]
    HotKey_CyclePac,

    [Cn("调小音量")]
    [En("Volume down")]
    HotKey_VolumeDown,

    [Cn("调大音量")]
    [En("Volume up")]
    HotKey_VolumeUp,

    [Cn("静音／取消静音")]
    [En("Mute/unmute")]
    HotKey_ToggleMute,

    [Cn("启动配置的目标")]
    [En("Launch configured target")]
    HotKey_LaunchTarget,

    [Cn("请按快捷键")]
    [En("Press a shortcut")]
    Settings_HotKey_Record,

    [Cn("点击后按下组合键；Esc 取消，Backspace 或 Delete 清除。")]
    [En("Click and press a shortcut. Esc cancels; Backspace or Delete clears.")]
    Settings_HotKey_Tooltip,

    [Cn("清除快捷键")]
    [En("Clear shortcut")]
    Settings_HotKey_Clear,

    [Cn("Esc 取消 · Delete 清除")]
    [En("Esc to cancel · Delete to clear")]
    Settings_HotKey_RecordHint,

    [Cn("添加")]
    [En("Add")]
    Tool_Add,

    [Cn("当前使用")]
    [En("Active")]
    PAC_Active,

    [Cn("系统中的其他配置")]
    [En("Other system configuration")]
    PAC_External,

    [Cn("不使用 PAC 自动配置")]
    [En("No automatic PAC configuration")]
    PAC_DirectDescription,

    [Cn("更多操作")]
    [En("More actions")]
    Tool_More,

    [Cn("复制地址")]
    [En("Copy address")]
    PAC_CopyAddress,

    [Cn("已复制地址")]
    [En("Address copied")]
    PAC_AddressCopied,

    [Cn("网络概览")]
    [En("Network overview")]
    Network_Title,

    [Cn("刷新")]
    [En("Refresh")]
    Network_Refresh,

    [Cn("网络连接")]
    [En("Network connections")]
    Network_Adapters,

    [Cn("代理服务")]
    [En("Proxy services")]
    Network_Proxies,

    [Cn("应用网络")]
    [En("Application connections")]
    Network_Apps,

    [Cn("管理关注的应用与本地代理")]
    [En("Manage watched apps and local proxies")]
    Network_Edit,

    [Cn("进程名，用逗号分隔，如 codex, msedge")]
    [En("Process names separated by commas, e.g. codex, msedge")]
    Network_AppHint,

    [Cn("本地代理，用逗号分隔，如 8100=Mihomo, 8200=Duckie")]
    [En("Local proxies separated by commas, e.g. 8100=Mihomo, 8200=Duckie")]
    Network_PortHint,

    [Cn("保存")]
    [En("Save")]
    Network_Save,

    [Cn("检查代理名称和端口（1–65535），端口不能重复。")]
    [En("Check proxy names and ports (1–65535). Ports must be unique.")]
    Network_Invalid,

    [Cn("无法刷新，显示的可能是旧数据。")]
    [En("Refresh failed. Data may be stale.")]
    Network_Failed,

    [Cn("无法保存网络概览偏好。")]
    [En("Could not save network preferences.")]
    Network_SaveError,

    [Cn("无法读取偏好，已使用默认值。")]
    [En("Could not read preferences. Using defaults.")]
    Network_LoadError,

    [Cn("每 5 秒刷新 TCP 连接 · {0}")]
    [En("TCP connections updated every 5 seconds · {0}")]
    Network_Time,

    [Cn("已连接")]
    [En("Connected")]
    Network_Up,

    [Cn("未连接")]
    [En("Disconnected")]
    Network_Down,

    [Cn("显示离线网卡")]
    [En("Show offline adapters")]
    Network_ShowOffline,

    [Cn("暂无记录")]
    [En("No entries")]
    Network_Empty,

    [Cn("网关")]
    [En("Gateway")]
    Network_Gateway,

    [Cn("候选服务")]
    [En("Possible proxy")]
    Network_Candidate,

    [Cn("监听中")]
    [En("Listening")]
    Network_Listening,

    [Cn("未见监听")]
    [En("No listener found")]
    Network_Missing,

    [Cn("未见匹配连接")]
    [En("No matching connections")]
    Network_Idle,

    [Cn("未运行")]
    [En("Not running")]
    Network_Stopped,

    [Cn("候选服务来自关注应用的本地连接或 Duckie 的代理环境变量。监听不代表代理可用。")]
    [En("Candidates come from watched apps’ local connections or Duckie’s proxy environment variables. A listener does not confirm proxy availability.")]
    Network_Notes,

    [Cn("同一服务进程使用的网卡，无法确认单个请求的出口")]
    [En("Interfaces used by the service process. The route of an individual request is unknown")]
    Network_Via,

    [Cn("本地连接")]
    [En("Local connections")]
    Network_Local,

    [Cn("按 TCP 本地地址匹配网卡，无法判断是否经过远端代理。")]
    [En("Matched by local TCP address. Remote proxy use is unknown.")]
    Network_Source,

    [Cn("按端口标记，实际监听进程")]
    [En("Label assigned by port. Listening process")]
    Network_Manual,

    [Cn("在上方管理关注的应用，添加进程名。")]
    [En("Add a process name under Manage watched apps.")]
    Network_NoApp,

    [Cn("正在读取网络连接…")]
    [En("Reading network connections…")]
    Network_Loading,
}
