# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.8.0] — 2026-12-02

The panels minor: the new `CollapsiblePanel` control and the themed `GridSplitter`, plus
a hardening sweep from the first users of the panel — the header click double-toggle,
the collapse-reflow layout patterns (Auto cells, no splitters between collapsibles), the
card-frame clip, the column-header leak past the viewport, and the automation-peer
bounds.

### Added
- **Panels: `CollapsiblePanel` + themed `GridSplitter`.** A card panel with an
  always-visible header and a chevron — the content folds away while the header stays
  (the dock-tool-window shape, unlike the inline `Expander`): `Header`, two-way
  `IsCollapsed`, `CollapsedStateChanged`, Space/Enter keyboard toggling, and a full
  automation surface (ExpandCollapse pattern, the header text as the announced name, the
  control's automation id honored). The stock `GridSplitter` gets an implicit themed
  style in every palette: a 6px transparent track with a three-dot grip that lights up
  with the accent on hover/keyboard focus; both orientations, `ShowsPreview` on.
  Demo page "Split & collapse" (panel + vertical and horizontal splitters); guards:
  `CollapsiblePanelTests` (fold/keyboard/peer, injection-validated), the implicit-style
  parity guard picks up the splitter, `SplitCollapsePageTests` e2e (collapse through the
  real UIA channel removes the grid from the tree, expand restores it). Docs:
  panels.md (en/ru/zh).
- **Panels: the header click did not collapse the panel (first report of the control).**
  The template's two-way `IsChecked ↔ IsCollapsed` binding was paired with a `Click`
  handler that toggled AGAIN — the click netted to zero and the panel flickered back
  open. The handler is gone (the binding carries the click; Space/Enter and the
  automation pattern keep their own path). Regression: `HeaderClick_CollapsesInOneStep`
  — a faithful click is the PAIR "IsChecked flip + Click event" (the UIA Toggle pattern
  flips without Click and a bare `RaiseEvent(Click)` clicks without the flip — neither
  alone reproduces the class); injection-validated: re-adding the click handler turns it
  red.
- **Panels demo/docs: collapsing must REFLOW the neighbors.** In a star (`*`) row the
  Grid stretches the card and nothing moves when it folds — the demo now places the
  right-column panels in `Auto` rows (with a `*` filler) so collapsing slides the
  splitter and the panels below up, and the side panel is top-aligned so the collapsed
  card shrinks to the header band. The reflow pattern is documented in panels.md
  (en/ru/zh).
- **Panels: the grid escaped the collapsed card's frame.** A top-aligned panel whose
  content desired more height than the cell rendered at the constrained size, but the
  template's StackPanel arranged the content at its desired height and the card Border
  did not clip — grid rows painted BELOW the border. The template's root Border now
  carries `ClipToBounds` (a card is the frame: nothing escapes it), and the demo panel
  caps with `MaxHeight` so in a tight window the grid scrolls INSIDE the card instead
  of being cut. Regression: `ConstrainedCard_NeverPaintsBeyondItsFrame` (the constraint
  is honored + the frame clips) — injection-validated: removing the clip turns it red.
- **Panels demo/docs: never put a splitter between collapsible panels.** Dragging a
  `GridSplitter` converts the `Auto` rows to fixed pixel heights — the collapse stops
  reflowing and a huge empty card remains (user report after dragging the horizontal
  splitter). The demo's horizontal splitter is gone (the vertical one stays — orthogonal
  to the vertical collapse, no conflict); the rule is documented in panels.md
  (en/ru/zh).
- **Panels: the automation peer reported a zero bounding rectangle.** The
  CollapsiblePanel peer returned `default` from `GetBoundingRectangleCore` — UIA clients
  saw the panel at (0,0) with no size (found while pixel-verifying the header-overflow
  report on a live instance). The peer now reports the real screen bounds and a
  clickable point on the always-visible header band; `Peer_ReportsRealBoundsAndClickablePoint`
  guards it. The reported header escape itself did NOT reproduce on the current build:
  pixel probes on a live instance and a narrow-window stress instance (940px, headers
  laid out ~400px past the viewport) show zero painted pixels beyond the card — the
  earlier screenshot was from a pre-clip instance.
- **Grid: column headers painted past the viewport when the columns did not fit.** The
  headers presenter is a SIBLING of the scroll host — nothing clipped it, so caption
  fragments leaked beyond the grid edge whenever the total column width exceeded the
  viewport (visible when the grid was embedded in a collapsible panel; the user's crop
  showed exactly such a fragment). The presenter now carries `ClipToBounds`.
  Additionally the grid's `MeasureOverride` clamps its desired width to the constraint —
  a host that arranges children at their desired size (StackPanels, ContentPresenters)
  used to get the overflowing width, and the horizontal scrollbar never appeared because
  the viewport equaled the extent; with the clamp the grid fits the card and its own
  scrollbar takes over. Regression: `HeaderBandClipTests` — overflowing columns, and the
  rightmost 6px of the header band stay unpainted (injection-validated: the unclipped
  presenter turns it red).

## [0.7.1] — 2026-11-30

The issue-#18 hotfix: the themed TabControl's nameless ContentPresenter cut the tab
content out of the UIA tree (screen readers and UIA clients saw an empty control since
0.5.9) — the presenter is now the named `PART_SelectedContentHost` part that
`TabControlAutomationPeer` looks up. Guarded by `TabControlAutomationTests`.

