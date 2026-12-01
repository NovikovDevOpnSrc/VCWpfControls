# Panels: CollapsiblePanel & splitters

## CollapsiblePanel

A card with an always-visible header and a chevron: the content folds away, the header
stays — the dock-tool-window shape (unlike `Expander`, the inline list section).

```xml
<panels:CollapsiblePanel xmlns:panels="clr-namespace:VCWpfControls.Panels;assembly=VCWpfControls"
                         Header="Employee list">
    <grid:GridControl ItemsSource="{Binding Employees}" AutoGenerateColumns="True" />
</panels:CollapsiblePanel>
```

- `Header` — the always-visible band (text or elements; it is also the automation name);
- `IsCollapsed` — two-way: bind it to persist the state; `CollapsedStateChanged` fires
  after every flip;
- keyboard: focus the header, `Space`/`Enter` toggles;
- accessibility: the ExpandCollapse pattern (screen readers and FlaUI can
  `Collapse()`/`Expand()`), the header text is the announced name, the automation id of
  the control is honored.

## Themed GridSplitter

The stock `GridSplitter` gets an implicit themed style in every palette: a 6px
transparent track with a three-dot grip; the grip lights up with the accent color on
hover and keyboard focus. Works in both orientations; `ShowsPreview` is on by default.

```xml
<Grid>
    <Grid.ColumnDefinitions>
        <ColumnDefinition Width="1.6*" MinWidth="280" />
        <ColumnDefinition Width="Auto" />
        <ColumnDefinition Width="*" MinWidth="240" />
    </Grid.ColumnDefinitions>

    <panels:CollapsiblePanel Grid.Column="0" Header="Employee list">…</panels:CollapsiblePanel>
    <GridSplitter Grid.Column="1" Width="6" AutomationProperties.Name="Resize employee list" />
    <!-- right pane -->
</Grid>
```

Give every splitter an `AutomationProperties.Name` (it is a button-sized target for
keyboard users); see the demo's "Split & collapse" page for the full layout.

### Collapsing must reflow the neighbors

The card's desired size IS header-only when collapsed — but the HOST layout decides
whether anyone asks. In a star (`*`) row/column the Grid stretches the card and the
neighbors never move; place the panel in an `Auto` row (with a `*` filler row below) and
collapsing slides everything under it up:

```xml
<Grid.RowDefinitions>
    <RowDefinition Height="Auto" MinHeight="40" /> <!-- the panel: header-only when collapsed -->
    <RowDefinition Height="Auto" />                 <!-- the splitter -->
    <RowDefinition Height="Auto" />                 <!-- the neighbor below -->
    <RowDefinition Height="*" />                    <!-- the filler that absorbs the freed space -->
</Grid.RowDefinitions>
```

For a side panel next to a splitter, `VerticalAlignment="Top"` on the panel makes the
collapsed card visibly shrink to the header band instead of an empty stretched frame.

### Splitters and collapsible panels

Never put a `GridSplitter` between two `Auto` rows that host collapsible panels:
dragging converts the Auto rows to FIXED pixel heights, and from that moment the
collapse stops reflowing — the card stretches to the frozen row and a huge empty frame
remains. Splitters resize CONTENT areas; collapsible panels reflow through Auto sizing —
combine them orthogonally (a splitter between columns works fine with panels that
collapse vertically), not in the same axis.
