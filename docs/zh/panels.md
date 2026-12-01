# 面板：CollapsiblePanel 与分隔条

## CollapsiblePanel

带始终可见标题和折叠箭头的卡片：内容收起后标题仍在 —— 停靠工具窗口的形态
（不同于作为内联列表区块的 `Expander`）。

```xml
<panels:CollapsiblePanel xmlns:panels="clr-namespace:VCWpfControls.Panels;assembly=VCWpfControls"
                         Header="员工列表">
    <grid:GridControl ItemsSource="{Binding Employees}" AutoGenerateColumns="True" />
</panels:CollapsiblePanel>
```

- `Header` —— 始终可见的标题条（文本或元素；同时也是自动化名称）；
- `IsCollapsed` —— 双向：可绑定以持久化状态；每次翻转后触发 `CollapsedStateChanged`；
- 键盘：聚焦标题后 `Space`/`Enter` 切换；
- 无障碍：ExpandCollapse 模式（屏幕阅读器和 FlaUI 可 `Collapse()`/`Expand()`），
  标题文本即播报名称，并遵循控件的 automation id。

## 主题化 GridSplitter

原生 `GridSplitter` 在每套调色板中获得隐式主题样式：6px 透明轨道加三点抓手；
悬停和键盘聚焦时抓手以强调色点亮。支持两个方向；默认开启 `ShowsPreview`。

```xml
<Grid>
    <Grid.ColumnDefinitions>
        <ColumnDefinition Width="1.6*" MinWidth="280" />
        <ColumnDefinition Width="Auto" />
        <ColumnDefinition Width="*" MinWidth="240" />
    </Grid.ColumnDefinitions>

    <panels:CollapsiblePanel Grid.Column="0" Header="员工列表">…</panels:CollapsiblePanel>
    <GridSplitter Grid.Column="1" Width="6" AutomationProperties.Name="调整列表宽度" />
    <!-- 右侧面板 -->
</Grid>
```

为每个分隔条设置 `AutomationProperties.Name`（对键盘用户而言它是按钮大小的目标）；
完整布局参见演示的 "Split & collapse" 页面。
