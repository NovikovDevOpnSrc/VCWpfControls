using System.IO;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.UIA3;
using Xunit;

namespace VCWpfControls.UiTests;

/// <summary>
/// The Split &amp; collapse page end-to-end: the CollapsiblePanel exposes the ExpandCollapse
/// pattern through the real UIA channel — collapsing the panel must remove its grid from
/// the tree, expanding must bring it back (the screen-reader contract, live).
/// </summary>
public sealed class SplitCollapsePageTests : IDisposable
{
    private readonly FlaUI.Core.Application _app;
    private readonly FlaUI.Core.AutomationElements.Window _window;
    private readonly UIA3Automation _automation = new();

    public SplitCollapsePageTests()
    {
        var exe = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "src", "VCWpfControls.Demo", "bin", "Release", "net8.0-windows", "VCWpfControls.Demo.exe");
        _app = FlaUI.Core.Application.Launch(exe);
        _window = _app.GetMainWindow(_automation, TimeSpan.FromSeconds(30));
        _app.WaitWhileBusy(TimeSpan.FromSeconds(10));
    }

    [Fact]
    public void CollapseThroughAutomation_RemovesTheGrid_ExpandRestoresIt()
    {
        var navList = _window.FindFirstDescendant(cf => cf.ByAutomationId("NavList"))!.AsListBox();
        navList.Items.First(i => i.FindFirstDescendant(cf => cf.ByText("Split & collapse")) is not null).Select();
        _app.WaitWhileBusy(TimeSpan.FromSeconds(10));
        System.Threading.Thread.Sleep(400);

        // The panel carries the ExpandCollapse pattern and the header is its name.
        var panel = FlaUI.Core.Tools.Retry.WhileNull(
            () => _window.FindFirstDescendant(cf => cf.ByAutomationId("SplitCollapsePanel")),
            TimeSpan.FromSeconds(8)).Result;
        Assert.NotNull(panel);
        var expandCollapse = panel.Patterns.ExpandCollapse;
        Assert.True(expandCollapse.IsSupported, "CollapsiblePanel must expose ExpandCollapsePattern");
        Assert.Equal(ExpandCollapseState.Expanded, expandCollapse.Pattern.ExpandCollapseState);

        // The panel's grid headers are in the tree while expanded.
        Assert.NotEmpty(_window.FindAllDescendants(cf => cf.ByControlType(ControlType.HeaderItem)));

        expandCollapse.Pattern.Collapse();
        _app.WaitWhileBusy(TimeSpan.FromSeconds(5));
        System.Threading.Thread.Sleep(300);
        Assert.Equal(ExpandCollapseState.Collapsed, expandCollapse.Pattern.ExpandCollapseState);
        Assert.Empty(_window.FindAllDescendants(cf => cf.ByControlType(ControlType.HeaderItem))); // folded away

        expandCollapse.Pattern.Expand();
        _app.WaitWhileBusy(TimeSpan.FromSeconds(5));
        System.Threading.Thread.Sleep(300);
        Assert.NotEmpty(_window.FindAllDescendants(cf => cf.ByControlType(ControlType.HeaderItem)));
    }

    public void Dispose()
    {
        try
        {
            if (!_app.HasExited)
            {
                _app.Close();
                _app.Dispose();
            }
        }
        catch
        {
            // teardown best effort
        }

        _automation.Dispose();
    }
}
