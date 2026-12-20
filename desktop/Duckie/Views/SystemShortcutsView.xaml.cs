using Duckie.Shared;
using Duckie.Shared.Services.UserConfigs;
using Duckie.Shared.Utils.Localization;
using Duckie.Shared.Utils.Ui;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Duckie.Views;

public partial class SystemShortcutsView : UserControl
{
    private SystemShortcut[] favorites = SystemShortcut.Favorites(UserConfigService.Get());
    private SystemShortcut firstMatch;

    public SystemShortcutsView()
    {
        InitializeComponent();
        Refresh();
        EmbeddedLocalizationManager.Instance.LanguageChanged += (_, _) => Dispatcher.Invoke(Refresh);
    }

    public void ResetSearch()
    {
        Search.Clear();
        Scroll.ScrollToTop();
        Search.Focus();
    }

    private void Refresh()
    {
        string query = Search.Text.Trim();
        Hint.Visibility = Search.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        var results = favorites.Concat(SystemShortcut.All.Except(favorites))
            .Where(tool => tool.Matches(query)).ToArray();
        firstMatch = results.FirstOrDefault();
        Empty.Visibility = results.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        Groups.ItemsSource = results.GroupBy(tool => favorites.Contains(tool) ? LocKey.Shortcuts_Favorites : tool.Group)
            .Select(group => new
            {
                Title = group.Key.Text(),
                Tools = group.Select(tool => new
                {
                    Tool = tool,
                    Star = favorites.Contains(tool) ? "★" : "☆",
                    Action = (favorites.Contains(tool) ? LocKey.Shortcuts_Unpin : LocKey.Shortcuts_Pin).Text() + " · " + tool.Name
                })
            });
    }

    private void SearchChanged(object sender, TextChangedEventArgs e)
    {
        if (!IsInitialized) return;
        Refresh();
        Scroll.ScrollToTop();
    }

    private void SearchKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) Search.Clear();
        if (e.Key == Key.Enter && !string.IsNullOrWhiteSpace(Search.Text)) firstMatch?.Open();
    }

    private void OpenTool(object sender, RoutedEventArgs e) => ((SystemShortcut)((Button)sender).Tag).Open();

    private void ToggleFavorite(object sender, RoutedEventArgs e)
    {
        var tool = (SystemShortcut)((Button)sender).Tag;
        var updated = favorites.ToList();
        if (!updated.Remove(tool)) updated.Add(tool);
        try
        {
            var config = UserConfigService.Get();
            config.SystemFavorites = updated.Select(entry => entry.Target).ToArray();
            UserConfigService.Set(config);
            favorites = updated.ToArray();
            Refresh();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            UiUtils.Error(ex, tool.Name);
        }
    }
}
