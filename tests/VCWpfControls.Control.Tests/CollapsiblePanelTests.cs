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
