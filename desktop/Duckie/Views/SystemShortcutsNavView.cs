using Duckie.Shared;
using Duckie.Shared.Utils.Localization;
using Duckie.Shared.Views.Common;
using System.Windows.Controls;

namespace Duckie.Views;

public class SystemShortcutsNavView : INavView
{
    public IconType IconType => IconType.Search;
    public LocKey NameLocKey => LocKey.Shortcuts_Title;
    public NavMenuPosition NavMenuPosition => NavMenuPosition.Top;
    public int NavMenuOrder => 4;
    public UserControl CreateView() => new SystemShortcutsView();
}
