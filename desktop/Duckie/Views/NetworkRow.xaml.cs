using Duckie.Shared.Utils.Localization;
using Duckie.Shared.Utils.Ui;
using System.Diagnostics;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;

namespace Duckie.Views;

public partial class NetworkRow : UserControl
{
    internal NetworkRow(string name, string description)
    {
        InitializeComponent();
        Title.Text = name;
        Title.ToolTip = name;
        Description.Text = description;
        Description.ToolTip = description;
        AutomationProperties.SetName(Picker, name);
        SizeChanged += (_, _) =>
        {
            bool narrow = ActualWidth < 500;
            Grid.SetColumnSpan(Summary, narrow ? 2 : 1);
            Grid.SetRow(Feedback, narrow ? 1 : 0);
            Grid.SetColumn(Feedback, narrow ? 0 : 1);
            Grid.SetColumnSpan(Feedback, narrow ? 2 : 1);
            Feedback.HorizontalAlignment = HorizontalAlignment.Right;
            Feedback.Margin = new Thickness(0, narrow ? 6 : 0, 0, 0);
        };
    }

    internal Button AddAction(LocKey label, Action action)
    {
        var button = new Button { Content = label.Text() };
        button.SetResourceReference(StyleProperty, "DesignQuietButton");
        button.Click += (_, _) =>
        {
            try { action(); }
            catch (Exception ex) { UiUtils.ShowToast(ex.Message, true); }
        };
        Actions.Children.Add(button);
        return button;
    }

    internal void ShowResult(string details, bool? success, long elapsed = 0)
    {
        Badge.Visibility = Visibility.Visible;
        Badge.ToolTip = details;
        Dot.ToolTip = details;
        Latency.Text = success switch
        {
            true => $"{Math.Max(1, elapsed)} ms",
            false => LocKey.RouteFailed.Text(),
            _ => "…"
        };
        AutomationProperties.SetHelpText(Latency, details);
        var brush = (Brush)FindResource(success switch
        {
            true => "DesignSuccessBrush",
            false => "DesignErrorBrush",
            _ => "DesignMutedBrush"
        });
        Latency.Foreground = Dot.Fill = brush;
        Badge.Background = new SolidColorBrush(success switch
        {
            true => Color.FromRgb(236, 253, 245),
            false => Color.FromRgb(254, 242, 242),
            _ => Color.FromRgb(241, 245, 249)
        });
    }

    internal Func<Task> AddTest(Func<Task<(bool, string)>> probe)
    {
        var button = new Button { Content = LocKey.RouteProbe.Text() };
        button.SetResourceReference(StyleProperty, "DesignQuietButton");
        Actions.Children.Add(button);
        async Task Run()
        {
            if (!button.IsEnabled) return;
            button.IsEnabled = false;
            ShowResult(LocKey.Forward_Testing.Text(), null);
            var watch = Stopwatch.StartNew();
            try
            {
                var (ok, message) = await probe();
                ShowResult(message, ok, watch.ElapsedMilliseconds);
            }
            catch (Exception ex) { ShowResult(ex.Message, false); }
            finally { button.IsEnabled = true; }
        }
        button.Click += async (_, _) => await Run();
        return Run;
    }
}
