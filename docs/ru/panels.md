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

### Сворачивание должно перетекать на соседей

Desired-size карточки при сворачивании — только заголовок, но спрашивает ли кого-то
хост-раскладка. В звёздной (`*`) строке/колонке Grid растягивает карточку — соседи не
двигаются; поставьте панель в строку `Auto` (со строкой-заполнителем `*` ниже) — и
сворачивание поднимает всё, что под ней:

```xml
<Grid.RowDefinitions>
    <RowDefinition Height="Auto" MinHeight="40" /> <!-- панель: при сворачивании — только заголовок -->
    <RowDefinition Height="Auto" />                 <!-- сплиттер -->
    <RowDefinition Height="Auto" />                 <!-- сосед снизу -->
    <RowDefinition Height="*" />                    <!-- заполнитель, забирающий освободившееся -->
</Grid.RowDefinitions>
```

Для боковой панели рядом со сплиттером `VerticalAlignment="Top"` заставит свёрнутую
карточку видимо сжаться до полосы заголовка, а не пустой растянутой рамки.
