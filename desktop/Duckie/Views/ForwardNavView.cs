using Duckie.Shared;
using Duckie.Shared.Utils.Localization;
using Duckie.Shared.Views.Common;
using System.Windows.Controls;

namespace Duckie.Views;

public class ForwardNavView : INavView
{
    public IconType IconType => IconType.Globe;
    public LocKey NameLocKey => LocKey.Forward_Title;
    public NavMenuPosition NavMenuPosition => NavMenuPosition.Top;
    public int NavMenuOrder => 3;
    public UserControl CreateView() => new ForwardView();
}
