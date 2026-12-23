using Duckie.Shared.Services.UserConfigs;
using Duckie.Shared.Utils.Localization;
using Duckie.Shared.Views;
using Duckie.Utils.Registry;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Duckie.Shared.Utils.Ui;

public class NotifyIconUtils
{
    private const string icoEmbeddedResourceName = "duck.ico";
    private static NotifyIcon notifyIcon;

    private static Action requestExit;

    public static void Initialize(Action exit)
    {
        requestExit = exit;
        notifyIcon = new NotifyIcon
        {
            Visible = true,
            Text = $"{LocKey.AppTitle.Text()} - {LocKey.AppSubtitle.Text()}",
            ContextMenuStrip = new ContextMenuStrip()
        };

        notifyIcon.Click += NotifyIcon_Click;
        notifyIcon.ContextMenuStrip.Opening += (sender, args) => RefreshContextMenu();
        EmbeddedLocalizationManager.Instance.LanguageChanged += OnLanguageChanged;

        ResetIco();
    }

    public static void Release()
    {
        EmbeddedLocalizationManager.Instance.LanguageChanged -= OnLanguageChanged;
        SetIcon(null);
        notifyIcon?.Dispose();
        notifyIcon = null;
        foreach (var tool in SystemShortcut.All) tool.ReleaseIcon();
    }

    private static void OnLanguageChanged(object sender, EventArgs e)
    {
        UiUtils.BeginInvoke(() =>
        {
            if (notifyIcon == null) return;
            notifyIcon.Text = $"{LocKey.AppTitle.Text()} - {LocKey.AppSubtitle.Text()}";
            RefreshContextMenu();
        });
    }

    private static void ResetIco()
    {
        if (AppUtils.TryGetEmbeddedResource(icoEmbeddedResourceName, out var stream))
        {
            SetIcon(stream);
        }
    }

    private static void SetIcon(Stream stream)
    {
        if (notifyIcon.Icon != null)
        {
            notifyIcon.Icon.Dispose();
        }

        if (stream != null)
        {
            var icon = new Icon(stream);
            notifyIcon.Icon = icon;
        }
        else
        {
            notifyIcon.Icon = null;
        }
    }

    private static void NotifyIcon_Click(object sender, EventArgs e)
    {
        if (e is MouseEventArgs mouseEventArgs)
        {
            if (mouseEventArgs.Button == MouseButtons.Left)
            {
                (AppEnv.MainWindow as IMainWindow).ToggleWindow();
            }
        }
    }


    public static void Notify(string text, string caption)
    {
        notifyIcon.ShowBalloonTip(3000, caption, text, ToolTipIcon.None);
    }

    public static void RefreshContextMenu()
    {
        var items = notifyIcon.ContextMenuStrip.Items;
        items.Clear();

        items.Add(new ToolStripMenuItem(LocKey.AppTitle.Text(), null, (s, e) => UiUtils.BeginInvoke(() => (AppEnv.MainWindow as IMainWindow)?.ToggleWindow())));
        items.Add(new ToolStripSeparator());

        var shortcuts = new ToolStripMenuItem(LocKey.Shortcuts_Title.Text());
        foreach (var tool in SystemShortcut.Favorites(UserConfigService.Get()))
            shortcuts.DropDownItems.Add(tool.Name, tool.TrayIcon, (_, _) => tool.Open());
        if (shortcuts.DropDownItems.Count > 0)
            shortcuts.DropDownItems.Add(new ToolStripSeparator());
        shortcuts.DropDownItems.Add(LocKey.Shortcuts_More.Text(), null, (_, _) =>
            UiUtils.BeginInvoke(() => (AppEnv.MainWindow as IMainWindow)?.ShowSystemShortcuts()));
        items.Add(shortcuts);

        var isChecked = RegistryUtils.StartUp.Get();
        items.Add(new ToolStripMenuItem(LocKey.Tray_LaunchOnStartup.Text(), null, (s, e) =>
        {
            var currentChecked = RegistryUtils.StartUp.Get();
            var newChecked = !currentChecked;

            // 直接更新注册表，注册表是唯一数据源
            RegistryUtils.StartUp.Set(newChecked);

            RefreshContextMenu();
        })
        {
            Checked = isChecked
        });

        var languageMenuItem = new ToolStripMenuItem(LocKey.Tray_Language.Text());
        var currentLanguage = LocUtils.CurrentCulture.Name;
        languageMenuItem.DropDownItems.Add(new ToolStripMenuItem("简体中文", null, (s, e) =>
            UiUtils.BeginInvoke(() => EmbeddedLocalizationManager.Instance.SwitchLanguage("zh-CN")))
        {
            Checked = currentLanguage == "zh-CN"
        });
        languageMenuItem.DropDownItems.Add(new ToolStripMenuItem("English", null, (s, e) =>
            UiUtils.BeginInvoke(() => EmbeddedLocalizationManager.Instance.SwitchLanguage("en-US")))
        {
            Checked = currentLanguage == "en-US"
        });
        items.Add(languageMenuItem);

        items.Add(new ToolStripMenuItem(LocKey.Tray_Exit.Text(), null, (s, e) => requestExit()));
    }
}