### Fixed
- **Regression (0.5.9, issue #18): the themed TabControl cut the tab content out of the
  UIA tree.** `TabControlAutomationPeer` collects the selected tab's automation children
  THROUGH the template part named `PART_SelectedContentHost`; the chrome-II template's
  ContentPresenter was nameless — the content RENDERED fine but screen readers and every
  UIA client (the pilot consumer's whole FlaUI suite) saw an empty TabControl. The part
  is now named in Light/Dark/HighContrast (the chained palettes inherit it). Guard:
  `TabControlAutomationTests` — a themed TabControl's content button must be reachable
  through the automation peer tree (injection-validated: the nameless presenter turns it
  red). Also: PasteTests' clipboard retry window 3s -> 10s (the local-contention flake).

## [0.7.0] — 2026-11-29

The Monokai minor: `GridTheme.Monokai` — the second chained palette (classic
#272822/#F8F8F2 surfaces, #49483E selection, cyan accent, orange current cell, pink
now-line; the comment gray brightened to pass the WCAG gate), selectable in the demo
settings and guarded by token/parity/WCAG tests.

### Added
- **Themes: Monokai (`GridTheme.Monokai`).** The second chained palette — Dark.xaml
  merged for every template and implicit style, only the 22 brush tokens overridden:
  classic `#272822`/`#F8F8F2` surfaces and text, `#49483E` selection, cyan `#66D9EF`
  accent/links, orange `#FD971F` current-cell border, pink `#F92672` now-line; the
  comment gray brightened to `#A1A08D` to pass the WCAG gate. Selectable in the demo
  settings, dark accent variants follow it. Guards: token completeness + parity
  (merged-dictionary resolution) pick it up automatically; new `MonokaiThemeTests`
  (WCAG pairs from realized brushes, chain liveness, Hyperlink accent) —
  injection-validated.

## [0.6.0] — 2026-11-28

The theming-and-hardening minor: the Dark Blue palette (the chained-dictionary
customization showcase, `GridTheme.DarkBlue`), `PropertyGrid.ShowDeclaredPropertiesOnly`
(edit live control instances DevExpress-style), and a hardening sweep — the scroll
auto-width bleed, stale zebra rows on theme switches, a latent cross-thread
`DependencyPropertyDescriptor` crash, plus executable architecture rules and a
silent-binding-failure detector in the test infrastructure.

### Added
- **Test infrastructure: silent-binding-failure detector (the browser-verification idea,
  WPF edition).** `BindingErrorScanner` walks a realized visual tree and reports every
  local binding whose `BindingExpression.Status` is a hard failure (path/update-source) —
  the bug class where the Department editor once rendered empty because a path missed the
  `Data.` prefix: nothing crashed, nothing was logged. Guard tests: a deliberately broken
  binding IS detected (with a working-binding control proving evaluation ran) and a
  realistic themed grid produces zero failures — injection-validated (a broken cell
  binding in GridTextColumn turns the health test red). Finding recorded in the scanner:
  the classic global channel (`PresentationTraceSources.DataBindingSource`) is dead on
  .NET Core WPF — verified empirically with the canonical listener/Refresh/level order,
  per-binding `TraceLevel=High`, and a working-binding control; zero events. The
  per-expression status API is the only reliable instrument.

### Fixed
- **Library: removed every `DependencyPropertyDescriptor` — a latent cross-thread crash.**
  The WPF descriptor mutates a PROCESS-STATIC table that is not thread-safe; the parallel
  STA test collections corrupted it on CI ("a concurrent update was performed on this
  collection") and every later test cascaded. Runtime-rename tracking is now plain
  instance events: `GridColumnBase.HeaderChanged` (the header caption follows column
  renames) and `WizardPage.CanLeaveChanged` (the wizard's button states) — zero statics,
  same behavior (the rename regression tests stay green). Also: PasteTests' clipboard
  retry window extended (the local flake was plain clipboard contention).

### Added
- **Architecture tests (the deslop-please idea, C# edition).** The layering that AGENTS.md
  states in prose is now executable: `ArchitectureTests` (Core.Tests, reflection over the
  library) enforces that the data engine (`Grid/Data/`) references NO System.Windows type
  anywhere in its shape (bases, interfaces, members, parameters, attributes — generics and
  arrays unwrapped), that it uses nothing else from the library besides itself and the
  `Localization` strings, and that `Localization` stays pure resx. Injection-validated: a
  WPF field planted in a GridDataManager struct turns the guard red. Documented (not yet
  enforced) edges: GridCellsPanel's `TreeList.TreeListView` type check and the
  Grid ↔ Conditions namespace cycle via the filter dialog.

### Fixed
- **Grid: zebra rows kept the previous palette after a theme switch.**
  `PrepareContainerForItemOverride` COPIED the resolved brush values into
  `row.Background` — when the palette dictionary swapped (e.g. DarkBlue -> Light), the
  grid's `DynamicResource` re-resolved, but nothing re-propagated to already-realized
  rows: the odd rows visibly kept the old theme's stripes. Rows now BIND to the grid's
  `RowBackground` / `AlternatingRowBackground` (a PriorityBinding preserves the
  odd-row `AlternatingRowBackground ?? RowBackground` fallback), so every re-resolve —
  theme swap or a runtime brush change — reaches every realized row. Regression:
  `RowBackgroundThemeSwapTests` (brush swap propagation + a real dictionary swap with
  no stale stripes + the null fallback). Injection-validated: reverting to the value
  copy turns both swap tests red.

### Fixed
- **Grid: cell content slid into neighboring columns while scrolling (the 100k page).**
  When a recycled row revealed wider content, the auto column grew — but the
  already-visible rows were never re-arranged (their RenderSize did not change, so
  nothing invalidated them), while recycled rows arranged at the new slots: rows visibly
  disagreed on column positions and text crawled under the wrong headers. The
  auto-width notification channel existed (`GridControl.NotifyAutoWidthsChanged`) but had
  NO callers — dead code. Now `GridLayoutController.ReportAutoWidth` reports growth, and
  the cells/headers panels raise the notification, which re-measures every realized row
  (measure, not just arrange — cell text keeps the old trimming otherwise) and the header
  band. Regression: `AutoWidthScrollAlignmentTests` (scroll into wider rows — every
  realized row's cell inside the CURRENT slot + all rows agree on the position; the
  header follows the grown slot). Injection-validated: disabling the notify makes the
  alignment test red.

### Added
- **Themes: Dark Blue (`GridTheme.DarkBlue`) — the customization showcase.** A complete
  palette that chains `Dark.xaml` through `MergedDictionaries` and overrides ONLY the 22
  brush tokens (navy surfaces `#1B2A41`/`#152238`, `#27548C` selection, `#4D9FFF` accent)
  — no ControlTemplate copied anywhere, proving the token→template decoupling: consumers
  brand the whole control set with one small dictionary. Wired into `ThemeManager` and
  per-grid `GridThemeManager` (dark accent variants follow it), selectable in the demo
  settings and persisted. Guards: `EveryTheme_DefinesEveryToken` and the issue-#17 parity
  guard now resolve keys THROUGH merged dictionaries (a chained palette's implicit chrome
  arrives via the merge); new `DarkBlueThemeTests` assert the key WCAG pairs from the
  realized brushes and that the chain is live (values differ from Dark, implicit styles
  reachable). Docs: the custom-palette pattern section in theming.md (en/ru/zh).
- **PropertyGrid: `ShowDeclaredPropertiesOnly` — edit live control instances.** Point the
  grid at a LIBRARY CONTROL INSTANCE and edit it: every edit (checkbox, enum, numeric)
  lands on the instance immediately (`CommitMode="Immediate"`). A DevExpress-style
  "Property explorer" demo page was built for this (GridControl / TreeListView /
  SchedulerView targets) and is currently HIDDEN from the navigation at the author's
  request. The new filter lists the properties
  declared in the object's own assembly hierarchy — the control's full API (a
  TreeListView carries GridControl's properties) without the inherited
  ItemsControl/Control noise. Guards: `LivePropertyExplorerTests` (filter contents +
  same-assembly hierarchy + edits land on the live instance; injection-validated —
  collapsing the walk to a single type goes red) and `PropertyExplorerPageTests`
  (end-to-end: toggling ShowColumnHeaders through the real UI removes the header band).
  Docs: the live-editing pattern section in property-grid.md (en/ru/zh).

## [0.5.10] — 2026-11-25

The blank-headers-at-launch fix release: grid header captions that sometimes rendered blank over RDP (corrupt retained glyph render data — healed automatically by re-parenting the band after the first frame), binding-free caption delivery, and demo-side diagnostics (build stamp + live header status) with an all-pages UIA guard.

### Fixed
- **Grid: blank column headers after launch (the RDP glyph-state bug, root-caused live).**
  Reported on two demo pages: header captions sometimes blank right after start, hovering
  did not heal, clicking a header did. A live instrumentation chain (status-bar probes
  sampling the running app every second) proved that during the blank state the captions
  were fully correct in the visual tree — content, 13px layout, on-screen position, clip,
  realized brush (`#424242`), font family — while a fresh OFFSCREEN VisualBrush render
  ALSO dropped them: the caption TextBlocks' retained render data was corrupt (a WPF
  glyph-pipeline state class triggered at fractional DPI over RDP). The only operation
  that resets it is re-parenting the band (detach + re-attach) — exactly what a header
  click does through the sort pipeline's `EnsureHeaders`. The grid now performs that
  re-parent automatically right after the first Render pass (`Loaded` fires below Render
  priority) and again on `HwndSource.DpiChanged`; `RefreshHeaderRender` additionally
  invalidates the whole band subtree. Verified live on the reproducing machine: all grid
  pages render captions after the fix. Regression: `HeaderRenderRefreshTests` ×4
  (injection-validated — including that the refresh goes through `EnsureHeaders`, not
  just visual invalidation, which provably does not heal this state); demo guard
  `GridHeadersAcrossPagesTests` walks every page with a grid.
- **Demo: build stamp + header diagnostics in the shell.** The window title carries the
  exe build time (`built MMdd-HHmmUTC`) and the status bar shows the page grid's live
  header state (`grid: N cols, captions Xpx`) — the instrumentation that closed this bug
  stays available for the next mystery.

## [0.5.9] — 2026-11-19

The stock-chrome completion release: every remaining common WPF surface now themes
(TabControl/TabItem, Expander, GroupBox, Slider, ProgressBar, ListBox/TreeView with
items, ToolTip — 22 implicit themed types across Light/Dark/HighContrast, guarded by
the palette-parity test), the Gantt gains keyboard/a11y parity (`SelectedTask`, task
automation peers, arrows/Enter/Delete/date-shift keys — plain arrows never reschedule),
and the menus gained live UIA e2e coverage (expand/invoke/toggle; the stock Toggle
pattern flips `IsChecked` without raising Click — wire Checked/Unchecked to react).

### Added — menus e2e coverage (the live UIA channel)

The Menus page had zero FlaUI coverage of the bar itself (navigation smoke only) — the
live automation path (what screen readers and consumer test suites drive) had never run.
New e2e tests: expand a top-level header through ExpandCollapsePattern, invoke a leaf
item (InvokePattern) verifying the status line reacts, toggle a checkable item
(TogglePattern) verified through the demo's new Checked/Unchecked reporting (the stock
Toggle pattern flips `IsChecked` WITHOUT raising Click — apps that need to react to
automation toggles must wire the Checked/Unchecked events, as the demo now shows), and
the disabled item stays non-enabled. FlaUI facts encoded along the way: the page's WPF
Menu maps to `ControlType.Menu` (the window-level MenuBar is the SYSTEM menu — scope
searches to the page element), menu popups are separate HWNDs found by descendant
MenuItems with the main window skipped, and item lookups must be MenuItem-typed (a
ByName search also hits the template's TextBlocks, which carry no patterns).

### Added — Gantt keyboard/a11y parity (SelectedTask, task automation surface)

The timeline was mouse-only. `GanttView.SelectedTask` (two-way) drives a dashed accent
outline on the bar (milestones and summary bands included), a tree-row highlight and a
bring-into-view on BOTH halves. Keyboard: Up/Down walk the tasks, Enter activates
(`TaskActivated`), Delete removes from `Tasks` (`TaskRemoved` + an explicit rebuild —
the collection mutation alone left a ghost row), Shift+arrows move a task by a day,
Ctrl+arrows change the duration (plain arrows NEVER reschedule — looking around must
not mutate the plan), T scrolls to today. Clicking a bar focuses the chart and selects
the task (the panel itself is not focusable — the owner gets the focus).
`GanttViewAutomationPeer` exposes the tasks as DataItems ("Name, start – finish",
completion in the status) with SelectionItem/Invoke, selection events raised on the
task peer (a Pane-level event is ignored by UIA clients), and the tree grid stays
reachable alongside them (base children kept — returning only task peers hid the
editing surface). Acceptance critique drove the rework: ghost rows, off-screen walks,
hidden tree, dead click-focus, ungated rescheduling and milestone-invisible outlines
were all found and fixed with injection-validated guards. Demo hint + docs ×3.

### Added — chrome completion II: tabs, expander, groupbox, slider, progress, lists, trees, tooltips

The remaining stock WPF surfaces followed the light system chrome in themed apps — now
implicit themed styles in every palette (the parity guard auto-extended to the 11 new
types): **TabControl/TabItem** (a 1px strip; the selected tab carries the accent
underline, painted over the strip), **Expander** (a transparent inline header toggle —
critique-caught: the implicit ToggleButton chrome boxed it and painted a permanent
selection while expanded), **GroupBox** (the header knockout binds the templated
background — a surface-fixed knockout left white patches on any non-surface host),
**Slider** (BarFill track + accent thumb, `PART_Track` keeps native arrows; the
transparent RepeatButtons carry localized a11y names — the all-buttons-named FlaUI gate
caught them), **ProgressBar** (BarFill track + accent `PART_Indicator`), **ListBox** and
**TreeView** with 32px items and the grid's selection pairing, **ToolTip** (a surface
card). Guards tightened per the critique: the Slider thumb and ProgressBar indicator
assert the actual ACCENT brush (a parts-only check passes hardcoded colors), and the
tab underline asserts flush geometry + the realized accent fill. Demo **Chrome** page;
docs themed-chrome.md ×3.

## [0.5.8] — 2026-11-18

The chrome-completion release: every remaining stock WPF surface now follows the theme —
Hyperlink and ToggleButton (issue #17, with a palette-parity guard), full themed menus
(Menu/MenuItem/ContextMenu — one template for all roles, access keys, checkable items,
themed separators, native HC hover) and status bars (StatusBar/StatusBarItem plus a live
shell bar in the demo). Plus the menus acceptance round (check/arrow glyph fixes, Icon
support) and the earlier dark-theme fixes. 8 new regression tests, all
injection-validated.

### Added — themed status bar: implicit StatusBar/StatusBarItem styles + a live shell bar

Status bars follow Light/Dark/HighContrast through implicit styles merged app-wide by
`ThemeManager` (the stock chrome stays system-light in dark apps): caption-size text (12)
on a 28px strip, the surface background, a 1px `SeparatorLineKey` top separator, 8px item
rhythm. Item separators are themed 1px Rectangles — `StatusBarItem` has NO
`SeparatorStyleKey` in WPF (unlike `MenuItem`; an initial keyed style silently compiled
by resolving to MenuItem's key — removed; documented). The demo shell docks a live bottom
bar spanning the window: the current page title and the current theme name, updated on
navigation and `ThemeManager.ThemeChanged`, with the theme item a polite live region.
Acceptance-run BEFORE shipping (the menus lesson): the critique caught the separator
Rectangle rendering 0px tall (no Height) and the guard being blind to it — fixed with a
16px rule and a height assert (injection-validated); right item gained a MinWidth so the
theme label never folds to zero on narrow windows. docs status-bar.md ×3.

### Fixed — menus acceptance round (user report: the Autosave check glyph misaligned)

The menus feature had shipped without its own `vcwpf-ui-review` pass — run now, it
returned REWORK and everything is fixed: the check glyph AND the submenu arrow were
Paths left on the default `Stretch` — smeared over / pinned to the top-left of their
cells (both now `Stretch="None"`, centered); `MenuItem.Icon` was silently dropped by the
template (an `IconPresenter` renders it; a check replaces the icon on checkable items,
Win11-style); the demo's status line was a dead CLR-property binding (now a dependency
property); hover feedback was invisible in High Contrast (the generic hover token aliases
Window there) — menus gained a dedicated `MenuHoverBackgroundKey` token (subtle in
Light/Dark, the native Highlight in HC) with the hover trigger pairing it to
`SelectionTextKey` (the native HC pairing; a no-op in Light/Dark) and gated on `IsEnabled`
(disabled items no longer light up); the gesture column got breathing room before the
submenu arrow; popup gutters moved onto the 4px grid. 5 regressions, 2 new guards
injection-validated.

### Added — themed menus: implicit Menu/MenuItem/ContextMenu styles in every palette

Main menu bars and context menus follow Light/Dark/HighContrast through implicit styles
merged app-wide by `ThemeManager` — plain WPF menus, no new types (the stock chrome
ignores Background setters, the proven class). One MenuItem template serves all roles
(top-level items collapse the check/gesture/arrow columns; an open top-level shows the
accent underline, Win11-style; submenu items render the check glyph, the muted
right-aligned `InputGestureText` and the submenu arrow); separators theme via
`MenuItem.SeparatorStyleKey`; ContextMenu renders a surface card (8px corners, 4px
padding); menu items are 32px minimum; keyboard is stock WPF (access keys via `_`,
arrows, first-letter jumps) plus the shared focus ring. The grid's header context menu
follows the theme automatically. Demo "Menus" page (bar + context area); docs ×3
(`menus.md`). Parity guard auto-extended; 3 regressions, injection-validated.

### Fixed — dark theme gaps in stock WPF elements (issue #17, pilot consumer report)

Links and ToggleButtons stayed on the light system chrome in dark themed apps: no palette
defined an implicit `Hyperlink` (system blue on #292929, ~1-2:1) or `ToggleButton` style —
the reporter suspected a Light/Dark parity gap; the sets were actually equal, both styles
were simply missing from ALL palettes. Fixed: an implicit Hyperlink style in every palette
(Foreground = `AccentTextKey`; dark #77B7F7 = 6.86:1 WCAG PASS — exactly the value the
reporter computed) and a full themed ToggleButton template (hover/pressed/checked states
through tokens, 32px minimum — the stock chrome ignores Background setters). Plus a PARITY
guard: the implicit style type set must be identical across Light/Dark/HighContrast (it
caught a silent dictionary-insert miss during the fix itself). 3 regressions,
injection-validated.

## [0.5.7] — 2026-11-17

The acceptance campaign's final three rounds: PropertyGrid search watermark/Esc/empty
state and docking chrome fixes, TreeList keyboard/a11y/summary honesty, and the
ConditionBuilder theming/localization/focus overhaul — plus a new `ErrorTextKey` semantic
token, localized operator captions ×3, and page-level honesty fixes (export feedback,
primary CTA placement, a live-data chart). 11 new injection-validated regressions.

### Fixed — seventh acceptance round: ConditionBuilder theming/l10n/focus, page honesty

The seventh `vcwpf-ui-review` round (Basic/Condition/Integration). The ConditionBuilder
carried literal colors (`Firebrick` error text, `LightGray` group borders), an unthemable
preview (opacity instead of a token) and RadioButtons no theme styled; hardcoded English
operator captions ("contains", "is not null", …) while everything else localizes; an
icon-only remove button with no accessibility name; a dead editor for a null/bare-root
Condition (structural edits mutated a throwaway host — the user's condition stayed null);
and the full rebuild on every edit destroyed keyboard focus. Fixed: a new
`ErrorTextKey` semantic token (all four palettes), tokens for the preview/error/border,
an implicit themed RadioButton style, all operator captions localized ×3, the remove
button named, the root normalized into a real And-group assigned back to `Condition`, and
focus restoration after structural edits (Add focuses the new row's first editor; the
text commit refocuses its own box with the caret at the end). Demo: Apply moved
bottom-right as the accent primary CTA (was a 90px neutral overlay inside the builder);
the Integration chart now computes from the GRID's live data (was a fresh data copy
regardless of grid state) with duplicate-group-add guarded. 4 regressions, 2 guards
injection-validated.

### Fixed — sixth acceptance round: TreeList keyboard/a11y/targets, honest summaries

The sixth `vcwpf-ui-review` round (TreeListView + Analytics/Pivot). Tree node checkboxes
and expanders were mouse-only, unnamed, and 16px targets: they now carry localized
automation names (expand/collapse state-aware), meet the 24px WCAG floor, and the tree
grows a keyboard surface — Left/Right collapse/expand the current node, Space in the tree
column toggles the node checkbox. The row peer's name now announces the node check state
and the OnRender-drawn per-level summary (previously pixels invisible to screen readers).
The summary render itself: follows the selection foreground inversion (was unreadable on
selected rows), uses the caption type token (was off-ladder 0.92×), never falls back to a
literal color, and reserves the last column's slot when it carries content (the summary
overprinted right-aligned cell values before). Demo honesty: exports report the localized
completion message with the target path and lock the clicked button; the Pivot caption no
longer claims in-UI field pickers; the row counter's "rows" word is localized
(RU leak fixed). 3 regressions, 3 guards injection-validated.

### Fixed — batch acceptance round: PropertyGrid search/empty/keyboard, docking chrome slivers

The fifth `vcwpf-ui-review` round (PropertyGrid template + the compact-chrome blast
radius of the themed Button style). The PropertyGrid search hint sat in `Tag` — which no
template renders — so the box was an unexplained empty field at 18px; it now carries a
watermark template (32px form-field minimum, MutedText hint, announced to UIA via its
localized string) and Esc clears the filter. A null `SelectedObject` rendered a blank
pane with a live search box filtering nothing — there is now a localized empty state
with the search hidden. Nested-property expanders were mouse-only — the toggle is
tab-reachable (Space expands) and its glyph resolves the text token explicitly (the
code-built-foreground lesson). The implicit themed Button style's 32px floor turned the
docking chrome buttons into 14x32 slivers (a v0.5.6 regression): compact chrome (pane
close, auto-hide tabs, pin) opts out locally with MinHeight/MinWidth=0. The implicit
TextBox style gained a 24px baseline (the WCAG icon-only floor) — form contexts set
their own 32. Off-grid margins normalized; the PropertyGrid style now carries the
typography tokens. Known limitation kept: property search matches top-level items only
(nested children build lazily). 4 regressions, 2 guards injection-validated.

## [0.5.6] — 2026-11-15

The Wizard acceptance round: a themed implicit Button style (full themed template in
every palette — the stock Aero2 chrome ignores Background setters), the accent primary
CTA (`PrimaryButtonStyleKey` + `OnAccentTextKey`), wizard keyboard (Enter confirms,
Esc cancels), page Header + step indicator in the default template, a localized empty
state, and a re-anchored date-dependent scheduler regression. 4 injection-validated
regressions.

### Added/Fixed — Wizard acceptance round: theming, keyboard, header/steps, empty state

The fourth `vcwpf-ui-review` acceptance (the Wizard template, library mode) returned
REWORK; everything is fixed. **Themed implicit Button style** in Light/Dark/HighContrast
(a full themed template — the stock Aero2 chrome is a light box on dark surfaces and
ignores Background setters, the same class as the ComboBox fix; hover/pressed/disabled
token states, the shared focus ring, the 32px minimum) plus the new `OnAccentTextKey`
token and the keyed `PrimaryButtonStyleKey` CTA style (accent fill; high contrast keeps
system chrome and marks the primary with weight). **Wizard keyboard**: Enter confirms
(Next/Finish), Esc cancels — keys a focused child already consumed are left alone.
**Header + step indicator**: the default template now renders each page's `Header`
(Subtitle SemiBold) with a localized "Step 2 of 3" line; `CurrentPage` moved to a
read-only dependency property (a CLR property never notified, so template bindings on
it could go stale). **Empty state**: a no-pages wizard shows a localized message and
hides the navigation footer. Footer spacing back on the 4px grid; buttons ≥32px.
`CurrentPageIndex` date-dependent scheduler regression re-anchored to a fixed Wednesday
(it asserted Today inside a WorkWeek — broken on weekends). 4 new STA regressions,
3 guards injection-validated.

## [0.5.5] — 2026-11-13

UI acceptance as a process + a theme/accessibility sweep over every editor and control
surface: the new `vcwpf-ui-review` gate skill, three full acceptances with all findings
fixed (themed templates and styles for ComboBox/TextBox/DatePicker/CheckBox/ComboBoxItem
across all four palettes; Scheduler automation peers and hidden-content cues; the
settings flyout's keyboard/overflow fixes), and the user-reported bugs (Department
editor empty — proxy binding path; unreadable editor text in dark themes; the initial
AutoComplete text). +17 injection-validated regressions.

### Fixed — Department editor empty when editing began (user report; root-caused)

The Column types page bound the combo/auto-complete columns' `ItemsSource` through the
page's BindingProxy with a path missing the `Data.` prefix — `{Binding Departments,
Source=PageProxy}` resolves against the PROXY (which has no Departments property), so the
columns received null and the editor rendered empty when editing began (dropdown too).
Fixed to `Data.Departments`/`Data.Names`. WHO LET IT SLIP: the original proxy round
validated the proxy MECHANISM with a correct path in an STA probe, but nothing covered
the live page's XAML — Control.Tests cannot reference the Demo assembly and FlaUI cannot
see the combo before edit mode; the new regression replicates the live flow (column +
proxy binding + BeginEdit) and asserts the editor shows the current value,
injection-validated with the broken path.

### Fixed — all-editors theme sweep (user request: re-verify every editor in every theme)

An R1b sweep (realized text-vs-background, pixel-measured per theme) over every library
editor — TextBox, MaskedTextBox, NumericUpDown, AutoComplete, ComboBox, CheckBox,
RadioButton, DatePicker and the PropertyGrid's realized editors — in Light/Dark/
HighContrast. Findings fixed: the stock **TextBox** rendered a white box on dark surfaces
(the grid's text editor, PropertyGrid value editors, the filter row) with an invisible
black caret — now an implicit themed style (Background/Foreground/BorderBrush/CaretBrush/
SelectionBrush) in every theme dictionary; the stock **DatePicker** (GridDateColumn's
editor) had the same white-box problem, fixed with implicit DatePicker and
DatePickerTextBox styles (the inner box is a SEPARATE type a TextBox style cannot reach);
**AutoComplete did not display its initial Text** (the DP-changed callback fired before
the template, found no text box and dropped the value silently — OnApplyTemplate now
pushes the current Text; NumericUpDown was suspected of the same but its coercion re-run
already covers it — no change, behavior now locked by a regression). Chrome guards use
the band MEDIAN luma (a min/max guard is blind to the white-chrome-black-text failure
mode). Calendar dropdown popups remain stock system controls (known limitation).

### Fixed — stock chrome text unreadable in themed apps (user reports)

Two dark-theme readability reports from the Basic binding page, both the same class the
new R1b gate now covers (palette pairs passed while REAL elements rendered unreadable):
the stock CheckBox painted its label `ControlText` black regardless of the theme
("Show column separators" — black on dark), and the themed ComboBox's dropdown kept
stock light ComboBoxItems under themed light text (the Department editor — light on
light). Every theme dictionary now carries implicit themed styles for CheckBox
(Foreground) and ComboBoxItem (Foreground + Background), merged app-wide by
ThemeManager. Regression: realized-contrast tests (checkbox text follows the theme;
dropdown item ≥ 4.5:1), injection-validated.

Follow-up (user report): the CLOSED combo editor still rendered light chrome under light
text — the stock ComboBox template IGNORES Background/BorderBrush (the chrome is baked
into the system theme), so setter-only styling painted the property, not the pixels
(probe: Background property #FF292929, text band all-light luma 232–255). The implicit
ComboBox style gained a full themed ControlTemplate (themed toggle+chrome, hover and
open states, PART_EditableTextBox for editable mode, themed popup surface). Pixel
regression: the dark editor's text band must contain both dark chrome (<80 luma) and
light glyphs (>200), injection-validated.

### Added — Scheduler accessibility and honest-window round (ui-review acceptance 3)

The calendar had no automation surface — occurrences were OnRender pixels, invisible to
screen readers. `SchedulerViewAutomationPeer` now exposes every visible occurrence as a
DataItem child (name = "Subject, start – end") with SelectionItem (select =
`SelectedOccurrence`) and Invoke (the double-click channel); selection changes raise UIA
events. Pinned hour windows no longer silently hide data: each day column draws a
"▲ N / ▼ N" cue at its window edges counting occurrences clipped above/below
(`HiddenCounts` test hook). Keyboard selection scrolls the occurrence into view. Demo:
the toolbar fixes 4px button gaps (→8), the status line moved into a star-sized Grid
column (TextTrimming inside a horizontal StackPanel never engaged), the view combo shows
display names ("Work week") instead of raw enum identifiers and carries an accessibility
name, the status line is a polite live region, and the misleading "double-click to
rename" promise became an honest "drag to move, edges to resize". 4 new STA regressions,
3 guards injection-validated.

### Fixed — first ui-review acceptance round (Settings flyout + Editors)

The new `vcwpf-ui-review` acceptance skill ran on two surfaces; the findings are fixed.
Library: an implicit themed `ComboBox` style in every theme dictionary (merged app-wide
by `ThemeManager`) lifts stock 22px light-chrome boxes to the 32px field minimum with
theme-correct colors; `NumericUpDown` is no longer a dead tab stop (the inner TextBox
owns the caret), its spin buttons reach the 24px target width and gained a real
`IsMouseOver` state (the old template rested on the hover token with no trigger — hover
was invisible). Demo: the settings flyout's theme radios are a vertical list (the
horizontal row overflowed the 380px flyout — trailing options were unreachable), the
flyout takes keyboard focus on open and closes on Esc, the "High contrast" radio no
longer claims "(follow Windows)" (that mode pins the theme; only System follows the OS),
combos carry accessibility names; the Editors page gained 16px section headers, caption
wrapping, 32px form fields, an AutoComplete section and a live values readout.
Regression guards: themed-ComboBox (×3 themes), tab-stop metadata, spin width + hover
trigger — all injection-validated.

## [0.5.4] — 2026-11-11

High-contrast theme following the live Windows contrast scheme, the scheduler keyboard
surface + theme-token polish (two dark-theme bugs fixed), Gantt chart-artifact tokens,
and −25% Pivot bucketing allocations.

### Added — Gantt theming tokens

The Gantt timeline's chart artifacts drew with literal brushes (the same class the
Scheduler round removed): the milestone diamond was gray-on-black regardless of the
palette — invisible in dark — and nothing followed high contrast. Everything resolves
through theme tokens now: the today line reuses `NowLineKey`, milestone diamonds fill
with `MutedTextKey` and outline with the text brush, task/summary bar borders and
dependency links use `SeparatorLineKey`/`MutedTextKey`, row separators `GridLineKey`,
and the new `BaselineFillKey` carries baseline bands (palette-complete in all four
themes; high contrast maps it to the window color). Non-working day shading is the
muted brush at low opacity. The theming docs gained a chart-tokens note (en/ru/zh).

### Added — Scheduler polish: keyboard surface, theme tokens, live now line

The scheduler had no keyboard channel (UX profile keyboard MUST): arrows now walk the
selection through the visible occurrences by start time, `Enter` activates (the
double-click channel), `Delete` removes the appointment (new `AppointmentDeleted`
event), `T` anchors to today, `Esc` clears; clicking the view focuses it and the focus
ring follows `FocusVisualKey`. The day/month panels' literal brushes are tokenized
(`EventFillKey`, `NowLineKey` — palette-complete in all four themes; high contrast maps
them to Window/HotTrack), fixing two real dark-theme bugs found in the audit: month
chips drew BLACK text regardless of the palette, and neighbor-month days wore a white
translucent veil (a bright bar in dark theme — now the day number is simply muted).
The now line and today highlight now refresh on a 60-second timer instead of going
stale on an idle screen.

### Added — High-contrast theme (`GridTheme.HighContrast`)

The accessibility palette (UX profile A11Y-003 — support Windows contrast preferences):
every brush token aliases a live system color (`SystemColors` via `DynamicResource`), so
the UI follows the user's contrast scheme and repaints instantly when they switch it.
Selection pairs `Highlight` with `HighlightText` — the new `SelectionTextKey` token flips
the selected-row text with the background, keeping inverted schemes (white highlight,
black text) readable. Accent overrides (`SetAccent`) are ignored while in contrast mode
and return automatically on switching back to Light/Dark. The demo settings offer the
mode; `System` mode resolves to it while Windows runs a contrast scheme (the watcher now
polls `SystemParameters.HighContrast` too). The stale "no built-in Light/Dark switch yet"
paragraph in the theming docs was refreshed along the way.

### Changed — Pivot engine: −25% allocations on the bucketing hot path

GC-probe bisection found the churn: per-item `object?[]` axis-key arrays (200k per
compute) and `SelectMany().ToList()` copies in the row/column totals. Now: reusable
scratch key buffers (the dictionary materializes a key only on first sight — 40 clones
instead of 200k arrays), one pooled list refilled per row/column for the totals, and
`Array.Empty` for empty intersections. BDN Pivot_100k: 38.1 → 28.5 MB (−25%), time
neutral. Semantics unchanged (the full Pivot test matrix + the randomized three-way
totals invariants are green).

## [0.5.3] — 2026-11-11

ConditionEvaluator ~9x faster with ~108x less memory on the hot path, two user-report
fixes (the empty Department dropdown — columns are outside the visual tree, now served
through a BindingProxy in the demo; invisible column separators — a dedicated
`SeparatorLineKey` token), the UI/UX design guidelines adopted (docs + AGENTS.md rules)
and the demo aligned to them (4/8 spacing grid, type ladder, 32px interactive height).

### Changed — demo aligned with the UI guidelines (spacing grid, type ladder, captions)

Mechanical pass over every demo page + the shell per `docs/ui-guidelines.md`: all
`Margin`/`Padding` values normalized to the 4/8 grid (10→12, icon gaps 6→4, 18→16,
flyout 14→16, wizard status 10→12; label→field 4–6 kept where it is exactly that);
the callout card radius 6→8. The shell now runs on the theme font token + Body 14
(`FontSizeBodyKey`), page padding 16→24, the page title 22→24 SemiBold (24–28 ladder),
every secondary caption is now Caption 12 + `MutedTextKey` instead of `Opacity=0.7`
(19 TextBlocks; xmlns added where missing), nav item padding on the grid, and an
implicit `Button` style sets the 32px minimum interactive height (toolbars, the
settings flyout, the wizard template buttons). UI e2e 21/21 green.

### Added — UI/UX design guidelines adopted (XAML rules, Windows 11 / Fluent)

`docs/ui-guidelines.md` (from the user's master `UI_GUIDELINES.md`) + a condensed rules
section in AGENTS.md: the 4/8px spacing grid (no arbitrary margins), the type ladder
(Page Title 24–28 SemiBold … Caption 12 muted), Fluent layers (Base/Card with 1px border
+ CornerRadius 8), accent-for-one-primary-action-only, control metrics (32px interactive
height, 4–6/8 corner radii), labels above fields, Windows button order with action
verbs, UX patterns (300 ms progress, empty states, LostFocus validation without
MessageBox, Tab/Enter/Esc) and clean-XAML rules (ResourceDictionary reuse, vector icons,
AutomationProperties.Name on icon buttons, no gratuitous x:Name). Existing surfaces are
audited incrementally like the other profiles.

### Fixed — column separators invisible after the Fluent 2 alignment (user report)

The opt-in `ShowColumnSeparators` drew with `GridLinesBrush` (#F0F0F0 after the Fluent
alignment) — nearly white on the white surface, i.e. invisible. Separators now use their
own palette token `GridResources.SeparatorLineKey` (#E0E0E0 light / #3D3D3D dark — the
Fluent divider shade, deliberately darker than GridLine); `ColumnSeparatorBrush` still
overrides. Pixel regression (the frozen boundary at x=70 must carry a separator pixel
against the white surface) + a token-vs-GridLine darkness assert; injection-validated
(the old near-white brush → red).

### Fixed — demo ColumnTypes: Department combo's dropdown was empty (user report)

The page bound the combo/auto-complete columns' ItemsSource with `RelativeSource
AncestorType=Window` — but grid columns are DependencyObjects OUTSIDE the visual tree,
so the ancestor walk never resolves (probed: column ItemsSource stayed null). The demo
now uses the canonical BindingProxy Freezable (inherits the page DataContext in
Resources, forwards it to the column bindings). STA regression: the ancestor path leaves
the column ItemsSource null (documented failure mode), the proxy path populates the
editor with all items (injection-validated).

### Changed — ConditionEvaluator hot path: ~9x faster, ~108x less memory

GC-probe profiling showed the 680 B/item from the benchmarks came from
`PropertyAccessor.GetOrCreate` (344 B on EVERY call, cache hits included — the KVP+dict
read path) and a `GridFilterDescription` allocated per item per expression. Fix:
`GridFilterDescription.MatchesCore` — a shared static evaluation path (grid engine and
condition trees still cannot diverge) — plus a weak per-expression
`ConditionalWeakTable<Type, PropertyAccessor>` accessor cache, invalidated when
`FieldName` changes. Benchmark 100k mixed tree: 85.8 ms → 9.4 ms, 67.8 MB → 0.6 MB.
Semantics unchanged (the full condition test matrix and the randomized invariant
round-trips are green).

## [0.5.2] — 2026-11-10

Keyboard activation of template cells (#16): Space invokes the first Invoke/Toggle child
of the current `CellTemplate` cell through its automation peer; plus a date-dependent
test fix.

### Added/Fixed — keyboard activation of template cells (#16)

`GridTemplateColumn` cells with interactive content (e.g. a star Button with
`Focusable=False`, deliberately out of the Tab chain) had no keyboard channel. **Space**
on the current template cell now activates the first Invoke/Toggle child through its
automation peer — the same channel assistive tech uses; checkbox columns keep their
existing Space toggle, plain cells consume nothing. Regression tests drive the real
KeyDown path (injection-validated). Also fixed a date-dependent GoToToday test that only
held while tests ran on a Monday (WorkWeek range starts Monday; the assert now checks the
alignment).

## [0.5.1] — 2026-11-10

Gantt UX-guideline compliance (two-level axis, summary bars, legend, labels, wheel zoom,
drag-pan, cursor feedback, per-task BarBrush), Fluent 2-aligned default themes with the
centralized `ThemeManager` (+ accent presets, palette tokens and a completeness
contract), the demo application settings flyout (theme/accent/language with a System
mode following Windows), diverse testing campaigns (adversarial, invariant, culture
matrix, UI stress — three real bugs found and fixed), and five dark-theme/alignment
fixes from user reports.

### Added — centralized ThemeManager, palette tokens for render code, System mode

Theming round from the best-practices research (MS stylable-controls guidelines, .NET 9
Fluent/ThemeMode, VS theming recipes, DevExpress application-themes model):

- **`VCWpfControls.Themes.ThemeManager`**: application-level palette switch +
  `SetAccent(AccentOverride)` brand overlay + `ThemeChanged` (the DevExpress/Fiori
  centralized pattern; the MS-recommended app-level redefinition). The demo's theme layer
  became a thin adapter over it; per-grid `GridThemeManager` remains for opt-ins.
- **New palette tokens** `MutedTextKey` (hint/secondary text) and `BarFillKey` (opaque
  body fills drawn by custom render code); remaining hardcoded colors tokenized:
  NumericUpDown spin buttons (was #F3F4F6), the editor hint (was #9CA3AF), Gantt
  bar/legend fills (were Brushes.LightGray — 6 sites).
- **Palette completeness contract**: reflection test asserts every theme dictionary
  defines every brush token (injection-validated: a token removed → red). Generic owns
  typography/focus; Light/Dark own the brushes.
- **Demo System mode**: third theme radio "System (follow Windows)" — resolves the OS
  `AppsUseLightTheme` preference and follows it live via a 2-second watcher (a
  stand-in for .NET 9's ThemeMode="System"). E2E asserts the wiring.
- AGENTS.md gained the codified theming rules (no literal colors; SetResourceReference
  for code-built elements; new theme = all tokens; grep for template-copy siblings).

### Fixed — filter row editors shifted right of their columns (user report)

The filter row presenter carried a template `Margin="8"` while the headers/cells sit at
slot origin 0 — the old cells margin was removed by the alignment fix long ago, but the
filter row (and the summary row) kept their copies: every filter box sat 8px right of its
column. Both presenters now have no horizontal margin; filter editors get a 2px inset
INSIDE their slot (alignment preserved). STA regression asserts each editor starts within
2.5px of its column header (injection-validated: the 8px margin restored → red).

### Fixed — PropertyGrid property names black in dark theme (user report)

The PropertyGrid's code-created texts (category headers, property names, expandable value
texts, read-only editors) rendered BLACK on the dark surface: Foreground inheritance from
the control's style does not reliably reach TextBlocks built in code. Every created text
now binds to the `TextBrush` palette token explicitly (`SetResourceReference`). STA
regression walks the rendered items under Dark and asserts light text on every TextBlock
(injection-validated: binding dropped → red).

### Fixed — dark theme: invisible settings labels and white alternating rows (user report)

- New palette token `GridResources.AlternatingRowBackgroundKey` (#FAFAFA light / #2F2F2F
  dark); the demo's Basic/Selection pages used a hardcoded near-white alternation that
  stayed white in dark theme (white rows + white text). All hardcoded demo colors audited
  away: info callouts → SelectionBackground, the PropertyGrid splitter → HeaderBorder.
- The settings flyout labels/radio texts now follow TextBrush (default black-on-dark made
  them invisible).

### Added — demo application settings (theme, accent, language)

Settings live in a FLYOUT under the navigation (the gear button, VS Code/Fiori pattern),
not a page. New: the Light/Dark theme now applies APPLICATION-WIDE (the shell sidebar
follows the palette too — DynamicResource brushes), four accent presets override the
brand tokens live (Default/Purple/Green/Orange; the Fiori qualitative pattern through the
GridResources keys), and the library language switches en-US/ru-RU/zh-CN observably
(localized strings: menus, hints, wizard buttons). Settings persist to
`%AppData%/VCWpfControls.Demo/settings.json` and restore on the next launch (culture
applied at startup, before the UI). The Analytics page's per-grid theme toggle is removed
in favor of the single global source. Fixed: the nav ListBox's default white background
and system selection painted over the dark sidebar — it is now transparent with
theme-aware item states (hover/selected from the palette); the whole shell follows the
theme (gear button, content surface, header texts). E2E: theme/accent/language churn through the real
shell with an observable Russian «Далее» assertion (serialized "UiSerial" collection so
language persistence cannot race the wizard stress test; always restores defaults).

### Changed — default themes aligned with Fluent 2

The Light/Dark palettes now follow the Fluent 2 foundations: brand `#0F6CBD`/`#479EF5`,
the tinted neutral ramp, brand-tinted selection, neutral hovers. New foundation tokens on
`GridResources`: `FontFamilyKey` (Segoe UI Variable with fallback, applied to the grid),
the 12/14/16/20 type ramp (`FontSizeCaption/Body/Subtitle/Title`), and the 2px rounded
accent `FocusVisualKey` focus ring (grid + column headers). Corner radii follow the
Fluent 4/8 convention (blocks/chips 4, cards 8). Any token stays overridable through the
usual keys; chart internals keep deliberately denser sizes. 4 STA tests pin the tokens
and both palettes (accent injection-validated). One pixel test's darkness detector
learned to exclude accent-colored glyphs (the new brand blue is darker than the old one
and the sort arrow started reading as "text bleed"; BGRA channel order honored).

### Added — Gantt UX-guideline compliance round (Oracle FusionFX / SAP Fiori / Smartsheet)

Audited the chart against the three guidelines and closed every gap (the four misses plus
the four user-approved debatables):

- **Two-level time axis**: a major row (months, years at Month zoom —
  `GanttEngine.BuildMajorTimescale`) above the minor zoom-unit row; required by Oracle and
  Fiori.
- **Oracle summary bars**: parents render as thin bracket bands carrying the
  duration-weighted completion of ALL descendants (`GanttEngine.SummaryCompletion`);
  milestones weigh one day.
- **Legend** strip pinned to the timeline bottom (`ShowLegend`, default on): task /
  summary / milestone / critical / baseline / non-working samples, localized ×3
  (6 new strings).
- **Bar labels** after the bars (`ShowBarLabels`, default OFF per Oracle), clipped.
- **Discrete wheel zoom**: the wheel steps Day ↔ Week ↔ Month through the view's
  `TimescaleUnit` (bindings stay in sync).
- **Drag-to-pan** empty chart space scrolls the timeline; **cursor feedback**
  (SizeWE/SizeAll/Hand) over edges/bodies/empty rows.
- **`GanttTask.BarBrush`**: optional per-task color (the Fiori qualitative palette
  pattern); null = theme.

5 Core + 8 STA tests; the major-axis and the weighted-rollup regressions are
injection-validated. Docs gantt.md ×3 gained a compliance section; demo toggles +
a category brush.

### Fixed — Wizard gate ignored programmatic/UIA changes (found by the UI stress round)

Two broken links kept the Next button disabled forever when CanLeave changed without USER
INPUT (bindings, the UIA Toggle pattern — the same class as the earlier funnel a11y bug):
(1) page propagation relied on the page's logical `Parent` being the Wizard — null for
code-built pages; the Wizard now subscribes to every page's CanLeave through a dependency
property descriptor when pages enter/leave the collection. (2) the buttons carry commands
whose CanExecuteChanged rides `CommandManager.RequerySuggested` (input-driven only), so
`IsEnabledCore` kept the stale disabled verdict and overrode the direct IsEnabled set —
`RefreshNavigation` now ends with `CommandManager.InvalidateRequerySuggested()`.
STA regression (programmatic gate enablement) + UIA e2e (gate toggle → Next → Finish),
injection-validated (requery skipped → red).

### Added — UI stress round (pattern-only e2e through the real shell)

`UiStressTests`: sorting through header Invoke (ascending → descending → cycling every
column), cell validation through the Value pattern (valid input persists, garbage is
rejected keeping the previous value), the full Wizard gate/finish flow through Toggle and
Invoke, three rapid no-wait navigation sweeps and Scheduler/Gantt view-switch churn loops.

### Added — diverse testing campaign (adversarial, invariant, culture matrix, churn)

- `EngineEdgeCaseTests` (Core): degenerate/hostile inputs for Scheduler (inverted ranges,
  zero/negative recurrence intervals, Count 0, past Until, far-future dates), Gantt
  (unknown link ids, self-link cycles, empty charts, month timescale across a year
  boundary), Pivot (empty source, fully filtered-out fields), Condition parser garbage
  and clipboard-unconvertible inputs.
- `EngineInvariantTests` (Core): seeded randomized property tests — AutoSchedule on 50
  random acyclic graphs (every link satisfied afterwards, durations preserved, no
  inversions), LayoutOverlaps lane consistency vs an INDEPENDENT union-find clustering
  (exactly-once placement, lane bounds, overlapping pairs never share a lane, no wasted
  lanes per cluster), Pivot totals equal the source sum three ways, condition
  Format→Parse fixed-point after normalization.
- `CultureMatrixTests` (Core): the same weekly expansion yields byte-identical dates
  under ru-RU/en-US/zh-CN/de-DE/ar-SA/Invariant; clipboard numeric/date round-trips per
  culture; timescale captions non-empty everywhere; Week view always spans 7 days.
- `StressChurnTests` (STA): a 300-mutation storm under active sort+grouping converges to
  the exact live item set; a 20-wave sort/filter/group settings storm keeps the grid
  alive with a non-empty view.
- **Fixed (found by the campaign)**: `SchedulerEngine.OccurrencesOf` now guards the model
  contract — appointments with `End <= Start` (zero/negative length) contribute NO
  occurrences (previously they leaked garbage occurrences into Expand/LayoutOverlaps/
  FindConflicts). The regression test was observed red before the guard.

## [0.5.0] — 2026-11-09

The Scheduler/Calendar flagship (UI-free engine + control + interactions), Gantt
non-working-day scheduling, baselines, inline tree editing and timeline virtualization,
`GroupHeaderTemplate`, per-cell Value/GridItem UIA patterns, engine benchmarks, plus the
review fixes (tree/timeline scroll sync) and accessibility names for every unnamed button.

### Fixed — accessibility names for unnamed buttons (found by the demo tour)

Buttons whose content is a panel or a glyph read as UNNAMED to screen readers and UIA
clients. Named: the demo's icon toolbar buttons (Analytics/Tree list/Docking, 14
controls), the column-header filter funnels (`PART_FilterButton`, "Filter: <column>"),
the NumericUpDown spin buttons (new localized strings NumericIncrease/NumericDecrease ×3)
and the docking zone tab toggles + their close buttons ("Welcome"/"Close: Welcome").
New FlaUI regression: every page's interactive buttons must carry a name (scrollbar
system chrome excluded) — validated by injection (funnel name removed → red).

### Added — GroupHeaderTemplate, cell UIA patterns, engine benchmarks

- `GridControl.GroupHeaderTemplate` (DataTemplate): replaces the default caption on every
  group row; the context is a `GridGroupHeaderInfo` (Key / ItemCount / Level / ColumnName /
  Caption). Runtime template changes re-apply to rendered group rows. `PART_GroupHeaderContent`.
- Cell UIA polish: `GridCellAutomationPeer` now exposes the **Value pattern** (reads the
  formatted cell value; writes go through the paste conversion path `TrySetCellText`,
  read-only columns reject with the UIA contract exception) and the **GridItem pattern**
  (row/column coordinates, spans, containing grid) — assistive tech and UIA clients can
  read and edit cells directly.
- `EngineBenchmarks` (BenchmarkDotNet): Pivot 100k×5×8 with totals, an And/Or condition
  tree over 100k items, Gantt auto-schedule/critical path on a 1000-task chain, Scheduler
  100 daily series × 3 years expansion and a dense 1000-occurrence lane layout. Results in
  `benchmarks/RESULTS.md`.
- Docs: sorting-filtering-grouping ×3 (custom group headers). UIA e2e: the Basic page's
  cell Value pattern reads and writes through the real shell.
- 5 STA tests; template-wiring and value-write regressions injection-validated.

### Fixed — Gantt tree/timeline scroll sync (found in review)

The tree→timeline vertical mirror was dead on arrival: the hook searched the tree's
ScrollViewer at the owner's `OnApplyTemplate`, before the tree's own template (with
that viewer) applies — so nothing subscribed. Additionally the two halves scroll in
different units (the tree in items, the timeline in pixels), so both directions passed
raw offsets around (clamping to the end / never moving). Now the hook attaches deferred
at Loaded priority and both directions convert through the row height. Regression test
covers both directions on a 300-task chart (injection-validated).

### Added — Gantt baselines, inline editing, timeline virtualization

- **Baselines**: `GanttTask.BaselineStart`/`BaselineFinish` render as a thin gray band
  under the actual bar (`GanttView.ShowBaseline`, default on); the bar tooltip shows the
  baseline range and the start variance in days.
- **Inline editing**: the tree columns write THROUGH to the task (`GanttTaskNode`
  properties got setters); committing a Start/Finish/% edit re-runs auto-scheduling and
  the critical path and raises `TaskEdited` — the same semantics as a bar drag.
- **Timeline virtualization** (also fixes a latent extent bug): the timeline panel now
  reports its true size (`MeasureOverride` = header + rows × row height) so the vertical
  scroll reaches every row, the timeline ScrollViewer shows its scrollbar (Auto) and
  stays in lock-step with the tree, and rendering culls to the visible viewport band —
  300 tasks draw ~17 rows' worth of bars instead of all of them.
- Demo "Gantt": baseline data on build/test (slipped vs plan) + a "Baseline" toggle.
  Docs gantt.md ×3. 7 STA tests; regressions injection-validated (baseline reading the
  actual dates, edit-wiring removal, culling bypass).

### Added — Gantt non-working days

- `GanttCalendar` (UI-free): weekend weekdays (Sat/Sun by default) + explicit holiday
  dates; `IsWorkingDay`, `AddWorkingDays` (positive/negative, throws on a calendar with
  no working days), `NextWorkingDay`.
- Calendar-aware `GanttEngine.AutoSchedule(tasks, links, calendar)` and `EarliestStart`
  overload: durations and lags count in WORKING days and a moved task never starts on a
  non-working day. Manual satisfying dates stay untouched; `CriticalPath` remains
  calendar-day based; a null calendar keeps the historic math (the 2-argument overload
  is unchanged).
- `GanttView.Calendar` DP: the timeline tints non-working days under the grid and
  auto-scheduling (when on) switches to working-day math; toggling re-runs both.
- Demo "Gantt": a "Skip weekends" toggle (weekends + a sample holiday). Docs gantt.md ×3.
- 12 Core + 4 STA tests; regressions injection-validated (engine snap bypass → red,
  view wiring to null → red; the snap test needed a manual-Saturday-finish predecessor —
  lag-based cases alone never exercise the snap).

### Added — Scheduler stage 3 (interactions)

- Day/work-week/week views are editable (month stays read-only for now): drag a block to
  move (vertical = snapped time, horizontal = whole days; all-day band chips by days
  only), drag its top/bottom edge to resize (at least one snap of duration is kept), and
  drag out a range on empty space to create — a localized "New appointment" is added to
  `Appointments` and `AppointmentCreated` fires. Everything snaps to the new
  `SnapMinutes` DP (default 15). Live drag previews ghost the drop position; cursors
  (SizeNS/SizeAll/Cross) hint the zones. `AppointmentEdited` fires after a commit and the
  views rebuild. Recurring series are not drag-editable (the rule owns the times).
- 9 STA tests (`SchedulerInteractionsTests`), incl. one through the real
  down/move/up mouse path; the recurring guard and the minimum-duration clamp are
  injection-validated regressions. New `SchedulerNewAppointment` string ×3.
- Demo "Scheduler" page reports moves/resizes/creates in the action log.

### Added — Scheduler stage 2 (the control)

- `SchedulerView`: Day / WorkWeek / Week / Month views over the stage-1 engine
  (`ViewType`, `AnchorDate` — unset anchors to today, `Navigate`/`GoToToday`).
  Day-family views: pinned time ruler + day headers, one column per day, the
  `DayStartHour`/`DayEndHour` visible window (blocks outside clip away), side-by-side
  lanes for overlapping occurrences, an all-day band (chips span their days, max 3 rows),
  overnight occurrences as per-day clipped segments, today tint and a dashed now line.
  Month view: the 42-day grid with weekday headers, neighbor-month dimming, today
  highlight and 2 chips per cell + a "+N more" overflow row.
  Click selects (`SelectedOccurrence`, two-way); double-click raises
  `OccurrenceDoubleClicked` for editor integration. `Appointments` mutations refresh
  the views.
- Demo page "Scheduler" (recurring sample data anchored to today: standup, 1:1, planning,
  retro, a 3-day all-day conference, overlapping reviews and an overnight on-call).
- 12 STA tests (`SchedulerViewTests`); two regression injections validated (midnight
  segment mapping, lane split). UIA e2e: view switching + navigation on the demo page.

### Added — Scheduler stage 1 (headless engine)

- `VCWpfControls.Scheduler` engine + model (UI-free, no STA): `SchedulerAppointment`
  (all-day, resource, location), `SchedulerRecurrence` — an RRULE subset: Daily / Weekly
  (weekday set) / Monthly (day-of-month, clamped into short months — the 31st lands on the
  last day of February) / Yearly (month + day, Feb 29 → Feb 28 in non-leap years), interval
  (every N units), `Count`/`Until` limits with RFC-5545 semantics (counted from the SERIES
  start, not the queried range; deleted occurrences still consume their slot) and per-date
  `Exceptions`.
- `SchedulerEngine`: `Expand`/`OccurrencesOf` (half-open range overlap — touching a
  boundary is not inside), `LayoutOverlaps` (interval-graph lane clustering for day/week
  views: transitively overlapping occurrences share a cluster; touching intervals share a
  lane), `FindConflicts` (per-resource double bookings; touching ≠ conflict; no resource =
  never conflicts), `ViewRange` (Day / WorkWeek Mon-Fri / Week by culture / Month) and
  `MonthGrid` (42-day six-week grid aligned to the culture week start).
- 28 Core tests. The weekly walk's day offset is computed from the CULTURE week start, not
  the enum value — the naive `(int)day` produced Saturdays for Friday selections under
  Monday-first cultures (caught red by the weekday test, fixed to green).

### Added / Fixed — fit options (user request)

- New `GridControl.FillColumnsToViewport()` + header-menu "Fit all columns (fill width)":
  scales the visible columns proportionally to their current widths until they exactly
  fill the control (water-filling; `MinWidth` pinned and redistributed; minimums beyond
  the width keep the scrollbar). String `BestFitAllFill` x3.
- Fixed BestFit hiding short headers ("ID"): `MeasureHeaderWidth` now reserves the
  template's real furniture (margins 15 + always-laid-out sort slot 14 + funnel 24 when
  filterable = up to 53px) instead of a flat 34px — the text area of short headers was
  clipped to zero while the cell text stayed visible. Regression test asserts the
  header ContentPresenter keeps a visible width (injection-validated); the stale
  `< 90px` expectation in the content-fit test was updated to the header-visible bound.

### Changed — header menu "Filter..." now filters BY CONDITION (user request)

- The right-click "Filter..." entry opens the condition builder (`ConditionBuilder`)
  PRESEEDED with one Equals condition on the clicked column — filter by condition instead
  of the value-check multitude. The value list moved to a separate "Filter by values..."
  entry, and the old duplicate "Filter......" text (two near-identical entries —
  `FilterEllipsis + "..."` next to `FilterEllipsis`) was removed. `OpenConditionDialog`
  takes an optional column; tests drive it through `ShowConditionDialogModally = false`
  (modal/non-modal share one path). New string `FilterByValues` x3. Preseed
  injection-validated.

### Fixed — pivot automation names + clipboard copy (found by the new e2e round)

- `PivotTextColumn` overrides the new virtual `GridColumnBase.GetCellValue` to resolve its
  display `Path` (`Values[i].Caption` / `Cells[c]` / `Totals[m]`). The base read
  `FieldName`, which on pivot columns names a whole collection — row/cell automation names
  (and TSV copy from a pivot) carried `System.Object[]` instead of the cell text. Caught by
  the first run of the new Pivot e2e; regression test injection-validated.

### Added — FlaUI e2e for the post-v0.3 pages

- `PostV3PagesUiTests` (UIA-pattern-only): Pivot (totals column + grand row through the
  Table/DataItem patterns — this is the test that caught the GetCellValue bug), Gantt
  (tree headers/rows, critical-path toggle, month zoom, Reset — the full-rebuild path in
  the real shell), Conditions (builder add/remove condition row, empty-condition Apply
  keeps all rows), Charts & Ribbon (page renders with the third-party ribbon + our grid;
  Fluent exposes no UIA children — documented in the test, out of scope).
- `DemoSmokeTests` navigation sweep now asserts page automation ids for Wizard, Pivot,
  Gantt, Conditions and Charts & Ribbon too; the Gantt sample page gained its id.

## [0.4.0] — 2026-11-08

Gantt chart: headless scheduling engine, GanttView (task tree + timeline), drag interactions (move/resize/link with live re-scheduling).

### Added — Gantt control (stage 3: drag interactions)

- Timeline drags, all day-snapped: **move** a bar body (Start/Finish together, milestones
  fixed), **resize** via the edges (at least one day kept, clamp guarded), **link** by
  Alt+dragging from an edge onto another bar — a rubber band follows the pointer and the
  drop creates a `FinishToStart` dependency.
- `GanttTimelinePanel.TaskEdited` / `LinkCreated` events; `GanttView` surfaces them, adds
  drawn links to `Dependencies` and re-runs `AutoSchedule` + `CriticalPath` after every
  edit (a full rebuild — the tree columns read dates through one-way bindings without
  change notifications, so only fresh wrappers show new dates).
- Demo page "Gantt" (release-plan sample, toggles, zoom, reset, action log). 9 STA tests
  (hook semantics incl. clamps validated by bug injection; view wiring: edit → successor
  reschedule, drawn link → Dependencies + cascade). Docs x3 updated.


### Added — Gantt control (stage 2: rendering)

- `GanttView`: the task hierarchy in a TreeListView (left, splitter-resizable) plus the
  `GanttTimelinePanel` timeline (right) — bars with a completion fill, milestone diamonds,
  dependency arrows for FS/SS/FF/SF (critical links accented), a dashed today line, and
  day/week/month zoom. `TaskRowHeight` keeps both halves in lock-step; the timeline
  scrolls horizontally and mirrors the tree's vertical scroll. `AutoSchedule` runs the
  engine on load/change; `ShowCriticalPath` outlines zero-float bars/links; double-click
  on a bar raises `BarDoubleClicked`.
- `GanttTaskNode` wraps tasks for the tree grid (Name/Start/Finish/% columns); the row
  order maps the FLATTENED tree render order — the tree's Items is already flat, so the
  first version's recursive collection duplicated children (caught by an order test).
- Layout note: a TreeListView in an Auto grid column is measured with infinite width and
  its headers presenter returns PositiveInfinity — the template pins the tree width.
- Docs x3 (new "Gantt" page). 6 STA tests (tree+timeline from flat tasks, parent-first
  order, bars/milestones rendered, auto-schedule shift, critical-path toggle, zoom;
  offscreen pixel check green except the disconnected-RDP environment, CI verifies).


### Added — Gantt engine (stage 1: headless)

- UI-free scheduling core for a Gantt chart: `GanttTask` (id/name/start/finish/completion/
  milestone/parent — flat list keyed by id), `GanttDependency` with all four precedence
  relations (FinishToStart/StartToStart/FinishToFinish/StartToFinish) plus lag days
  (negative = lead/overlap).
- `GanttEngine.AutoSchedule`: forward-only relaxation — violating successors shift to the
  earliest satisfying date (duration captured before the move; the first version recomputed
  it after moving the start and collapsed cascaded tasks to zero days — caught by the
  chain test). `GanttCycleException` carries the cycle path (self-references included;
  links with unknown ids are ignored).
- `GanttEngine.CriticalPath`: CPM floats over a Kahn topological order (early/late passes);
  critical = zero total float; FF/SF constrain the successor's finish keeping its duration.
  With no links only the project-finish task is critical.
- `GanttEngine.BuildTimescale` (Day/Week/Month; weeks align to the culture's first day —
  invariant starts Sunday, de-DE Monday) + `AlignToWeek`. 20 Core tests; the critical-float
  comparison is injection-validated.


## [0.3.1] — 2026-11-08

Condition expression editor (engine → ConditionBuilder control → grid/pivot integration), third-party integration recipes (LiveCharts2 + Fluent.Ribbon), nested docking splitter groups. The v0.3 roadmap is complete.

### Added — docking: nested splitter groups

- `DockPane.SplitGroup` (int, default 0): panes of one zone sharing a group tab together;
  each distinct group gets its own host stacked INSIDE the zone with an independent
  GridSplitter (left/right zones stack vertically, top/bottom horizontally; center ignores
  groups). `DockZoneGroup` hosts the stack — the template's zone host becomes its primary
  entry, so plain layouts are unchanged.
- Zone visibility now considers nested hosts (a zone stays visible when only a split-group
  host has panes); hiding the last pane of a group prunes its host and splitter;
  `SplitGroup` round-trips through SaveLayout/LoadLayout (`sg` attribute).
- 4 STA tests (grouping/splitter presence, prune-on-close, zone visibility via nested
  hosts, XML round-trip); routing validated by injection. This closes the last v0.3
  roadmap item.


### Added — third-party integration recipes (LiveCharts2, Fluent.Ribbon)

- Demo page "Charts & Ribbon" (verified, runs): a Fluent.Ribbon toolbar (grouping
  commands) above the grid and a LiveCharts2 CartesianChart charting the salary totals
  per department. Demo-only packages (CPM): LiveChartsCore.SkiaSharpView.WPF 2.0.5,
  Fluent.Ribbon 11.0.2 — both MIT; the LIBRARY stays dependency-free.
- Docs ×3 gained an "Integration" page with the verified recipes: NU1701 suppression
  needed for LiveCharts2's SkiaSharp/OpenTK fallback assets; Fluent's namespace is a
  plain `clr-namespace:Fluent;assembly=Fluent` (the urn:/https: forms do not resolve);
  charting grid aggregates and pivot totals.


### Added — condition editor stage C: grid and pivot integration

- `GridControl.CustomFilterPredicate` (`Predicate<object?>`): ANDed with the engine
  filters; the RAW source is remembered, so a filter that empties the view keeps the item
  type resolvable (the condition dialog falls back to it) and the filter lifts cleanly.
- Header menu gained a **condition entry** (under the sorting commands) opening a modal
  `ConditionBuilder` over the item type — OK applies the tree through
  `ConditionEvaluator`, Clear removes the filter, Cancel keeps it.
- `PivotGrid.Condition`: a condition tree filtering the SOURCE rows before bucketing
  (composed with `FieldFilter`); null disables.
- Demo page "Conditions" (builder + text tab + Apply); docs ×3. Tests: 4 STA — the
  predicate path (combined with engine filters, lifting), the dialog OK/Clear/Cancel
  flows (via a non-modal test hook; ShowDialog blocks an STA test), and the pivot bridge
  (condition filters rows; totals follow; null restores).


### Added — condition editor stage B: the ConditionBuilder control

- `ConditionBuilder`: visual editing of condition trees — recursive And (all)/Or (any)
  groups, per-row field + operator combos (operators filtered by the field type) and
  typed value editors (TextBox/CheckBox/DatePicker/enum combo; `between` gets two,
  `in` a comma list); add condition/group and remove buttons; localized EN/RU/ZH.
- Text tab: edits the `ConditionParser` language; parse errors report their position
  (`ErrorText`) and keep the previous tree; valid text replaces it. Live `PreviewText`
  and `ConditionChanged` on every edit. Values parse through the shared clipboard
  converter (culture-aware), empty text means null.
- Hardened against WPF re-entrancy: row refresh guards the operator-combo rebuild and
  the mode radio buttons no-op when the mode is already set.
- 11 STA tests (auto group, add/remove condition/group, typed editors per field kind,
  between dual editors, operator set switch on field change, And/Or switch, text-mode
  error keeps tree, valid text replaces tree, preview). Stage C (grid/pivot
  integration) is next.


### Added — condition expression editor, stage A (UI-free core)

- `ConditionGroup`/`ConditionExpression`: a filter tree with nested And/Or groups;
  `ConditionSchema` (+ `FromType` reflection over booleans/enums/dates/numbers/strings,
  `[Display]` names, enum suggestions) describes the filterable fields.
- `ConditionEvaluator.Matches/MatchesAll/Where`: evaluation DELEGATES to
  `GridFilterDescription.Matches` — the exact semantics the grid view uses, so a condition
  tree and the grid can never disagree. Empty groups: And=true, Or=false.
- `ConditionParser.Parse/Format`: DevExpress-style text language with full round-trip —
  `[Field] Op value` (all 16 operators; Between takes a comma pair, In a comma list),
  `And` binds tighter than `Or`, parentheses nest, literals: 'strings' ('' escape),
  numbers (int→long→decimal), true/false/null, `#yyyy-MM-dd#` dates; `ConditionParseException`
  carries the error position for editor underlining. Zero new dependencies.
- 21 Core tests (schema, evaluator incl. And/Or discrimination, precedence, round-trips,
  literals, 8 error cases); And-semantics injection-validated. Stage B (the control) is next.


## [0.3.0] — 2026-11-08

The forum-driven milestone: PropertyGrid TypeConverters/commit modes, TreeList per-level summaries, AutoComplete editor, Wizard, and the flagship Pivot Grid (engine → control → drill-down/filters/CSV). Plus reliability fixes across PropertyGrid.

### Added — pivot stage 3: drill-down, dimension filters, CSV export

- **Drill-down**: `PivotEngine` optionally keeps per-intersection source buckets
  (`includeSourceRows`); `PivotResult.SourceRows[row][column]` powers
  `PivotGrid.GetDrillDownRows(r, c)`, and double-clicking a data cell raises
  `DrillDownRequested` (Row/Column/SourceRows/Aggregates — open the rows in a details
  grid; the grand-total row does not drill).
- **Dimension filters**: `PivotEngine.Compute(..., fieldFilter)` and the
  `PivotGrid.FieldFilter` DP — `Func<fieldName, value>` applied to every row/column field
  before bucketing; totals aggregate the INCLUDED rows only (a filtered grand total over
  unfiltered rows was caught by the tests); changing the filter recomputes.
- **CSV**: `PivotExporter.ToCsv(result, culture?, rowFieldNames?)` — culture list
  separator, quoting like the grid exporter, grand-total row when totals are present.
- Tests: 5 Core (filter/totals consistency, null filter, source buckets, CSV layout,
  ru-RU separator + empty cells) + 3 STA (filter recompute, drill-down rows, event args).
  Full pivot suite: 15 Core + 8 STA. Local pixel tests hit the disconnected-RDP empty
  render (environment); CI verifies.


### Added — PivotGrid control (stage 2)

- `PivotGrid : GridControl`: renders the `PivotEngine` result — one leading column per
  row field, one star data column per column-field combination (caption `A / B · Sum`
  with several measures), a localized Total column and a grand-total row
  (`IncludeTotals`). Themes, headers, sorting and virtualization are inherited from the
  grid; changing the field/measure collections or the source recomputes and rebuilds
  immediately (`Result` exposes the last PivotResult).
- `PivotRowItem` (Values/Cells/Totals/IsTotal) is the rendered row; `PivotTextColumn`
  binds cells through arbitrary paths (`Cells[2]`, `Values[0].Caption`) —
  `GridColumnBase.CreateCellBinding` became `protected internal virtual` for that.
- Demo page (sales by region x product); docs ×3 gained the control section; 5 STA tests
  (columns/rows/totals, path-bound display elements, multi-measure captions, no-totals
  mode, field-change recompute) — recompute wiring validated by injection. 188/188.


### Added — pivot engine (stage 1: headless)

- `PivotEngine.Compute(items, rowFields, columnFields, measures, includeTotals)`:
  groups any IEnumerable by row/column field values and aggregates every intersection
  through the shared footer calculator (Sum/Min/Max/Avg/Count; aggregates round back to
  the source-like type). UI-free — Core-tested without STA.
- `PivotMeasure` (field + function + caption; several per cell), `PivotAxisValue`
  (value + culture caption), `PivotResult` (sorted `Rows`/`Columns` with composite keys,
  `Cells[row][column][measure]`, `RowTotals`/`ColumnTotals`/`GrandTotals`).
- Semantics: null field values form their own group; empty intersections aggregate to
  null (Count to 0); axis values sort ascending with nulls first; totals optional.
- 10 Core tests (grouping/aggregation, totals, all functions, composite keys, null
  groups, empty intersections, no-totals mode, empty source, measure validation,
  axis-value equality) — bucket aggregation validated by injection. The rendering
  PivotGrid control is stage 2.


### Added — Wizard control

- `Wizard` + `WizardPage`: ordered pages with Back/Next/Finish/Cancel (localized EN/RU/ZH
  captions; Next becomes Finish on the last page). `CurrentPageIndex` coerces into range;
  `CanGoBack`/`CanGoNext`/`CanFinish` reflect the state.
- Page validation: `WizardPage.CanLeave` (bindable) disables forward navigation — Back is
  always allowed.
- Events: `PageChanging` (cancelable; a canceled move restores the index synchronously),
  `PageChanged`, `Finished` (Next on the last page), `Cancelled`.
- Template parts `PART_BackButton/NextButton/CancelButton` (commands refresh on state
  changes); custom templates just provide the three buttons.
- Demo page (blocked first page until a checkbox, live status line); docs ×3; 7 STA tests
  (navigation + button states, finish flow, CanLeave gate, cancelable changing, events,
  coercion), navigation injection-validated. 183/183.


### Added — AutoComplete editor + GridAutoCompleteColumn

- `Editors.AutoComplete`: text input with a suggestion popup — any IEnumerable source
  (strings or objects via `ItemTextPath`), culture-invariant contains matching or a custom
  `ItemFilter`, `MinimumPrefixLength`/`MaxSuggestions` gates, ArrowUp/Down + Enter/Tab/Esc
  and click handling, `SuggestionAccepted` event, two-way `Text`, `SelectedItem`.
  The matching logic is UI-free (`AutoCompleteFilter`, Core-tested).
- `GridAutoCompleteColumn`: grid column editing through the AutoComplete editor (display
  element identical to text columns; editing commits via the Text property).
- Demo: name suggestions on the Column types page; docs ×3; tests: 6 Core (filter) +
  6 STA (popup open/close, Enter accepts incl. ArrowDown navigation, Esc, prefix gate,
  column wiring). Control suite 171/171.


### Added — TreeListView per-level summaries

- `TreeListView.TreeSummaryItems` (`GridTreeSummaryItem`): aggregates next to every node
  row with children — Sum/Min/Max/Avg/Count through the shared footer calculator.
  `Mode` selects subtree (all descendants, resolved through the lazy providers — collapsed
  nodes included) vs direct children; `Level` restricts rows; the node itself never counts.
  Values are computed on the FULL structure (expansion-independent), cached per node, and
  drawn right-aligned in the row (OnRender, italic); collection changes repaint rows.
- Demo: org-tree page sums Headcount per unit; docs ×3; 6 STA tests (subtree/children/
  levels/expansion-independence/invalidation/all-functions), lazy resolution validated by
  bug injection. Control suite 170/170.


### Added/Fixed — PropertyGrid: TypeConverters, commit modes, reliability pass

- **TypeConverter support**: properties with a registered string-convertible converter
  (Guid, CultureInfo, custom structs) display via `ConvertToString(culture)` and parse
  input via `ConvertFromString(culture)` — previously read-only type names. Editor-kind
  resolution computes the converter in place (constructing a PropertyItem there recursed
  through its own ctor — StackOverflow).
- `PropertyGrid.CommitMode` (`OnCommit` default: Enter/focus-loss, what the editors
  already did — now explicit + documented; `Immediate`: per keystroke). **Esc** cancels a
  pending text edit and restores the value.
- **Two latent bugs found by the new tests**: expandable rows double-parented their grid
  (logical-tree exception); INPC refresh searched editors through the VISUAL tree, which
  misses not-yet-rendered/collapsed rows — now a logical walk.
- Coverage 4 → 14 tests (attributes, search, null display, enum commit, single
  ValueChanged per commit, INPC refresh, Guid roundtrip, commit timing, Esc). Immediate
  mode and converter parsing validated by bug injection. Control suite 164/164.


## [0.2.10] — 2026-11-07

API reference on the docs site, exporter header fix (#15), UIA end-to-end tests + funnel accessibility fix.

### Added — UIA-driven end-to-end tests (and a funnel a11y fix)

- `MousePathsUiTests`: real-application flows through UIA patterns only (Invoke/Toggle/
  Select — no raw SendInput mouse/keyboard, which disconnected RDP sessions deny):
  the funnel filter popup end-to-end (open → uncheck a value → OK → the excluded rows
  vanish from the UIA tree), the cell-selection toggle (live counter + row selection
  never leaking into SelectedCells), and Table.ColumnHeaders exposing header names.
- Navigation matches nav items by their caption Text child (the ListItem name is the
  view-model type); WPF filter popups live in a top-level `Popup` HWND — searched from
  the desktop; assertions are data-based (row-name composition) because GridPattern
  RowCount reflects the virtualized viewport, not the data size.
- **A11y fix found by these tests**: the header funnel `ToggleButton` opened the filter
  menu only on `Click` — the UIA Toggle pattern flips `IsChecked` without raising Click,
  so assistive tech/keyboards could not open the menu. It now opens on `Checked` too
  (and resets the state before opening).
- Raw-input paths (header drag, typing) stay covered by the STA suites. Local pixel
  tests went empty (user RDP session disconnected) — CI is the verification source.


### Fixed — #15: element headers export as type names

- `GridExporter.ToCsv`/`ToHtml` wrote headers set to ELEMENTS (e.g. `TextBlock` — the
  standard trick for header tooltips) as `System.Windows.Controls.TextBlock`. All header
  paths now unwrap elements through the shared `GridColumnBase.HeaderText` extractor —
  including two more sites of the same family found by audit: BestFit's header width
  measure and the group-panel/group-caption fallbacks. Regression-tested (fails with the
  old conversion, verified by injection).


### Added — API reference on the docs site

- The documentation site now includes an auto-generated API reference (97 types: Grid,
  TreeList, PropertyGrid, Editors, Docking) built from the library's XML doc comments.
- `apigen.docfx.json` at the repo root extracts the metadata (docfx globs cannot escape
  the config directory, hence the root placement); `docs/docfx.json` consumes
  `api/**/*.yml`. Each language TOC gained an "API Reference" entry.
- The docs workflow builds the Release library and regenerates the metadata on every
  change under `docs/` or `src/VCWpfControls/` and no longer tolerates build failures
  (`continue-on-error` removed). Local: `dotnet build src/VCWpfControls -c Release`,
  `docfx metadata apigen.docfx.json`, `docfx docs/docfx.json`. Site builds with
  0 warnings; `docs/api/` is generated (gitignored).


## [0.2.9] — 2026-11-07

Docking auto-hide (edge tabs + hover flyout) + clipboard-write retry fix.

### Added — docking auto-hide

- `DockPane.IsAutoHidden`: the pane collapses to a thin edge tab (rotated text on
  left/right); hovering ~250 ms or clicking flies it out as an OVERLAY (the layout is not
  pushed aside); leaving ~400 ms collapses it back; the pin button in the flyout header
  docks it into its zone again. Center panes ignore auto-hide. Auto-hide wins over
  floating (the window closes, the pane pins to its zone).
- `AutoHiddenLeftPanes`/`Top`/`Right`/`Bottom` collections expose the collapsed panes;
  `OpenAutoHideFlyout`/`CloseAutoHideFlyout` drive the flyout programmatically;
  `IsAutoHideFlyoutOpen`/`FlyoutPane` reflect its state.
- `SaveLayout`/`LoadLayout` round-trip the flag (`ah` attribute).
- Fixed a clipboard flake in the test suite: `CopyToClipboard` caught only
  ExternalException while contention raises COMException 0x800401D0 — writes now retry
  like reads, and clipboard-using test classes are serialized into one xunit collection
  (three consecutive full runs green).


## [0.2.8] — 2026-11-07

Header menu extensions (Filter..., Column Chooser, Reset layout) + numeric/date filter ranges.

### Added — filter ranges

- Numeric and date columns get **From/To** boxes in the column filter menu (above the
  value list): both bounds apply a `Between` filter, one bound applies `>=` / `<=`.
  Culture-aware parsing (reuses the clipboard converter); a parsed range takes precedence
  over the check list; reopening the menu preselects the active range. The engine already
  supported the operators — this is pure UI. String/bool columns show no boxes.
- Localized EN/RU/ZH (From/To); docs ×3; 5 STA tests (range priority validated by bug
  injection).


### Added — header menu extensions

- **Filter...** entry in the header context menu — opens the column's value-list filter
  menu (enabled when `CanUserFilter` is on).
- **Column chooser...** dialog (`OpenColumnChooser()`): visibility checkboxes in the
  current column order plus Move up/Move down reordering; reachable from the Columns
  submenu.
- **Reset layout** (`ResetLayout()`): restores the layout captured once after column
  generation settles — the column order, every width, visibility and the frozen column
  count.
- Localized EN/RU/ZH (7 new strings); docs ×3 updated.


## [0.2.7] — 2026-11-07

Cell selection (`SelectionUnit=CellOrRow`): rectangular ranges, bounding-box TSV copy.

### Added — cell selection (SelectedCells)

- `GridControl.SelectionUnit` (`Row` default / `CellOrRow`): clicks select cells; Shift+click
  selects the rectangle to the anchor, Ctrl+click toggles a cell, Ctrl+Shift+click adds a
  rectangle, Shift+arrows extend from the anchor, `SelectAll` selects every cell.
- `SelectedCells` (view order), `SelectCellRange`/`AddCellRange`/`UnselectAllCells`,
  `IsCellSelected`, `CellSelectionChanged`; selected spans painted with the theme
  selection background (row panels' OnRender, under the cell content).
- Ranges are stored item-based and survive sorting/filtering (always covering both corner
  cells); ranges of removed rows are pruned with the row selection.
- `Ctrl+C` in cell mode copies the bounding box of the ranges as TSV with empty holes
  (Excel semantics) — pairs with the v0.2.6 clipboard paste.
- Demo: Selection page toggle with a live selected-cells counter; docs ×3.


## [0.2.6] — 2026-11-05

Add-row (`CanUserAddRows`) + clipboard paste, column-frame alignment fixes, narrow-viewport floor, TreeListView indent.

### Added — add-row and clipboard paste

- `GridControl.CanUserAddRows` — an empty add-row placeholder at the end of the view
  (Excel/DataGrid style). Editing a cell in it raises `AddingNewItem` (supply or cancel),
  falls back to `NewItemFactory` or a parameterless instance of the item type, adds the
  item to a writable `IList` source and continues the edit in the new row; Esc on that
  first edit removes the item again. The placeholder lives in a new `GridItemsView`
  wrapper around the engine view — inside the engine itself it would desynchronize the
  incremental index bookkeeping (ListCollectionView cross-checks).
- `GridControl.PasteFromClipboard()` / **Ctrl+V** — pastes TSV clipboard text starting at
  the current cell: pasted columns align with visual columns (read-only cells dropped, not
  shifted), culture-aware conversion to property types (UI-free `GridClipboard` parser,
  unit-tested), extra rows/columns dropped, `PastingFromClipboard` cancelable event.
- Demo: the Editing page gained an add-row toggle (on by default) and a paste button;
  docs ×3 updated.

### Fixed — TreeListView

- The node text of the first column rendered straight under the expander toggle and the node
  check box (they draw on top of the cells panel, and the indent was `level*16` only — no
  space reserved for them; level-0 rows got no indent at all). The indent now clears the
  toggle (`16 + gap`) and the check box (`+16 + gap` when `ShowNodeCheckBoxes`) — the check
  box no longer climbs onto the node text. Regression-tested per level via element
  positions (fails with the old indent).

### Fixed — narrow viewport

- In a viewport too narrow for the columns, star columns collapsed into ~10px slivers (the
  internal star floor was the only limit). `GridColumnBase.MinWidth` now defaults to **20**
  (DataGrid convention): every column keeps a readable minimum and the horizontal scrollbar
  takes the overflow. Explicit `MinWidth`/`Width` values are unaffected (your own `MinWidth`
  still wins; an explicit `Width` below 20 is clamped up, exactly like the built-in DataGrid).

### Fixed — cell columns now truly align with headers (root cause of "values climb into the neighbor column")

- The row template's `PART_Cells` carried `Margin="8,0,8,0"` while the headers presenter has
  no margin: EVERY cell column sat 8px right of its header — with content-sized Auto columns
  each value ended past the next column's border. The margin is gone; cell padding now comes
  from the generated display elements (`8,0,6,0`; right-aligned numerics `6,0,8,0`) and the
  editing text boxes match, so text no longer jumps when editing starts.
- Every cell (and header) element is hard-clipped to its own slot — no content can render
  into a neighboring column whatever its template measures (unbounded panels, explicit
  widths). The TreeListView indent keeps its deliberate overflow.
- `GridCellAutomationPeer.GetBoundingRectangleCore` mixed physical screen pixels with DIP
  slot coordinates — cell bounds were wrong at any DPI above 100% (and took the slot width
  unscaled). Now derived from the realized cell element via `PointToScreen`, with a
  DPI-scaled fallback.
- Regression tests: cells-panel/headers-presenter origin equality (fails with the old
  8px margin), per-cell clip presence, and a pixel check that the separator margin zone
  stays clean.

### Fixed — frozen-zone clipping

- With `FrozenColumnCount > 0` and horizontal scrolling, scrollable cells (and headers, and
  the current-cell focus border) rendered on top of the frozen columns: both panels are a
  single clip region, so content shifted by the offset slid under the frozen zone. Scrollable
  children are now clipped to the part of their slot right of the frozen boundary (and to
  their own right edge, so text cannot bleed into the next column either). Pixel regression
  tests render a scrolled frozen grid and assert no dark pixels inside the frozen territory
  (verified to fail with the clip disabled).

## [0.2.5] — 2026-11-05

Column separators + deterministic async pipeline hardening.

### Added — column separators

- `GridControl.ShowColumnSeparators` — vertical lines between the columns in every row
  (off by default); `ColumnSeparatorBrush` overrides the color (defaults to `GridLinesBrush`);
  respects frozen columns and horizontal scrolling; demo toggle on the Basic page.
- Demo toolbars now use MahApps.Metro.IconPacks.Material (MIT) instead of text/emoji buttons.

### Fixed

- Async pipeline: the computed view is applied through the grid's `Dispatcher` explicitly
  (`ComputeAsync` + `ApplyView` split) — no more reliance on an ambient
  `SynchronizationContext`, which test hosts don't install.
- Demo: the column-separator checkbox targeted the restructured page panel instead of the
  grid, so toggling did nothing.

- `GridControl.ShowColumnSeparators` — vertical lines between the columns in every row
  (off by default); `ColumnSeparatorBrush` overrides the color (defaults to `GridLinesBrush`);
  respects frozen columns and horizontal scrolling; demo toggle on the Basic page.

### Fixed — separator alignment

- Separator lines sat ~8px right of the header column borders: the cells panel template
  margin (`8,0,8,0`) was not discounted when converting slot boundaries to panel-local
  coordinates, and the 1px pen was centered on the boundary instead of occupying the same
  pixel column as the header's inside right border. Lines now compensate the panel inset
  and center at `boundary − 0.5` — pixel-identical to the header borders, verified by a
  96-DPI offscreen-render regression test (fails with the old formula, passes with the fix).
- Separators stayed at the old column boundaries after moving a header (and would lag on
  resize and horizontal scrolling): reordering goes through `InvalidateLayout`, which only
  invalidated the row panels' measure — `OnRender` output is cached until `InvalidateVisual`,
  and the panel's `RenderSize` does not change. `InvalidateLayout` now invalidates the panels'
  visuals; the scroll path invalidates visuals when separators are on (arrange otherwise).
  Regression-tested by reordering via the drag-drop code path and asserting every line
  coincides with a header border.

## [0.2.4] — 2026-11-04

Issues round 4 (#11–#14) + deterministic async pipeline.

### Fixed — issues round 4 (#11–#14)

- **#13 (crash)**: horizontal scrolling crashed the app — `SetCurrentValue` was used on the
  read-only `HorizontalOffset` DP; now set through its `DependencyPropertyKey`.
- **#12 (crash)**: `StringFormat="{}{0:N0}"` (the documented XAML form) crashed
  `FormatCellText` (UIA cell names, BestFit, clipboard): the XAML `{}` escape is stripped,
  already-composite formats pass through, bare patterns get wrapped — all three forms tested.
- **#14**: after a user resize of star columns the extent updates and the horizontal scrollbar
  appears; star columns now clamp to their own `MinWidth` (not the internal 10px floor) when
  the viewport shrinks, overflowing into the scrollbar instead of collapsing.
- **#11**: template cells expose the whole visual subtree to UIA with hoisting — peerless
  panels are skipped and their descendants (TextBlocks, ItemsControl items) are lifted,
  so nested bars/lists in `CellTemplate` are readable by screen readers and UIA tests.

## [0.2.3] — 2026-11-04

Issues rounds 2–3 (#6–#10), async-pipeline race fix, review polish.

### Fixed — async apply marshaled via the grid Dispatcher

- The async pipeline no longer relies on the ambient `SynchronizationContext` (which test
  hosts may not install as the dispatcher context — the apply then ran on a threadpool
  thread and WPF CollectionView rejected the cross-thread change). The engine exposes
  `ComputeAsync`/`ApplyView`, and `GridControl` posts the apply onto its own `Dispatcher`
  explicitly — deterministic on any host.

- `RefreshAsync` now marshals the view apply back to the SynchronizationContext captured at
  call time (the dispatcher thread in apps): the previous `ConfigureAwait(true)` relied on the
  ambient context, which is not always the dispatcher context under test hosts — the apply
  then ran on a threadpool thread and WPF CollectionView rejected the cross-thread change
  (`NotSupportedException`, swallowed by the fire-and-forget, view never updated).
  The pipeline error is no longer swallowed (`LastAsyncRefreshError` + Trace); the stale-drop
  engine test is deterministic via a gated synchronization context.

### Fixed — async pipeline race (earlier note, superseded)

- `UseAsyncRefresh` rebuilds are now serialized into a single in-flight pipeline with
  trailing-edge coalescing: rapid settings changes (e.g. `SortBy` raising Clear+Add) no
  longer run concurrent `RefreshAsync` loops whose interleaved view Resets crashed the
  virtualizing panel with stale indexes (`ArgumentOutOfRangeException` in
  `VirtualizingStackPanel.MeasureOverride`, seen once on a CI runner); the final view could
  also end up built from a stale snapshot depending on completion order.

### Fixed — issues round 3 (#9–#10)

Issues round 3: current-cell border cleanup, header text extraction shared across UI surfaces.

- **#9 (bug)**: the current-cell focus border stayed visible on the old row when
  the current cell moved to another row (borders accumulated across rows).
  `GridRow.IsCurrent` now invalidates its cells panel arrange, so the border is
  refreshed for both the old and the new row on any path that changes the flag.
- **#10 (bug)**: the column chooser of the header context menu labeled columns
  with element headers (e.g. `TextBlock`) as `System.Windows.Controls.TextBlock`.
  Header text extraction (string as-is; `TextBlock`/`AccessText`/`ContentControl`
  unwrap to their text) is now a shared `GridColumnBase.HeaderText` helper used
  by the header automation peer, the chooser menu, the cell peer's help text and
  clipboard header export.

## [0.2.2] — 2026-11-03

Issues round 2 (#6–#8) + review polish.

### Added

- `GridColumnBase.EditingElementStyle` — style for generated editing elements (matches the
  DataGrid naming; `ElementStyle` covers display elements).

### Fixed — issues round 2

### Fixed — issues round 2

- **#8 (bug)**: `GridColumnBase.ElementStyle` is now applied to generated cell
  elements (previously the DP was declared but never assigned, so e.g. a check
  box column could not be styled from the column). Changing `ElementStyle` at
  runtime re-styles already generated (cached) cells; setting it to null
  reverts to the default style.
- **#7 (accessibility)**: UIA names — group rows now expose the group caption
  (key + item count, respecting `HeaderStringFormat`) as their UIA `Name`
  instead of an empty string; column headers with `TextBlock`/`ContentControl`
  content unwrap to their text instead of the type name (`System.Windows.Controls.TextBlock`).
- **#6 (accessibility)**: `GridTemplateColumn` cells expose their
  `CellTemplate` content (buttons, links, custom controls) as UIA children of
  the cell peer, restoring the 0.2.0 behavior where interactive template
  content was reachable by UIA clients and screen readers (regression from
  the 0.2.1 cell-level peers). Covered by regression tests (template column
  with a named button → child peer with Invoke).

### Changed — review polish

- `ElementStyle` live change no longer triggers a redundant layout invalidation
  (direct re-style of cached cells only).

## [0.2.1] — 2026-11-03

Community issues round (#1–#5) + UIA cell-level peers.

### Added — UIA cell-level peers (issue #1 follow-up)

- `GridCellAutomationPeer`: `GridPattern.GetItem(row, column)` now returns the CELL DataItem
  (name = formatted value with `StringFormat`/`NullText` honored) instead of the row container;
  cells appear as children of the row DataItem, enabling exact per-column search from UIA
  clients; covered by FlaUI tests (cell names differ per column, contained in the row name).

### Fixed — issues round 1

- **#5 (bug)**: incremental Add/Remove/Replace in an `ObservableCollection` with an active
  grouping now rebuilds the view (group headers and counters cannot be patched incrementally);
  previously the view stayed flat until a manual refresh. Without grouping, adds remain
  incremental.
- **#1 (bug)**: UI Automation — `GridRow` and `GridColumnHeader` now have automation peers:
  rows are DataItems with `SelectionItem` support (select from UIA clients without input
  synthesis) and names built from visible cell values; headers expose their text and Invoke
  (sort cycling). `GridPattern.GetItem`, `TablePattern.ColumnHeaders` and
  `SelectionProvider.GetSelection` now return real elements. Covered by FlaUI UIA tests.
- **#4 (docs)**: fixed a broken callout in the RU sorting/filtering/grouping page.

### Added — issues round 1

- **#2**: `GridColumnBase.NullText` — marker (e.g. "—") shown instead of null values via the
  binding's `TargetNullValue` (text and numeric columns).
- **#3**: `GridGroupDescription.HeaderStringFormat` — custom group captions:
  `{0}` key, `{1}` count, `{2}` column header; localized default preserved.

### Added — TreeListView node check boxes

- `ShowNodeCheckBoxes` (tri-state): checking cascades to descendants (path mode loads collapsed
  subtrees; lazy mode records the node itself without loading), ancestors derive the
  indeterminate state from mixed children; API `IsNodeChecked`/`SetNodeChecked`/`CheckedItems`
  (all checked items, collapsed included) + routed `NodeCheckChanged` event.

## [0.2.0] — 2026-11-03

Post-v0.1.0 iterations: bug fixes, column content fit, header context menu, UX pass, sort performance.

### Changed — sort performance

- **Sort allocations −80%** (Sort_100k: 70.5 MB → 14.0 MB, mean 148 → 128 ms): the dominant
  allocator was `StringComparer.Create(culture)` built per string comparison in
  `GridValueCompare` (replaced with the allocation-free `string.Compare` overload;
  culture-aware ordering preserved); the sort itself is now an index-based stable sort
  (keys materialized once per level, index tie-breaker) instead of an LINQ
  `OrderBy`/`ThenBy` chain. Behavior is unchanged (multi-column order, stability on ties,
  nulls, culture) — covered by new 50k-row stress tests. FullPipeline_100k: 5.5 MB → 3.3 MB.

### Fixed

- Reported blank headers/... cells on the Editing demo page were a stale executable:
  verified structurally (STA model replica) and end-to-end (FlaUI dump of the Release build
  shows headers and values); added permanent content regressions to the FlaUI smoke
  (Basic + Editing pages must render header names and data values).
- Demo now pins the UI culture to en-US so library strings match the English demo texts
  (remove one line in App.xaml.cs to let the library follow the OS language).

### Added — UX pass (Fluent)

- **UX pass (Fluent-inspired)**: fixed the Dark theme showing dark text on dark surface —
  new `GridResources.TextBrushKey` carries the data foreground and switches with the theme
  (all controls re-bound, hardcoded colors removed); body typography 14 px; headers SemiBold
  with 32 px touch targets and hover/pressed states; localized empty state ("No data") shown
  when the view has no rows; `docs/ux-checklist.md` records the library UX standard.
  Note: RDP sessions return black frames on screen capture — verified structurally instead.

### Added — header context menu

- **Header context menu** (right-click, localized EN/RU/ZH): sort ascending/descending with
  state marks, clear sorting, fit column / fit all columns, group-by toggle, freeze-up-to-column
  toggle, hide column (guarded for the last visible column) and a column-visibility check-list
  submenu; replaceable via `ContextMenuOpening`.

### Added — column content fit

- **Column content fit**: auto-generated columns now default to `Width="Auto"` (content-based;
  horizontal scrollbar when content exceeds the viewport) instead of equal star shares;
  `BestFitColumn`/`BestFitAllColumns` measure the current view exactly (row sampling, header
  included); double-clicking a column splitter best-fits the column; the horizontal scrollbar
  now refreshes on every layout pass.

### Added — docking drag-to-redock

- **Docking drag-to-redock**: dragging a pane tab highlights the drop zone (quarter edges +
  center) via a theme-aware adorner; dropping moves the pane into that zone.

### Added — TreeListView lazy loading

- **TreeListView lazy loading**: `ChildrenProvider` (lazy children source taking precedence over
  `ChildMemberPath`), `HasChildrenPredicate` (expander visibility without loading), children
  cached across rebuilds, live provider collections invalidate the cache.

### Added — tree filtering and docking floating windows

- **TreeListView filtering**: `FilterPredicate` — a node is visible when it or any descendant
  matches; ancestors of matches are temporarily expanded, manual expansion state restored on clear.
- **Docking floating windows**: `FloatPane`/`DockPaneBack`, floating windows with cascade
  positioning above the app window, dock-back on window close; floating state and window
  bounds included in the persisted layout.

### Added (stage 3)

- **Docking** (`VCWpfControls.Docking`): `DockingManager` with five zones (left/top/right/
  bottom with live splitters, tabbed center), `DockPane` (zone switching, closable/hidable,
  `DockWidth`/`DockHeight`, bubbling `Closed`), `ActivePane` two-way, and XML layout
  persistence (`SaveLayout`/`LoadLayout` via the UI-free `DockLayoutSerializer`).
- **Editors** (`VCWpfControls.Editors`): `MaskedTextBox` (mask engine with required/optional
  digit/letter/any slots, literals, prompt char, paste validation, value with or without
  literals) and `NumericUpDown` (bounded decimal value, repeat buttons, arrows/PageUp/PageDown,
  mouse wheel, culture-aware parsing, format string/decimal places, ValueChanged event).

### Added (stage 2)

- **TreeListView** (`VCWpfControls.TreeList`): hierarchy with columns on top of GridControl
  (columns, virtualization, selection, editing, row details, themes); roots from `ItemsSource`,
  children from `ChildMemberPath`; expand/collapse (toggle, `ToggleNode`/`ExpandAll`/`CollapseAll`,
  state survives rebuilds), per-level sibling sorting, live updates via ObservableCollections.
- **PropertyGrid** control (`VCWpfControls.PropertyGrid`): typed editors (text, multi-line
  text, check box, enum combo, numeric, date, read-only), attribute-driven metadata
  (`[Display]`/`[Category]`/`[DisplayName]`/`[ReadOnly]`/`[Browsable]`), category expanders,
  search box, expandable nested objects, live refresh via `INotifyPropertyChanged`,
  `PropertyValueChanged` event; localized (EN/RU/ZH).
- **GridControl row details**: `RowDetailsTemplate` + `RowDetailsVisibilityMode`
  (`Collapsed`/`VisibleWhenSelected`/`Visible`) — stage 1 complete.

## [0.1.0] — 2026-11-02 (stage 1–3)

### Added

**Infrastructure**
- Project skeleton: solution, library (`net6.0-windows`/`net8.0-windows`), demo app,
  unit / control-STA / FlaUI UI test projects, BenchmarkDotNet project, CI pipeline
  (build + tests + coverage + pack), docs workflow, release workflow.
- MIT license, README in English, Russian and Chinese; DocFX documentation (EN/RU/ZH);
  CONTRIBUTING, SECURITY, ROADMAP, issue/PR templates.

**GridControl — stage 1.1 (core)**
- Data binding to any `IEnumerable` incl. `ObservableCollection` live updates.
- Auto-generated columns (reflection, `[Display]`/`[ReadOnly]`/`[Browsable]`) and manual columns:
  Text, Numeric, CheckBox, ComboBox, Date, Template.
- Column widths: absolute / star / auto (content), resize, drag reorder, hide, freeze
  (`FrozenColumnCount`).
- UI virtualization with container recycling; horizontal scrolling with frozen columns.
- Sorting: single/multi-column (Shift+click), indicators, custom comparers, API
  (`SortBy`/`AddSortLevel`/`ClearSorting`), routed `Sorting`/`Sorted` events.
- Selection: `SingleRow`/`Extended`, Ctrl/Shift, `SelectItem`/`SelectRange`/`SelectAll`,
  two-way `SelectedItem`/`CurrentItem`.
- Editing: F2/Enter/Esc, double-click, per-column read-only, validation via
  `IDataErrorInfo`/`INotifyDataErrorInfo` (invalid values keep the cell in edit mode),
  `CellEditStarting`/`CellEditEnding`/`CellEditEnded` routed events, `GridCommands`.
- Keyboard navigation (arrows/PgUp/PgDn/Home/End/Ctrl+Home/End), clipboard copy (Ctrl+C),
  row deletion (Delete) for `IList` sources.

**GridControl — stage 1.2 (analytics)**
- Grouping: `GroupDescriptions`, group rows with expand/collapse (state survives refresh),
  localization-aware group captions.
- Filter row: `ShowFilterRow="True"` — contains for text columns, typed equality otherwise;
  programmatic `FilterDescriptions` (Equals/NotEquals/Contains/StartsWith/EndsWith/
  GreaterThan/LessThan/Between/In/NotIn/IsNull/IsNotNull/Custom).
- Footer summaries: `SummaryItems` (`Sum`/`Min`/`Max`/`Avg`/`Count`) with format strings,
  recomputed on every view change.

**GridControl — stage 1.3 (completion)**
- Export: CSV (culture-aware separator, quoting, BOM), Excel `.xlsx` (typed cells, frozen
  header, auto width) and HTML (styled, escaped); to strings, files or `XLWorkbook`.
- Theming: Light (default) and Dark themes, `GridThemeManager.Apply`, all brushes exposed
  as `ComponentResourceKey` resources for custom themes.
- Built-in localization: English, Russian, Chinese (`Strings.*.resx`, extendable).
- Accessibility: UI Automation peer with Grid/Table/Selection patterns.

### Added (stage 1.2.x)

- **Incremental collection updates**: single-item `Add`/`Remove`/`Replace` in an
  `ObservableCollection` no longer rebuild the view — rows are inserted at the
  binary-searched sorted position (or skipped by active filters); grouped views still
  rebuild. Selection, current cell and summaries stay in sync automatically.
- **Background refresh**: `UseAsyncRefresh="True"` computes filter/sort/group on the thread
  pool and applies the result on the UI thread; stale results are dropped and recomputed.
- **Group panel with drag-to-group**: `ShowGroupPanel` (on by default) — drop a column
  header to group by it (`CanUserGroupColumns`), removable chips per grouping level.
- **Column filter menu**: funnel button in every header (`CanUserFilter`) opening a
  localized value-list menu (search, check list, select all, clear).
- Filter row input is debounced (300 ms, configurable per presenter).

### Known limitations (next releases)
- Docking: auto-hide and nested splitter groups.
