using Duckie.Shared;
using Duckie.Shared.Services.UserConfigs;
using Duckie.Shared.Utils;
using Duckie.Shared.Utils.Localization;
using Duckie.Shared.Views;
using Duckie.Windows.Services.Launcher;
using Duckie.Views.Controls;
using Duckie.Views;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Duckie;

public partial class MainWindow : Window, IMainWindow
{
    private bool _isSidebarCollapsed = false;
    private const double CollapsedWidth = 54;
    private const double ExpandedWidth = 160;

    private NavModel[] navModels = Array.Empty<NavModel>();

    private class NavModel
    {
        public NavigationMenuItem NavMenuItem { get; set; }
        public INavView NavView { get; set; }
        public UserControl UserControl { get; set; }
    }

    private static string LastToolPath => Path.Combine(AppUtils.AppDataFolder, "last-tool.txt");

    private static string ReadLastTool()
    {
        try { return File.Exists(LastToolPath) ? File.ReadAllText(LastToolPath) : null; }
        catch (IOException) { return null; }
        catch (UnauthorizedAccessException) { return null; }
    }

    private static void RememberTool(INavView view)
    {
        if (view.NavMenuPosition != NavMenuPosition.Top) return;
        try
        {
            Directory.CreateDirectory(AppUtils.AppDataFolder);
            File.WriteAllText(LastToolPath, view.GetType().Name);
        }
        // Navigation must still work with a read-only profile.
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    public MainWindow()
    {
        AppEnv.MainWindow = this;

        InitializeComponent();

        var navViews = ReflectUtils.Get<INavView>(typeof(MainWindow).Assembly, typeof(LauncherNavView).Assembly);
        navModels = navViews
            .OrderBy(x => x.NavMenuPosition)
            .ThenBy(x => x.NavMenuOrder)
            .Select(CreateNavModel)
            .ToArray();

        var last = ReadLastTool();
        var selected = navModels.FirstOrDefault(m => m.NavView.NavMenuPosition == NavMenuPosition.Top
            && m.NavView.GetType().Name == last);
        RefreshNavMenu((selected ?? navModels.FirstOrDefault())?.NavMenuItem);

        // 添加关闭事件处理
        this.Closing += MainWindow_Closing;
    }

    private NavModel CreateNavModel(INavView navView)
    {
        var navMenuItem = new NavigationMenuItem();
        navMenuItem.IconType = navView.IconType;
        navMenuItem.SetBinding(NavigationMenuItem.TextProperty,
            new Binding(nameof(EmbeddedLocalizationManager.CurrentCulture))
            {
                Source = EmbeddedLocalizationManager.Instance,
                Converter = new LocalizationConverter(),
                ConverterParameter = new LocalizationParameter { Key = navView.NameLocKey },
                Mode = BindingMode.OneWay
            });
        navMenuItem.Click += (_, _) =>
        {
            RefreshNavMenu(navMenuItem);
            RememberTool(navView);
        };

        var view = navView.CreateView();
        navViewContainer.Children.Add(view);

        switch (navView.NavMenuPosition)
        {
            case NavMenuPosition.Top:
                topNavMenuContainer.Children.Add(navMenuItem);
                break;
            case NavMenuPosition.Bottom:
                bottomNavMenuContainer.Children.Add(navMenuItem);
                break;
        }

        return new NavModel
        {
            NavMenuItem = navMenuItem,
            NavView = navView,
            UserControl = view
        };
    }

    private void RefreshNavMenu(NavigationMenuItem selectedNavMenuItem)
    {
        foreach (var navModel in navModels)
        {
            var isSelected = selectedNavMenuItem == navModel.NavMenuItem;
            navModel.NavMenuItem.IsSelected = isSelected;
            navModel.UserControl.Visibility = isSelected ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    public void ShowSystemShortcuts()
    {
        var model = navModels.Single(m => m.NavView is SystemShortcutsNavView);
        RefreshNavMenu(model.NavMenuItem);
        RememberTool(model.NavView);
        ShowWindow();
        ((SystemShortcutsView)model.UserControl).ResetSearch();
    }

    public void ToggleWindow()
    {
        if (Visibility == Visibility.Visible && WindowState != WindowState.Minimized)
        {
            Hide();
        }
        else
        {
            ShowWindow();
        }
    }

    public void ShowWindow()
    {
        Show();
        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        ShowInTaskbar = true;
        Activate();
    }

    private void ToggleButton_Click(object sender, RoutedEventArgs e)
    {
        _isSidebarCollapsed = !_isSidebarCollapsed;
        var direction = _isSidebarCollapsed ? -1d : 1d;
        var previous = MenuArrowScale.ScaleX;
        MenuArrowScale.ScaleX = direction;
        MenuArrowScale.BeginAnimation(ScaleTransform.ScaleXProperty, SystemParameters.ClientAreaAnimation
            ? new DoubleAnimation(previous, direction, TimeSpan.FromMilliseconds(150))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut },
                FillBehavior = FillBehavior.Stop
            }
            : null);

        SidebarColumn.MinWidth = _isSidebarCollapsed ? CollapsedWidth : ExpandedWidth;
        SidebarColumn.Width = _isSidebarCollapsed
            ? new GridLength(CollapsedWidth)
            : GridLength.Auto;

        foreach (var navModel in navModels)
        {
            navModel.NavMenuItem.IsTextVisible = !_isSidebarCollapsed;
        }
    }

    private void MainWindow_Closing(object sender, CancelEventArgs e)
    {
        var appSettings = UserConfigService.GetAppSettings();
        
        if (appSettings.MinimizeToTrayOnClose)
        {
            // 最小化到托盘而不是退出
            e.Cancel = true;
            Hide();
        }
    }
}
