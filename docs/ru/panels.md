# Панели: CollapsiblePanel и сплиттеры

## CollapsiblePanel

Карточка с всегда видимым заголовком и шевроном: содержимое сворачивается, заголовок
остаётся — форма док-тул-окна (в отличие от `Expander` — инлайн-секции списка).

```xml
<panels:CollapsiblePanel xmlns:panels="clr-namespace:VCWpfControls.Panels;assembly=VCWpfControls"
                         Header="Список сотрудников">
    <grid:GridControl ItemsSource="{Binding Employees}" AutoGenerateColumns="True" />
</panels:CollapsiblePanel>
```

- `Header` — всегда видимая полоса (текст или элементы; она же — automation-имя);
- `IsCollapsed` — двустороннее: биндите, чтобы сохранять состояние; после каждого
  переключения срабатывает `CollapsedStateChanged`;
- клавиатура: фокус на заголовок, `Space`/`Enter` переключает;
- доступность: паттерн ExpandCollapse (скринридеры и FlaUI могут `Collapse()`/`Expand()`),
  текст заголовка — объявляемое имя, automation id контрола учитывается.

## Тематический GridSplitter

Стоковый `GridSplitter` получает неявный тематический стиль в каждой палитре: прозрачная
дорожка 6px с грипом из трёх точек; грип подсвечивается акцентным цветом при наведении и
клавиатурном фокусе. Работает в обеих ориентациях; `ShowsPreview` включён по умолчанию.

```xml
<Grid>
    <Grid.ColumnDefinitions>
        <ColumnDefinition Width="1.6*" MinWidth="280" />
        <ColumnDefinition Width="Auto" />
        <ColumnDefinition Width="*" MinWidth="240" />
    </Grid.ColumnDefinitions>

    <panels:CollapsiblePanel Grid.Column="0" Header="Список сотрудников">…</panels:CollapsiblePanel>
    <GridSplitter Grid.Column="1" Width="6" AutomationProperties.Name="Изменить размер списка" />
    <!-- правая панель -->
</Grid>
```

Давайте каждому сплиттеру `AutomationProperties.Name` (это цель размером с кнопку для
клавиатурных пользователей); полная раскладка — на демо-странице «Split & collapse».
