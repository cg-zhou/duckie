using Duckie.Shared.Services.UserConfigs;
using Duckie.Shared.Utils.Localization;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Duckie.Windows.Services.Launcher;

public partial class LauncherEditContent : UserControl
{
    private readonly string id;
    public LauncherConfig LauncherConfig { get; private set; }

    public LauncherEditContent(LauncherConfig config = null)
    {
        InitializeComponent();
        id = config?.Id ?? Guid.NewGuid().ToString("N");
        NameTextBox.Text = config?.Name ?? "";
        TargetTextBox.Text = config?.Target ?? "";
        ArgumentsTextBox.Text = config?.Arguments ?? "";
        DirectoryTextBox.Text = config?.WorkingDirectory ?? "";
        HideConsoleCheckBox.IsChecked = config?.HideConsole ?? false;
        NameTextBox.Focus();
    }

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        var picker = new Microsoft.Win32.OpenFileDialog { Filter = LocKey.Launcher_FileFilter.Text() };
        if (picker.ShowDialog() == true) TargetTextBox.Text = picker.FileName;
    }

    private void BrowseDirectory_Click(object sender, RoutedEventArgs e)
    {
        using var picker = new System.Windows.Forms.FolderBrowserDialog
        {
            SelectedPath = Environment.ExpandEnvironmentVariables(DirectoryTextBox.Text.Trim())
        };
        if (picker.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            DirectoryTextBox.Text = picker.SelectedPath;
    }

    public bool ValidateAndCreateConfig()
    {
        var name = NameTextBox.Text.Trim();
        var path = TargetTextBox.Text.Trim();
        var target = Environment.ExpandEnvironmentVariables(path);
        if (string.IsNullOrWhiteSpace(name) || !Path.IsPathRooted(target) || !File.Exists(target))
        {
            MessageBox.Show(LocKey.Launcher_InvalidInput.Text());
            return false;
        }
        var directory = DirectoryTextBox.Text.Trim();
        var expanded = Environment.ExpandEnvironmentVariables(directory);
        if (directory.Length > 0 && (!Path.IsPathRooted(expanded) || !Directory.Exists(expanded)))
        {
            MessageBox.Show(LocKey.Launcher_InvalidDirectory.Text());
            return false;
        }
        LauncherConfig = new LauncherConfig
        {
            Id = id, Name = name, Target = path,
            Arguments = ArgumentsTextBox.Text.Trim(),
            WorkingDirectory = directory,
            HideConsole = HideConsoleCheckBox.IsChecked == true
        };
        return true;
    }
}
