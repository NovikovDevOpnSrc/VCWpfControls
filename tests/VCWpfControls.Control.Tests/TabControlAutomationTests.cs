using System.Windows;
using System.Windows.Controls;
using VCWpfControls.Grid;
using VCWpfControls.Control.Tests.Infrastructure;
using Xunit;

namespace VCWpfControls.Control.Tests;

/// <summary>
/// Issue #18 (0.5.9 regression, pilot consumer): with the themed TabControl the tab
/// CONTENT vanished from the UIA tree — every automation client and screen reader lost
/// the active tab's subtree. Root cause: <c>TabControlAutomationPeer</c> collects the
/// content children THROUGH the template part named <c>PART_SelectedContentHost</c>; the
/// themed template's ContentPresenter was nameless, so the peer walk ended at the
/// TabControl. These tests pin the automation tree through the themed template.
/// </summary>
public sealed class TabControlAutomationTests
{
    private static ResourceDictionary LoadTheme(string name)
    {
        _ = new GridControl(); // pack:// registration
        return new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/VCWpfControls;component/Themes/{name}.xaml"),
        };
    }

    [StaFact]
    public void ThemedTabControl_ContentIsReachableThroughAutomation()
    {
        var host = new StackPanel();
        host.Resources.MergedDictionaries.Add(LoadTheme("Light"));

        var button = new Button { Content = "Do work" };
        System.Windows.Automation.AutomationProperties.SetAutomationId(button, "TabContentButton");
        var tab = new TabControl
        {
            Width = 400,
            Height = 200,
            Items = { new TabItem { Header = "First", Content = button } },
        };
        host.Children.Add(tab);

        var window = TestWindowHost.Show(host);
        TestWindowHost.Pump();
        try
        {
            var windowPeer = System.Windows.Automation.Peers.UIElementAutomationPeer.CreatePeerForElement(window)!;
            var found = FindByAutomationId(windowPeer, "TabContentButton");
            Assert.True(found is not null,
                "the selected tab's content must be reachable through the automation tree (issue #18: the nameless ContentPresenter cut the whole subtree off)");
        }
        finally
        {
            window.Close();
        }
    }

    private static System.Windows.Automation.Peers.AutomationPeer? FindByAutomationId(
        System.Windows.Automation.Peers.AutomationPeer peer, string automationId, int depth = 0)
    {
        if (depth > 12)
        {
            return null;
        }

        string? id = null;
        try
        {
            id = peer.GetAutomationId();
        }
        catch
        {
            // Some template peers throw on property queries; they are not our target.
        }

        if (id == automationId)
        {
            return peer;
        }

        List<System.Windows.Automation.Peers.AutomationPeer>? children = null;
        try
        {
            children = peer.GetChildren();
        }
        catch
        {
            return null;
        }

        if (children is not null)
        {
            foreach (var child in children)
            {
                var found = FindByAutomationId(child, automationId, depth + 1);
                if (found is not null)
                {
                    return found;
                }
            }
        }

        return null;
    }

}
