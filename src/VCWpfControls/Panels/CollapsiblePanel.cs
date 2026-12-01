using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using VCWpfControls.Grid;
using VCWpfControls.Grid.Columns;

namespace VCWpfControls.Panels;

/// <summary>
/// A bordered panel with an always-visible header and a collapse/expand chevron: the
/// content area folds away, the header stays (the dock-tool-window shape — unlike
/// <see cref="Expander"/>, which is an inline list section, this is a card with a frame).
/// Keyboard: focus the header and press Space/Enter; automation: ExpandCollapse.
/// </summary>
public class CollapsiblePanel : ContentControl
{
    /// <summary>Identifies the <see cref="Header"/> dependency property.</summary>
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header), typeof(object), typeof(CollapsiblePanel), new PropertyMetadata(null));

    /// <summary>Identifies the <see cref="IsCollapsed"/> dependency property.</summary>
    public static readonly DependencyProperty IsCollapsedProperty = DependencyProperty.Register(
        nameof(IsCollapsed), typeof(bool), typeof(CollapsiblePanel),
        new PropertyMetadata(false, OnIsCollapsedChanged));

    /// <summary>Occurs after the panel collapsed or expanded.</summary>
    public static readonly RoutedEvent CollapsedStateChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(CollapsedStateChanged), RoutingStrategy.Direct,
        typeof(EventHandler<RoutedEventArgs>), typeof(CollapsiblePanel));

    static CollapsiblePanel()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(CollapsiblePanel),
            new FrameworkPropertyMetadata(typeof(CollapsiblePanel)));
        FocusableProperty.OverrideMetadata(typeof(CollapsiblePanel), new FrameworkPropertyMetadata(true));
        KeyboardNavigation.IsTabStopProperty.OverrideMetadata(typeof(CollapsiblePanel), new FrameworkPropertyMetadata(true));
    }

    /// <summary>The always-visible header content (text or elements).</summary>
    public object? Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Whether the content area is folded away (the header always shows).</summary>
    public bool IsCollapsed
    {
        get => (bool)GetValue(IsCollapsedProperty);
        set => SetValue(IsCollapsedProperty, value);
    }

    /// <summary>Occurs after the panel collapsed or expanded.</summary>
    public event EventHandler<RoutedEventArgs> CollapsedStateChanged
    {
        add => AddHandler(CollapsedStateChangedEvent, value);
        remove => RemoveHandler(CollapsedStateChangedEvent, value);
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // NOTE: the header click needs NO wiring here — the template's PART_Header
        // toggle carries IsChecked={Binding IsCollapsed, TemplatedParent, TwoWay}. Wiring
        // a Click handler ON TOP toggles twice and the panel flickers back open (the
        // first user report of the control).
    }

    /// <inheritdoc />
    protected override System.Windows.Automation.Peers.AutomationPeer? OnCreateAutomationPeer()
        => new CollapsiblePanelAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key is Key.Space or Key.Enter)
        {
            Toggle();
            e.Handled = true;
        }
    }

    /// <summary>Flips <see cref="IsCollapsed"/> (the keyboard and the automation path; the header click flows through the template's two-way binding).</summary>
    public void Toggle() => SetCurrentValue(IsCollapsedProperty, !IsCollapsed);

    private static void OnIsCollapsedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var panel = (CollapsiblePanel)d;
        panel.RaiseEvent(new RoutedEventArgs(CollapsedStateChangedEvent, panel));
        if (System.Windows.Automation.Peers.UIElementAutomationPeer.FromElement(panel)
            is CollapsiblePanelAutomationPeer peer)
        {
            peer.NotifyStateChanged((bool)e.OldValue, (bool)e.NewValue);
        }
    }

    private sealed class CollapsiblePanelAutomationPeer : System.Windows.Automation.Peers.FrameworkElementAutomationPeer,
        System.Windows.Automation.Provider.IExpandCollapseProvider
    {
        private readonly CollapsiblePanel _owner;

        public CollapsiblePanelAutomationPeer(CollapsiblePanel owner)
            : base(owner)
        {
            _owner = owner;
        }

        protected override string GetClassNameCore() => "CollapsiblePanel";

        protected override string GetItemTypeCore() => "collapsible panel";

        /// <summary>The header text is the name — what a screen reader announces.</summary>
        protected override string GetNameCore()
        {
            var header = GridColumnBase.HeaderText(_owner.Header);
            return string.IsNullOrEmpty(header) ? base.GetNameCore() ?? string.Empty : header!;
        }

        public override object? GetPattern(System.Windows.Automation.Peers.PatternInterface patternInterface)
            => patternInterface == System.Windows.Automation.Peers.PatternInterface.ExpandCollapse ? this : base.GetPattern(patternInterface);

        public void Expand() => _owner.SetCurrentValue(IsCollapsedProperty, false);

        public void Collapse() => _owner.SetCurrentValue(IsCollapsedProperty, true);

        public System.Windows.Automation.ExpandCollapseState ExpandCollapseState
            => _owner.IsCollapsed
                ? System.Windows.Automation.ExpandCollapseState.Collapsed
                : System.Windows.Automation.ExpandCollapseState.Expanded;

        /// <summary>Announces the state flip to automation clients (pattern property change).</summary>
        public void NotifyStateChanged(bool oldCollapsed, bool newCollapsed)
            => RaisePropertyChangedEvent(
                System.Windows.Automation.ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty,
                oldCollapsed ? System.Windows.Automation.ExpandCollapseState.Collapsed : System.Windows.Automation.ExpandCollapseState.Expanded,
                newCollapsed ? System.Windows.Automation.ExpandCollapseState.Collapsed : System.Windows.Automation.ExpandCollapseState.Expanded);

        // --- trivial overrides required by the abstract AutomationPeer contract ---
        protected override string GetAcceleratorKeyCore() => string.Empty;
        protected override string GetAccessKeyCore() => string.Empty;
        protected override string GetHelpTextCore() => string.Empty;
        protected override string GetItemStatusCore() => string.Empty;
        protected override string GetAutomationIdCore()
            => System.Windows.Automation.AutomationProperties.GetAutomationId(_owner);
        protected override bool IsContentElementCore() => true;
        protected override bool IsControlElementCore() => true;
        protected override System.Windows.Automation.Peers.AutomationControlType GetAutomationControlTypeCore()
            => System.Windows.Automation.Peers.AutomationControlType.Group;
        protected override System.Windows.Automation.Peers.AutomationOrientation GetOrientationCore()
            => System.Windows.Automation.Peers.AutomationOrientation.None;
        protected override bool HasKeyboardFocusCore() => _owner.IsKeyboardFocused;
        protected override bool IsKeyboardFocusableCore() => true;
        protected override System.Windows.Automation.Peers.AutomationPeer? GetLabeledByCore() => null;
        protected override bool IsOffscreenCore() => false;
        protected override bool IsPasswordCore() => false;
        protected override bool IsRequiredForFormCore() => false;
        protected override System.Windows.Rect GetBoundingRectangleCore()
        {
            try
            {
                return new System.Windows.Rect(
                    _owner.PointToScreen(new System.Windows.Point()),
                    _owner.RenderSize);
            }
            catch
            {
                return default; // not yet rendered/loaded
            }
        }

        protected override System.Windows.Point GetClickablePointCore()
        {
            var rect = GetBoundingRectangleCore();
            return rect.IsEmpty ? default : new System.Windows.Point(
                rect.X + rect.Width / 2,
                rect.Y + Math.Min(rect.Height / 2, 20)); // the always-visible header band
        }
        protected override List<System.Windows.Automation.Peers.AutomationPeer>? GetChildrenCore()
            => _owner.IsCollapsed
                ? new List<System.Windows.Automation.Peers.AutomationPeer>()
                : base.GetChildrenCore();
    }
}
