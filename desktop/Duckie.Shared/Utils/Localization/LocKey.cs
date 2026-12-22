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

    [Cn("网络")]
    [En("Network")]
    Network_Title,

    [Cn("应用")]
    [En("Apps")]
    Network_Apps,

    [Cn("路由")]
    [En("Routes")]
    Network_Routes,

    [Cn("自动选择网络接口")]
    [En("Automatic network interface")]
    Network_AutoInterface,

    [Cn("包源未返回预期的 JSON 响应。")]
    [En("The registry did not return the expected JSON response.")]
    Forward_UnexpectedResponse,

    [Cn("连接超时")]
    [En("Connection timed out")]
    Forward_Timeout,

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

    [Cn("已恢复原配置")]
    [En("Original settings restored")]
    RouteRestored,

    [Cn("路由已删除")]
    [En("Route deleted")]
    RouteDeleted,

    [Cn("保存")]
    [En("Save")]
    Forward_Save,

    [Cn("随 Duckie 启动代理")]
    [En("Start forwarding when Duckie starts")]
    Forward_AutoStart,

    [Cn("上游代理地址")]
    [En("Upstream HTTP address")]
    Forward_Upstream,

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

    [Cn("请先在「路由」中启动 Duckie 内置代理。")]
    [En("Start the Duckie proxy under Routes first.")]
    Forward_StartFirst,

    [Cn("以下工具有 Duckie 保存的代理备份：{0}。\n\n停止转发后，仍指向本地端口的工具将无法通过它联网。要先恢复原配置吗？\n\n是：恢复并继续　否：保留配置并继续　取消：返回")]
    [En("Duckie has saved proxy settings for {0}.\n\nTools using the local port may lose connectivity when forwarding stops. Restore their original settings first?\n\nYes: restore and continue. No: keep settings and continue. Cancel: go back.")]
    Forward_ConfirmStop,

    [Cn("无法安全恢复代理配置，操作已取消。请在网络页面检查配置。")]
    [En("Could not safely restore the proxy settings. Operation cancelled. Review Network settings.")]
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

    [Cn("启动参数（可选）")]
    [En("Arguments (optional)")]
    Launcher_Arguments,

    [Cn("工作目录（留空使用目标所在目录）")]
    [En("Working directory (defaults to the target folder)")]
    Launcher_Directory,

    [Cn("隐藏终端窗口")]
    [En("Hide console window")]
    Launcher_HideConsole,

    [Cn("请选择存在的工作目录或留空。")]
    [En("Choose an existing working directory or leave it blank.")]
    Launcher_InvalidDirectory,

    [Cn("{0} 执行失败，退出码为 {1}。")]
    [En("{0} failed with exit code {1}.")]
    Launcher_ScriptFailed,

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

    [Cn("系统默认")]
    [En("System default")]
    RouteSystem,

    [Cn("请检查名称、主机、端口或上游路由，避免重复或指向自身。")]
    [En("Check the name, host, port and upstream. Avoid duplicates and loops.")]
    RouteInvalid,

    [Cn("请先停止相关转发，或将使用此地址的应用及上游切换到其他路由。")]
    [En("Stop dependent forwarding or switch applications and upstream references to another route first.")]
    RouteUsed,

    [Cn("删除路由“{0}”？")]
    [En("Delete route “{0}”?")]
    RouteDelete,

    [Cn("HTTP 代理主机")]
    [En("HTTP proxy host")]
    RouteHost,

    [Cn("端口")]
    [En("Port")]
    RoutePort,

    [Cn("使用当前 Windows 凭据向上游代理认证")]
    [En("Authenticate to the upstream proxy with current Windows credentials")]
    RouteAuth,

    [Cn("自定义 User-Agent（HTTP 和 CONNECT）")]
    [En("Override User-Agent for HTTP and CONNECT")]
    RouteAgent,

    [Cn("上游路由")]
    [En("Upstream route")]
    RouteUpstream,

    [Cn("应用")]
    [En("Apply")]
    RouteApply,

    [Cn("添加路由")]
    [En("Add route")]
    RouteAddTitle,

    [Cn("编辑路由")]
    [En("Edit route")]
    RouteEditTitle,

    [Cn("失败")]
    [En("Failed")]
    RouteFailed,

    [Cn("测试")]
    [En("Test")]
    RouteProbe,

    [Cn("检查和下载更新")]
    [En("Check for and download updates")]
    RouteUpdates,

    [Cn("选择路由后立即生效。直连会清除工具的用户级代理，环境变量和项目设置仍可能覆盖它。")]
    [En("Route changes apply immediately. Direct clears user-level proxy settings. Environment or project settings may override them.")]
    RouteHint,

    [Cn("运行中")]
    [En("Running")]
    RouteRunning,

    [Cn("请先选择路由。")]
    [En("Choose a route first.")]
    RouteUnknown,

    [Cn("测试目标为 registry.npmjs.org。请先停止内置代理再修改其配置。")]
    [En("Tests use registry.npmjs.org. Stop the built-in proxy before editing it.")]
    RouteTest,
}
