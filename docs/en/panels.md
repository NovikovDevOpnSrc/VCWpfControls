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
