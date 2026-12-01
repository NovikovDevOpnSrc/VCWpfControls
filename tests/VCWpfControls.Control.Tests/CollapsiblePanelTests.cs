using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using VCWpfControls.Control.Tests.Infrastructure;
using VCWpfControls.Grid;
using VCWpfControls.Panels;
using Xunit;

namespace VCWpfControls.Control.Tests;

/// <summary>
/// The CollapsiblePanel contract: the header is always visible, the content folds on
/// <see cref="CollapsiblePanel.IsCollapsed"/>, Space/Enter toggle from the keyboard, and
/// the automation peer carries the ExpandCollapse pattern (the screen-reader surface).
/// </summary>
public sealed class CollapsiblePanelTests
{
    private static CollapsiblePanel MakePanel(out ContentPresenter expandSite)
    {
        var panel = new CollapsiblePanel
        {
            Width = 400,
            Height = 300,
            Header = "Employees",
            Content = new TextBlock { Text = "payload" },
        };
        var window = TestWindowHost.Show(panel);
        TestWindowHost.Pump();
        expandSite = null!;
        var count = VisualTreeHelper.GetChildrenCount(panel);
        for (var i = 0; i < count; i++)
        {
            if (VisualTreeHelper.GetChild(panel, i) is DependencyObject d && FindByName(d, "ExpandSite") is { } site)
            {
                expandSite = site;
                break;
            }
        }

        return panel;
    }

    [StaFact]
    public void HeaderClick_CollapsesInOneStep()
    {
        var panel = MakePanel(out _);
        try
        {
            // The user path: clicking the header flips the header toggle — the collapse
            // must land EXACTLY once (the first shipped version wired a Click handler on
            // top of the two-way IsChecked binding: the click toggled twice and the
            // panel flickered back open).
            var header = Assert.IsType<System.Windows.Controls.Primitives.ToggleButton>(FindHeader(panel));
            Assert.False(header.IsChecked);

            // A REAL click = OnToggle (IsChecked flips; the binding pushes IsCollapsed)
            // + the Click event. The UIA Toggle pattern flips WITHOUT Click and a bare
            // RaiseEvent clicks WITHOUT the flip — only the PAIR reproduces the shipped
            // double-toggle (click handler + two-way binding).
            ClickLikeUser(header);
            TestWindowHost.Pump();

            Assert.True(header.IsChecked);
            Assert.True(panel.IsCollapsed); // ONE step, not back to expanded

            ClickLikeUser(header);
            TestWindowHost.Pump();
            Assert.False(panel.IsCollapsed);
        }
        finally
        {
            ((Window)panel.Parent!).Close();
        }
    }

    [StaFact]
    public void ConstrainedCard_NeverPaintsBeyondItsFrame()
    {
        // The first report of the control: a top-aligned panel in a tight cell drew its
        // grid BELOW the card border — the template root must clip (the card is the
        // frame; nothing escapes it), and the control itself must honor the constraint.
        var content = new System.Windows.Controls.StackPanel();
        for (var i = 0; i < 30; i++)
        {
            content.Children.Add(new System.Windows.Controls.TextBlock { Text = "row " + i });
        }

        var panel = new CollapsiblePanel
        {
            Header = "Tight",
            Content = content,
            Width = 300,
            Height = 120, // far below the content's desired size
            VerticalAlignment = VerticalAlignment.Top,
        };
        var window = TestWindowHost.Show(panel);
        TestWindowHost.Pump();
        try
        {
            Assert.Equal(120, panel.ActualHeight); // the constraint is honored

            var root = System.Windows.Media.VisualTreeHelper.GetChild(panel, 0);
            var border = Assert.IsType<System.Windows.Controls.Border>(root);
            Assert.True(border.ClipToBounds, "the card frame must clip — content never paints beyond the border");
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Peer_ReportsRealBoundsAndClickablePoint()
    {
        var panel = MakePanel(out _);
        try
        {
            var peer = System.Windows.Automation.Peers.UIElementAutomationPeer.CreatePeerForElement(panel)!;
            var rect = peer.GetBoundingRectangle();
            Assert.True(rect.Width > 50 && rect.Height > 30,
                $"the panel peer must report real screen bounds, got {rect} (a default rect hides the panel from UIA clients)");

            var clickable = peer.GetClickablePoint();
            Assert.True(rect.Contains(clickable), "a clickable point inside the panel (the always-visible header band)");
        }
        finally
        {
            ((Window)panel.Parent!).Close();
        }
    }

    private static void ClickLikeUser(System.Windows.Controls.Primitives.ToggleButton header)
    {
        header.IsChecked = !(header.IsChecked ?? false); // the toggle half (OnToggle)
        header.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent, header)); // the event half
    }

    private static FrameworkElement? FindHeader(DependencyObject root)
    {
        if (root is FrameworkElement fe && fe.Name == "PART_Header")
        {
            return fe;
        }

        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var i = 0; i < count; i++)
        {
            var found = FindHeader(VisualTreeHelper.GetChild(root, i));
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }

    private static ContentPresenter? FindByName(DependencyObject root, string name)
    {
        if (root is FrameworkElement fe && fe.Name == name)
        {
            return fe as ContentPresenter;
        }

        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var i = 0; i < count; i++)
        {
            var found = FindByName(VisualTreeHelper.GetChild(root, i), name);
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }

    [StaFact]
    public void IsCollapsed_FoldsTheContent_HeaderStays()
    {
        var panel = MakePanel(out var expandSite);
        var window = (Window)panel.Parent!;
        try
        {
            Assert.False(panel.IsCollapsed);
            Assert.Equal(Visibility.Visible, expandSite.Visibility);

            panel.IsCollapsed = true;
            TestWindowHost.Pump();
            Assert.Equal(Visibility.Collapsed, expandSite.Visibility); // content folded

            // The header toggle is still there (the always-visible band).
            Assert.NotNull(FindHeader(panel));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void SpaceAndEnter_ToggleFromKeyboard()
    {
        var panel = MakePanel(out _);
        try
        {
            panel.Focus();
            Assert.True(panel.IsKeyboardFocused);

            panel.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(panel)!, 0, Key.Space)
            {
                RoutedEvent = UIElement.KeyDownEvent,
            });
            Assert.True(panel.IsCollapsed);

            panel.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(panel)!, 0, Key.Enter)
            {
                RoutedEvent = UIElement.KeyDownEvent,
            });
            Assert.False(panel.IsCollapsed);
        }
        finally
        {
            ((Window)panel.Parent!).Close();
        }
    }

    [StaFact]
    public void Peer_ExpandCollapsePattern_DrivesAndNames()
    {
        var panel = MakePanel(out _);
        try
        {
            var peer = System.Windows.Automation.Peers.UIElementAutomationPeer.CreatePeerForElement(panel)!;
            Assert.Equal("Employees", peer.GetName()); // the header is the announced name

            var provider = Assert.IsAssignableFrom<System.Windows.Automation.Provider.IExpandCollapseProvider>(peer);
            Assert.Equal(System.Windows.Automation.ExpandCollapseState.Expanded, provider.ExpandCollapseState);

            provider.Collapse();
            TestWindowHost.Pump();
            Assert.True(panel.IsCollapsed);
            Assert.Equal(System.Windows.Automation.ExpandCollapseState.Collapsed, provider.ExpandCollapseState);

            provider.Expand();
            TestWindowHost.Pump();
            Assert.False(panel.IsCollapsed);
        }
        finally
        {
            ((Window)panel.Parent!).Close();
        }
    }
}
