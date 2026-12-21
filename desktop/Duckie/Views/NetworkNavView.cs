using Duckie.Shared;
using Duckie.Shared.Utils.Localization;
using Duckie.Shared.Views.Common;
using System.Windows.Controls;

namespace Duckie.Views;

public class NetworkNavView : INavView
{
    public IconType IconType => IconType.Globe;
    public LocKey NameLocKey => LocKey.Network_Title;
    public NavMenuPosition NavMenuPosition => NavMenuPosition.Top;
    public int NavMenuOrder => 0;
    public UserControl CreateView() => new NetworkView();
}
