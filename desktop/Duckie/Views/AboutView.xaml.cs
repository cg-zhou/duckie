using Duckie.Shared.Utils;
using Duckie.Shared.Utils.Localization;
using Duckie.Shared.Services.UserConfigs;
using Duckie.Services;
using Duckie.Utils;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Controls;

namespace Duckie.Views;

public partial class AboutView : UserControl
{
    private string packageName;
    private CancellationTokenSource updateCancellation;
    private int updating;
    private UpdateService.Release availableRelease;
    private bool Chinese => UserConfigService.GetLanguage().StartsWith("zh", StringComparison.OrdinalIgnoreCase);
    private string Text(string chinese, string english) => Chinese ? chinese : english;

    public AboutView()
    {
        InitializeComponent();
        RefreshText();
        Loaded += AboutView_Loaded;
        Unloaded += (_, _) =>
        {
            EmbeddedLocalizationManager.Instance.LanguageChanged -= OnLanguageChanged;
            updateCancellation?.Cancel();
        };
    }

    private async void AboutView_Loaded(object sender, RoutedEventArgs e)
    {
        EmbeddedLocalizationManager.Instance.LanguageChanged += OnLanguageChanged;
        packageName = MsixPackageUtils.TryGetMsixPackageName(out var name) ? name : null;
        availableRelease = null;
        RefreshText();
        if (packageName == null) await RunUpdateAsync(false);
    }

    private void OnLanguageChanged(object sender, EventArgs e) => RefreshText();

    private void RefreshText()
    {
        versionText.Text = "v" + AppUtils.GetAppVersion();
        UpdateButton.Content = packageName == null ? Text("检查更新", "Check for updates") : Text("在商店更新", "Update in Store");
        UpdateTitle.Text = Text("版本更新", "Software updates");
        if (availableRelease != null) UpdateButton.Content = Text("下载更新", "Download update");
        if (packageName != null) UpdateStatus.Text = Text("通过 Microsoft Store 获取更新。", "Updates are available through Microsoft Store.");
        CancelUpdateButton.Content = Text("取消", "Cancel");
        UpdateButton.IsEnabled = updating == 0;
        RuntimeInfoBorder.Visibility = packageName == null ? Visibility.Collapsed : Visibility.Visible;
        if (packageName == null) return;
        RuntimeTitle.Text = LocKey.MSIXPackage.Text(packageName);
        RuntimeDescription.Text = LocKey.MSIXRestriction.Text();
    }

    private void OpenLink_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string uri)
            Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true });
    }

    private void CancelUpdate_Click(object sender, RoutedEventArgs e) => updateCancellation?.Cancel();

    private async void Update_Click(object sender, RoutedEventArgs e)
    {
        if (packageName != null)
        {
            Process.Start(new ProcessStartInfo("ms-windows-store://downloadsandupdates") { UseShellExecute = true });
            return;
        }
        await RunUpdateAsync(availableRelease != null);
    }

    private async System.Threading.Tasks.Task RunUpdateAsync(bool download)
    {
        if (Interlocked.CompareExchange(ref updating, 1, 0) != 0) return;
        UpdateButton.IsEnabled = false;
        CancelUpdateButton.Visibility = Visibility.Visible;
        updateCancellation = new CancellationTokenSource(TimeSpan.FromMinutes(5));
        try
        {
            UpdateStatus.Text = Text("正在从官网检查更新…", "Checking the official website…");
            var release = availableRelease ?? await UpdateService.CheckAsync(updateCancellation.Token);
            updateCancellation.Token.ThrowIfCancellationRequested();
            if (Version.Parse(release.Version) <= Version.Parse(AppUtils.GetAppVersion()))
            {
                UpdateStatus.Text = Text("当前已是最新版本。", "Duckie is up to date.");
                return;
            }
            UpdateStatus.Text = Text("发现新版本：v", "New version: v") + release.Version;
            availableRelease = release;
            if (!download) return;
            if (MessageBox.Show(Text($"发现 Duckie v{release.Version}。现在从官网下载？", $"Duckie v{release.Version} is available. Download it from the official website?"),
                "Duckie", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            var progress = new Progress<int>(percent => UpdateStatus.Text = Text($"正在下载并校验… {percent}%", $"Downloading and verifying… {percent}%"));
            var executable = await UpdateService.PrepareAsync(release, progress, updateCancellation.Token);
            updateCancellation.Token.ThrowIfCancellationRequested();
            CancelUpdateButton.Visibility = Visibility.Collapsed;
            UpdateStatus.Text = Text("下载校验完成，可以安装。", "Download verified and ready to install.");
            if (MessageBox.Show(Text("更新已准备就绪。现在退出并重启 Duckie 以安装？", "Update ready. Exit and restart Duckie to install now?"),
                "Duckie", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                UpdateService.Install(executable);
        }
        catch (OperationCanceledException) { UpdateStatus.Text = Text("更新已取消或超时。", "Update cancelled or timed out."); }
        catch (Exception ex)
        {
            UpdateStatus.Text = Text("更新失败，可通过下方官网链接手动下载。\n", "Update failed. Use the website link below to download manually.\n") + ex.Message;
        }
        finally
        {
            updateCancellation.Dispose();
            updateCancellation = null;
            Interlocked.Exchange(ref updating, 0);
            CancelUpdateButton.Visibility = Visibility.Collapsed;
            RefreshText();
        }
    }
}
