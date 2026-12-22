# 应用接入示例

[项目主页](../README.md) · [使用手册](UserGuide.md) · [多腔体看板](ChamberGuide.md) · [流程编排与监控](FlowGuide.md) · [控件图鉴](ControlGallery.md) · [逐控件示例](ControlExamples.md) · [版本更新](../CHANGELOG.md)

> 本页聚焦**多控件组合的业务场景接入**（报警分页、通讯报文、配方差异、工序/联锁、点位运动、多联 LoadPort 与流程回放）。如果是第一次安装或查找单控件最小代码，建议先看 [使用手册](UserGuide.md) 与 [逐控件示例](ControlExamples.md)。

## 控件

| 类型 | 用法 |
| --- | --- |
| `YForm` | 通过 `ThemeMode` 在浅色和深色之间切换，窗体内的 Yui.Forms 控件继承主题。 |
| `YCard` | 带边框的圆角 `Panel`，可直接加入原生控件，支持 `Dock`、`Anchor` 和 `Padding`。`Radius` 以 96 DPI 为基准。 |
| `YButton` | `Variant` 提供 `Primary`、`Secondary` 和 `Danger`，保留原生按钮的键盘和对话框行为。 |
| `YTextBox` | 原生文本输入，支持 `PlaceholderText`、`ReadOnly`、多行编辑和密码模式。单行输入可在五个目标上使用占位提示。 |
| `YSwitch` | 开关外观，沿用 `CheckBox.Checked` 和 `CheckedChanged`，支持 Tab 和空格键。 |
| `YStatusBadge` | 用文字和色点展示状态，`Tone` 可选 `Neutral`、`Success`、`Warning`、`Error` 和 `Info`。 |
| `YDataGridView` | 继承原生表格，提供表头、隔行背景和整行选中样式，默认只读，可通过 `ReadOnly` 调整。 |
| `YAlarmList` | 展示报警时间、等级、来源、内容和确认状态，支持快照筛选和分页，也可通过 `YuiAlarmPaging` 接入外部查询。 |
| `YDateRangePicker` | 选择起止日期和时间，支持最近 1 小时、24 小时、7 天和今天至今。 |
| `YConnectionStatus` | 显示连接状态和最近收包时间，可按数据年龄自动显示过期。 |
| `YHexView` | 按收发方向显示有容量限制的报文历史，以十六进制和 ASCII 查看、定位或复制选中的报文。 |
| `YReplayTimeline` | 定位带时间戳的历史记录，支持滑块、前后步进和可选的播放按钮。 |
| `YStepTimeline` | 展示排队、执行、暂停、完成和异常工序，支持按 ID 定位及单项刷新。 |
| `YInterlockPanel` | 展示工位联锁条件、当前状态和原因，可区分阻塞、故障、未知及过期。 |
| `YTowerLight` | 显示三段塔灯，并用文字和符号区分亮、灭和未知。 |
| `YRecipeCompare` | 只读显示保存配方或参数预览的差异、原值、新值和单位。 |
| `YLogView` | 单条或批量追加带毫秒时间和等级的日志。`MaxEntries` 控制保留条数，`AutoScrollToLatest` 控制是否跟随最新记录。 |
| `YNumericUpDown` | 参数输入，保留原生 `Minimum`、`Maximum`、`DecimalPlaces`、`Increment` 与 `ValueChanged`。 |
| `YSelectBox` | 按稳定键选择模式、设备或枚举项，刷新选项时保留仍然存在的选中键。 |
| `YParameterEditor` | 编辑数字、文本、选项、开关和只读字段，支持字典刷新、草稿校验、差异预览和撤销。 |
| `YProgressBar` | 用 `Text` 显示工序名，用 `Value` 设置 0 到 100 的完成进度，可通过 `ShowPercentage` 控制百分比文字。 |
| `YSlotMap` | 载具、料槽和工位状态图，支持 1 到 256 个槽位，提供多列网格、竖向单列和可选的槽位文字样式。 |
| `YLoadPortMap` | 并排显示 1 到 8 个竖向 LP，槽位逐行对齐，共用滚动区域，可显示 Wafer ID。 |
| `YTreeGrid` | 层级列表与多列表格组合，适用于区域、产线、设备和部件。支持展开收起、按 ID 定位和保留选中状态。 |
| `YPager` | 独立分页条，可用于普通表格或列表。提供页大小选择、首页、上一页、下一页和末页。 |
| `YTrendChart` | 多序列实时趋势图，支持时间窗口、暂停回看、游标读数和缺测断点。 |
| `YIoMonitor` | 只读 I/O 状态表，以地址更新单个信号，区分开启、关闭和未知状态。 |
| `YKeyValueList` | 显示设备参数、配方快照或当前读数，名称、值和单位分列显示。 |
| `YSearchBox` | 搜索输入，可清空，通过 `TextChanged` 实时筛选或按 Enter 提交搜索。 |
| `YAxisView` | 展示线性或旋转轴的行程、位置和单位，支持横竖方向与可配置的演示动画。 |
| `YRobotArmView` | 在同一底座显示单臂或双臂，每条手臂独立选择伸缩式、SCARA 或蛙腿式，并显示姿态和承片状态。 |
| `YWaferView` | 显示圆形晶圆和可旋转的缺口，支持自定义填充和轮廓颜色。 |
| `YFlowEditor` | 编辑流程节点、连线和延时，支持离线动画预览与 JSON 导入导出。 |

内置控件统一以 Y 开头。旧版 Yui 前缀类型继续兼容现有代码和设计器文件，新工具箱只列出 Y 前缀控件。内置控件统一使用 `Yui.Forms` 命名空间。也可以在现有 `Form` 上单独使用控件，默认使用浅色主题。主题切换统一管理按钮、输入框和表格的基础配色。

## 设计器属性和等比布局

Yui.Forms 的设计器配置属性使用 `Y` 前缀，例如 `YSlotCount`、`YColumnCount` 和 `YVariant`。已有代码和设计器文件可继续使用原属性名。在 Visual Studio 属性窗口选中这些自定义属性后，底部说明会显示中文用途与主要取值规则。控件自带的 WinForms 属性仍使用原名，例如 `Dock`、`Size` 和 `MinimumSize`。

`YCard.YAspectRatio` 可为停靠填充的子控件保留固定宽高比。单载具槽位和多联 LP 默认开启 `YAutoFit`，按同一比例缩放行高与列宽，内容居中，四边至少预留 8 个逻辑像素。窗口比例与内容比例不同，较宽或较高一侧会多留一些空间。网格可用 `YAspectRatio` 自定义比例，`Size.Empty` 使用默认槽位比例。

`YMinimumScale` 默认为 0.65，可设为 0.25–1。竖向布局还会根据字体保留最低行高。缩到下限后，只有溢出的方向才显示滚动条。设置 `YAutoFit = false` 可恢复原有填充或固定行高。可在 **报警与工序** Demo 中切换 **4:3 等比**。空间不足时网格槽显示序号和状态色，完整状态可在悬停提示或详情中查看。

```csharp
var map = new YSlotMap
{
    Dock = DockStyle.Fill,
    YSlotCount = 16,
    YColumnCount = 4,
    YAspectRatio = new Size(4, 3),
    MinimumSize = new Size(240, 180)
};
map.SlotInvoked += (_, e) =>
{
    // 鼠标点击或键盘激活时处理 e.Slot。
};
```

`SlotInvoked` 每次激活都触发，包括再次点击已选槽。选择变更事件仍只在选择发生变化时触发。多联 LP 的事件还提供 `e.Port`。

## 四侧间距

在 Visual Studio 属性窗口的 **Yui.Forms** 分类设置 **YPadding** 和 **YMargin**。展开属性可分别输入左、上、右、下间距。C# 中可写成 `YPadding = new Padding(12, 8, 12, 8)`。自绘内容、原生输入和表格视口都按内边距布局。料槽图默认四边为 8 个逻辑像素，可以直接修改各边或设为 0。已有 C# 代码里的 `Padding`、`Margin` 仍作用于相同的间距。

`YMargin` 由父容器处理。放在 `FlowLayoutPanel` 或 `TableLayoutPanel` 中时，宿主会根据四个外边距摆放控件。直接使用 `Dock` 填充普通窗体或面板时，可用宿主的 `Padding` 保留四边间距。顶层窗体的外框位置由 Windows 管理。

## 属性面板预览

- **输入框**。默认可拖动宽和高，单行文字垂直居中。需要随字体自动调整高度时开启 `YAutoSize`。多行文本仍可配置 `Multiline`、换行和原生滚动。
- **塔灯和开关**。塔灯可分别设置 `YRedState`、`YAmberState`、`YGreenState` 以及灯名和状态文字。开关可设置 `YCheckState`、`YThreeState` 和 `YTrackSize`。
- **树表格和分页**。在属性窗口的 **Yui.Forms** 分类中，用 **编辑列** 和 **编辑节点** 配置初始数据。从 `YPageSizeOptions` 配置可选条数，再开启 `YPaginationEnabled`。
- **设计时数据**。报警、报文、工序、联锁、点位、日志、参数、配方、趋势、键值列表和料槽支持 `YPreviewData`。下拉框直接在 `YOptions` 和 `YSelectedKey` 配置选项及初始选择。实时采样、业务数据与事件仍使用各控件的运行时 API。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -c Release -f net10.0-windows -- --designer-check .\artifacts\designer-check.log
```

## 调用示例

```csharp
using System.Drawing;
using System.Windows.Forms;
using Yui.Forms;

var form = new YForm { Text = "设备设置", Width = 480, Height = 280 };
var card = new YCard { Dock = DockStyle.Fill, Padding = new Padding(20) };
var input = new YTextBox { Dock = DockStyle.Top, PlaceholderText = "输入设备地址" };
var badge = new YStatusBadge { Text = "待配置", Tone = YuiStatusTone.Neutral };
var save = new YButton { Text = "应用", Dock = DockStyle.Bottom };
save.Click += (_, _) =>
{
    badge.Text = string.IsNullOrWhiteSpace(input.Text) ? "请填写地址" : "已应用";
    badge.Tone = string.IsNullOrWhiteSpace(input.Text) ? YuiStatusTone.Warning : YuiStatusTone.Success;
};

card.Controls.Add(badge);
badge.Location = new Point(20, 54);
card.Controls.Add(input);
card.Controls.Add(save);
form.Controls.Add(card);
Application.Run(form);
```

在已有的 WinForms 启动代码中调用以上示例。使用现代 .NET 时，可用模板生成的 `ApplicationConfiguration.Initialize()` 启用 DPI 设置。在设计器中可以使用控件的默认构造函数和 `Yui.Forms` 属性分类配置外观。

## 数据接入速查

下拉框可先用 `SetItems(items, item => item.Id, item => item.Name)` 载入选项，再将 `SelectedKey` 绑定到页面模型。模型提供属性变更通知时，配合 `DataSourceUpdateMode.OnPropertyChanged` 可双向同步。重排或改名时按业务键保留选中。

```csharp
modeBox.SetItems(modes, mode => mode.Id, mode => mode.Name);
bindingSource.DataSource = viewModel;
modeBox.DataBindings.Add(nameof(YSelectBox.SelectedKey), bindingSource,
    nameof(viewModel.ModeKey), true, DataSourceUpdateMode.OnPropertyChanged);
```

树表格可直接接收业务对象。以下写法同时提交对象和列定义，数据刷新时按 ID 保留选中与展开。

```csharp
tree.SetNodes(devices, d => d.Id, d => d.ParentId, d => d.Name,
    new YuiTreeGridColumn<Device>("状态", d => d.Status),
    new YuiTreeGridColumn<Device>("地址", d => d.Address, width: 148));
```

### 选中项双向绑定

在 Demo 的 **设备拓扑** 中，**定位光学相机** 从页面模型写入设备 ID，树表格会展开对应分支并定位到所在页。选择任意节点会把 ID 回写模型。**清除选择** 会同步清除节点详情。

先载入控件数据，再把选中属性绑定到实现了 `INotifyPropertyChanged` 的页面模型。

```csharp
var selectionSource = new BindingSource { DataSource = viewModel };
var selection = new Binding(nameof(YTreeGrid.SelectedNodeId), selectionSource,
    nameof(viewModel.DeviceId), true, DataSourceUpdateMode.OnPropertyChanged)
{
    DataSourceNullValue = null
};
tree.DataBindings.Add(selection);
```

使用自建窗体时，可把 `BindingSource` 作为窗体字段并随窗体释放。绑定属性和对应的 `Changed` 事件用于同步选择。快照刷新时，只要原键仍有效，选中项和绑定值就会保留。选中对象的数据更新仍可通过原来的详情事件读取。

| 控件 | 绑定属性 | 键 |
| --- | --- | --- |
| `YTreeGrid` | `SelectedNodeId` | 节点 ID，定位时会展开祖先并自动切页。 |
| `YIoMonitor` | `SelectedAddress` | 当前可见的点位地址，忽略大小写。 |
| `YReplayTimeline` | 定位带时间戳的历史记录，支持滑块、前后步进和可选的播放按钮。 |
| `YStepTimeline` | `SelectedStepId` | 步骤 ID。 |
| `YInterlockPanel` | `SelectedConditionId` | 联锁条件 ID。 |
| `YRecipeCompare` | `SelectedDifferenceKey` | 配方参数键。 |
| `YLoadPortMap` | `SelectedSlotAddress` | `(int Port, int Slot)?`，联号与槽号均从 1 开始。 |
| `YHexView` | `SelectedFrameNumber` | `long?`，报文缓冲区内的帧号。 |

设为 `null` 可清除当前选择。字符串属性也接受空字符串，便于 WinForms 绑定空值。请在 UI 线程为控件设置已加载的键。需要判断尚未加载、已被筛掉或已被淘汰的键时，可以使用控件现有的 `TrySelect…` 方法。报文启用跟随最新时，下一条追加的帧会重新选中。

分页结果可用 `pager.SetPageState(totalItems, pageSize, pageNumber)` 一次提交。通用表格接外部数据时可使用下节的 `YuiTablePaging<T>`。通讯回放用 `hex.AppendFrames(frames)` 批量追加，整批校验通过后刷新一次。

| 控件 | 常用入口 |
| --- | --- |
| `YSelectBox` | `SetOptions` 接收选项键到显示文字的字典，用 `SelectedKey` 获取业务值。 |
| `YKeyValueList` | `SetValues` 接收名称到值的字典，可另传同键的单位字典。数字按当前区域设置显示。 |
| `YIoMonitor` | `SetPoints` 定义地址、名称和方向。用 `UpdateStates` 按地址批量更新。搜索和分组下的隐藏点位继续接收更新。 |
| `YTrendChart` | `SetSeries` 定义曲线。用 `AppendSamples` 为同一次采样追加各曲线的值。 |
| `YSlotMap`、`YLoadPortMap` | `UpdateSlots` 按槽位或 `(联号, 槽位)` 更新状态与 Wafer ID。`UpdateSlotStatuses` 只更新状态并保留 Wafer ID。 |
| `YTreeGrid` | `SetNodesById` 以节点 ID 作字典键，值提供父 ID、树列名称和其他列的值。 |
| `YDataGridView`、`YPager`、`YDateRangePicker` | 表格用 `DataSource` 绑定。分页按 `PageChanged` 取当前页，日期用 `RangeChanged` 取筛选区间。 |
| `YAlarmList`、`YLogView`、`YHexView` | 报警用 `SetAlarms` 加载快照，或用 `YuiAlarmPaging` 查询外部历史。日志用 `AppendBatch` 追加时间序列，报文可在收发回调里调用 `TryAppendReceived`、`TryAppendSent`。 |
| `YConnectionStatus`、`YTowerLight`、`YAxisView` | 可绑定 `ReportedStatus`、`Lights` 和 `ReportedPosition`；也可直接设置设备回传。 |
| `YStepTimeline`、`YInterlockPanel` | 用 `SetSteps`、`SetConditions` 加载定义，用 `TryUpdateStep`、`TryUpdateCondition` 按 ID 更新。 |
| `YParameterEditor`、`YRecipeCompare` | 用字段定义保留单位、类型和规则。参数编辑器用 `TryRefreshValues` 接收字典，使用 `TryGetDraft` 读取完整草稿，或用 `TryGetChanges` 生成配方差异预览。 |
| `YTextBox`、`YNumericUpDown`、`YSwitch`、`YSearchBox`、`YProgressBar` | 绑定 `Text`、`Value` 或 `Checked`。搜索可用 `SearchRequested` 处理查询动作。 |
| `YForm`、`YCard`、`YButton`、`YStatusBadge` | 通过属性配置界面，通过事件处理用户操作。完整示例见 [逐控件用法](ControlExamples.md)。 |

实时监控 Demo 会复用采样字典。点位定义只加载一次，搜索只改变显示范围。可在搜索框筛到一个点位，连续点 **单步采样**，再清空搜索查看其他点位的最新值。

```csharp
signals.UpdateStates(new Dictionary<string, bool?>
{
    ["X001"] = true,
    ["Y001"] = null
});

trend.AppendSamples(sampleTime, new Dictionary<string, double?>
{
    ["pressureA"] = 42.6,
    ["pressureB"] = null
});

ports.UpdateSlots(new Dictionary<(int Port, int Slot), (YuiSlotStatus Status, string? WaferId)>
{
    [(2, 13)] = (YuiSlotStatus.Ready, "WF-02-013")
});
```

批量更新在 UI 线程执行，先校验全部键和值，再修改数据。字典中省略的点位、曲线和槽位保留原状。`null` 在 I/O 表示未知，在趋势表示缺测，在 `UpdateSlots` 中表示清除该槽的 Wafer ID。选项、键值和树节点的显示顺序来自字典枚举。需要精确控制顺序时，可用有序集合传给 `SetItems` 或 `SetNodes`。

### 设备状态绑定

把采集结果存入实现了 `INotifyPropertyChanged` 的页面模型。在 UI 线程更新模型，用单向绑定显示回传值。

```csharp
// 绑定前先按设备配置轴的行程。
axis.SetTravelRange(0, 12);
axis.DataBindings.Add(nameof(YAxisView.ReportedPosition), viewModel,
    nameof(viewModel.PinPosition), true, DataSourceUpdateMode.Never);
tower.DataBindings.Add(nameof(YTowerLight.Lights), viewModel,
    nameof(viewModel.TowerLights), true, DataSourceUpdateMode.Never);
connection.DataBindings.Add(nameof(YConnectionStatus.ReportedStatus), viewModel,
    nameof(viewModel.ConnectionStatus), true, DataSourceUpdateMode.Never);
```

| 控件 | 模型属性类型 | 更新和通知 |
| --- | --- | --- |
| `YAxisView` | `double` | 设置 `ReportedPosition`、`Position` 或 `YPosition` 可刷新回传位置并结束演示动画。监听 `ReportedPositionChanged` 获取新回传，读取 `Position` 获取当前画面位置。`MoveRequested` 交给应用处理运动请求。 |
| `YTowerLight` | `(bool? Red, bool? Amber, bool? Green)` | 可赋值 `Lights` 或调用 `SetLights`，整组设置后触发一次 `LightsChanged`。每盏灯用 `null` 表示未知。 |
| `YConnectionStatus` | `(YuiConnectionState State, DateTimeOffset? LastDataAt, string Detail)` | 可赋值 `ReportedStatus` 或调用 `SetState`。设备回传改变时触发 `ReportedStatusChanged`，画面显示改变时触发 `EffectiveStateChanged`。数据过期显示在 `EffectiveState`。 |

在 Demo 的 **轴与料槽** 中可以伸出顶针，再点击 **模拟回传** 试用模型同步。**点位状态** 的塔灯和 **通讯诊断** 的连接状态也直接使用模型绑定。

## 上位机控件用法

```csharp
using Yui.Forms;

var alarms = new YAlarmList();
alarms.SetAlarms(new[]
{
    new YuiAlarm(DateTimeOffset.Now, YuiSeverity.Warning, "PLC-01", "气压低于设定值")
});
alarms.CurrentCellChanged += (_, _) =>
{
    var selected = alarms.SelectedAlarm;
    // 使用 selected 更新详情或将确认操作交给业务代码。
};

var log = new YLogView { MaxEntries = 500 };
log.Append("PLC-01 已建立连接");
log.Append("接收响应超时", YuiSeverity.Warning);

var interval = new YNumericUpDown { Minimum = 50, Maximum = 5000, Increment = 50, Value = 500 };
var progress = new YProgressBar { Text = "光学检测", Value = 64 };
var slots = new YSlotMap { SlotCount = 6, ColumnCount = 3 };
slots.SetStatusCaption(YuiSlotStatus.Processing, "加工中");
slots.SetSlotStatus(2, YuiSlotStatus.Processing);
slots.SelectedSlotChanged += (_, _) =>
{
    if (slots.SelectedSlot != 0)
    {
        var status = slots.GetSlotStatus(slots.SelectedSlot);
    }
};
```

- 报警列表保留传入顺序，确认状态由业务代码生成新的 `YuiAlarm` 快照后更新。通过 `CurrentCellChanged` 监听选择变化，使用列名可以定制列标题。
- 日志超过容量时移除最旧记录。每次 `Append` 生成一条记录，消息中的换行用空格显示。对接后台采集时，用 `Invoke` 或 `BeginInvoke` 在窗体的 UI 线程上更新控件。
- 料槽编号从 1 开始，`SelectedSlot = 0` 清除选择。状态包括 `Empty`、`Ready`、`Processing`、`Completed` 和 `Alarm`。`SetStatuses` 接受按编号排列的完整状态序列，`SetStatusCaption` 可自定义对应文字。

## 实时监控控件

```csharp
using Yui.Forms;

var trend = new YTrendChart { MaxPointsPerSeries = 500, TimeWindow = TimeSpan.FromSeconds(30) };
trend.SetSeries(new YuiTrendSeries("pressure", "腔体压力"));
DateTimeOffset now = DateTimeOffset.UtcNow;
trend.Append("pressure", now, 42.6);
trend.Append("pressure", now.AddSeconds(1), null);

trend.IsPaused = true;
if (trend.TrySetCursor(now) &&
    trend.TryGetCursorSample("pressure", out DateTimeOffset timestamp, out double? pressure))
{
    // timestamp 为 UTC，pressure 为 42.6。
}
trend.IsPaused = false;

var signals = new YIoMonitor();
signals.SetHeadings("地址", "信号", "方向", "状态");
signals.SetPoints(new[] { new YuiIoPoint("X001", "进料到位", YuiIoDirection.Input, false) });
signals.TryUpdateState("X001", true);

var details = new YKeyValueList();
details.SetItems(new[] { new YuiKeyValueItem("压力", "42.6", "kPa") });

var search = new YSearchBox { PlaceholderText = "搜索地址或名称" };
search.TextChanged += (_, _) => { /* 根据 search.Text 筛选记录。 */ };
search.SearchRequested += (_, _) => { /* 按 Enter 时执行查询。 */ };
```

- 趋势图最多支持 16 条共用同一纵轴的序列。每条默认保留最近 300 个样本，可设为 1 到 10,000。按绝对时间比较样本顺序。同一时刻覆盖最新样本，更早的时间会报错。用 `null` 表示缺测，折线会断开。`TryGetLatest` 返回 UTC 时间，坐标轴显示本地时间。
- `TimeWindow` 从画面中最新的样本向前计算，`TimeSpan.Zero` 显示全部保留样本。`IsPaused = true` 冻结一份容量受限的样本。暂停期间 `Append` 继续写入实时历史，`TryGetLatest` 继续读取实时数据。恢复时画面使用最新的历史。图表操作在创建控件的 UI 线程执行。
- 左键单击图表放置游标，获得焦点后可用左右方向键在样本间移动。右键或 Esc 清除。`TryGetCursorSample` 返回每条序列在窗口内最接近游标的原始样本，等距时取较早样本，缺测保留为 `null`。`CursorTimeChanged` 在游标时间改变或被清除时触发。游标离开窗口时自动清除。
- I/O 地址忽略大小写，重新加载时拒绝重复地址。`TryUpdateState` 更新单个显示值，`null` 表示未知状态。背景采集线程可以通过窗体的 `BeginInvoke` 提交快照或更新，应用层负责设备通讯。
- `YKeyValueList.SetItems` 按输入顺序替换详情。`YSearchBox.Clear` 清空输入并触发原生文本变更事件，`SearchRequested` 只在输入框按 Enter 时触发。

## 轴、LP Mapping 和控件外观

```csharp
using Yui.Forms;
using System.Drawing;
using System.Windows.Forms;

var pin = new YAxisView { AxisName = "Z 顶针", Unit = "mm", Orientation = Orientation.Vertical };
pin.SetTravelRange(0, 12);
pin.AnimationDuration = 900;
pin.MoveRequested += (_, args) => pin.AnimateTo(args.TargetPosition); // 本地演示
pin.RequestMove(pin.Maximum);

var lp = new YSlotMap
{
    SlotCount = 25, LayoutMode = YuiSlotMapLayout.Vertical, ReverseOrder = true,
    VerticalSlotHeight = 24, BorderStyle = BorderStyle.FixedSingle
};
lp.SetSlotStatus(25, YuiSlotStatus.Ready);
lp.SelectedSlot = 25;

var grid = new YDataGridView
{
    BorderStyle = BorderStyle.FixedSingle, HoverBackColor = Color.AliceBlue,
    SelectedBackColor = Color.LightSteelBlue, SelectedForeColor = Color.MidnightBlue
};
```

- 将实测值赋给 `ReportedPosition`、`Position` 或 `YPosition` 可更新轴位置。读取 `Position` 获取画面位置，读取 `ReportedPosition` 获取最近一次回传值。`AnimateTo` 在当前显示位置和目标之间插值，`SmoothMotion` 默认为 `true`，在起止处缓动。`StopAnimation` 保持当前显示位置。示例顶针行程为 0–12 mm，伸出默认 900 ms，缩回默认 650 ms，面板可改成 50–5000 ms。这些数值用于画面演示，设备动作由应用层处理。
- `YSlotMap.LayoutMode` 默认为 `Grid`。设为 `Vertical` 后显示单列槽位，`YVerticalSlotHeight` 是 100% 比例时的行高。空间小于最低可读尺寸时出现滚动条。`ReverseOrder` 可将最大槽位放到顶部，排序切换保留槽位状态和选择。`SetSlot` 可一次设置状态和 Wafer ID，`SetSlotStatus` 只更新状态。
- `YButton.Variant` 新增 `Success`、`Warning`、`Outline`、`Ghost`。可用 `BorderWidth`、`BorderColor` 控制外框。`YTextBox.Variant` 提供描边、填充、极简三种样式，`InputState` 可突出警告或错误。`YCard` 提供 `ShowBorder` 和 `BorderColor`。
- `YDataGridView` 默认启用行悬停，悬停背景和选中背景分别配置。选中状态沿用 WinForms 的选中绘制，颜色值 `Color.Empty` 使用当前主题。

从主窗体打开 **轴与料槽**，或在 `Yui.Forms` 目录直接运行该示例。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -f net10.0-windows -- --motion
```

### 竖向多联 LP

```csharp
var ports = new YLoadPortMap
{
    Dock = DockStyle.Fill,
    PortCount = 2,
    SlotCount = 25,
    DisplayMode = YuiSlotDisplayMode.NumberAndWaferId
};
ports.SetPortTitle(2, "LP-B");
ports.SetPortSlotCount(2, 13);
ports.SetSlot(2, 13, YuiSlotStatus.Ready, "WF-02-013");
ports.SelectSlot(2, 13);
```

| `DisplayMode` | 槽位信息 | 默认列宽 |
| --- | --- | --- |
| `NumberOnly` 窄版 | 仅显示序号，悬停可查看完整文字。 | 66 |
| `NumberAndWaferId` 标准版（默认） | 仅显示序号和 Wafer ID。没有 ID 时只显示序号。 | 168 |
| `WaferId` 详览版 | 显示序号、状态文字和 Wafer ID。 | 232 |

三档均用颜色区分状态。过长的文字显示省略号，选中槽位可在示例详情区查看状态和 Wafer ID。

`PortWidth` 默认为 `0`，使用表中的逻辑像素列宽，可指定 45–1024。竖向单列和多联的 `VerticalSlotHeight` 默认均为 24，可指定 22–256。默认 `SlotCount` 为 25，支持 1–256 槽。用 `SetPortSlotCount(port, count)` 单独设置某联，传入 `null` 后该联会重新采用默认槽数。`GetPortSlotCount` 返回指定联的实际槽数。各联从顶部对齐，以槽位最多的一联计算共同缩放比例。空间允许时完整显示且居中。达到最小比例后，各联共用同一个滚动区域。

使用 `SelectionChanged`、`SelectedPort` 和 `SelectedSlot` 联动详情，未选择时两者为 `0`。槽位和 LP 均从 1 开始编号。槽位列通过 Tab 进入当前选中槽或首个显示槽，再用方向键在同一列移动。切换样式或顺序会保留槽位数据和选择。减少联数或槽位数会移除对应数据，选中项被移除时清空选择。`GetWaferId` 可获取完整 ID，`SetSlotStatus` 可单独更新状态并保留 ID。请在 WinForms UI 线程上更新控件。

从主窗体的示例栏打开 **多联 LP**。右侧可调整样式、联数、默认槽数、载具组合、行高、列宽和槽位顺序，也可选择 160、240、320 或 400 的逻辑像素可视高度，模拟嵌入设备页面后的滚动。点选槽位后可编辑状态和 Wafer ID 并应用。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -f net10.0-windows -- --lp
```

## 参数设置

在 Demo 主窗体打开 **参数设置**，可试用采样周期、压力上限、工作模式、配方名称、日志开关和只读设备信息。先修改，再点击 **预览变更**。只有有效且确有变化的预览才可应用。草稿或基线更新后需要重新预览。点击 **读取设备** 可模拟刷新压力值，采样间隔等其他草稿会保留。出现压力冲突时，可调整到设备值后重读，或按 **撤销草稿** 恢复后自动重读。

```csharp
var editor = new YParameterEditor { Dock = DockStyle.Fill };
editor.SetFields(new[]
{
    YuiParameterField.Number("interval", "采样间隔", 500m, 50m, 5000m, unit: "ms"),
    YuiParameterField.Choice("mode", "工作模式",
        new[] { new YuiSelectItem("auto", "自动"), new YuiSelectItem("manual", "手动") },
        "auto", required: true),
    YuiParameterField.Text("recipe", "配方名称", "标准配方", required: true),
    YuiParameterField.Toggle("logging", "启用日志", true),
    YuiParameterField.Text("station", "设备编号", "PLC-101", readOnly: true)
});

var deviceValues = new Dictionary<string, object?>
{
    ["interval"] = 750,
    ["mode"] = "manual",
    ["station"] = "PLC-102"
};

if (!editor.TryRefreshValues(deviceValues, out var refreshError))
{
    // 显示 refreshError，待冲突或设备数据错误解决后再允许提交。
    return;
}

if (editor.TryGetDraft(out var draft))
{
    decimal interval = (decimal)draft["interval"]!;
    // 读取校验后的完整模型。
}

if (editor.TryGetChanges(out var changes) && changes.Count > 0)
{
    // 用 changes 生成预览，待调用方确认后再接受这次变更。
}
```

- `TryRefreshValues` 按区分大小写的字段键接收字典，省略的字段维持现有值。数字支持 `decimal` 和整数类型，更新时校验类型、范围、精度和必填规则。如果同一字段的设备值和草稿都偏离基线且两者不同，整批刷新会被拒绝。失败时可显示返回的错误信息，待问题解决后再开放提交。
- `TryGetDraft` 校验并返回只读字典，包含所有字段以及只读字段的已确认值。失败时返回空字典，可读取 `ValidationMessage` 定位。
- `TryGetChanges` 会校验草稿。成功时返回只读变更列表，包含字段键、旧值、新值和单位。数字值为 `decimal`，开关为 `bool`，文本和选项键为 `string`，可选空项为 `null`。失败时可读取 `ValidationMessage`。数字按当前区域格式解析，范围两端均包含。
- `AcceptChanges(changes)` 接受当前有效预览并更新基线。过期或重复的预览会被拒绝。调用 `ResetChanges()` 可恢复到最近确认的值，包括已接收的设备刷新。设备写入和结果确认由应用层处理。
- `YSelectBox.SetItems` 更新选项，`SelectedKey` 读取或指定选中键。显示文字可以随语言变化，业务值取自键。选择框支持最多 4,096 项，参数编辑器支持最多 128 个字段，每个选择字段最多 512 项。请在 WinForms UI 线程调用控件更新方法。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -f net10.0-windows -- --parameters
```

## 报警历史

从 Demo 主窗体打开 **报警历史**，可按时间、等级、来源和确认状态模拟外部查询。快速切页会取消前一个模拟请求。点击 **模拟失败** 可查看上次结果保留时的画面，再用 **刷新／重试** 重发查询。选中记录后可查看完整的报警内容。

已有报警快照的页面可以直接使用本地筛选和分页。

```csharp
var times = new YDateRangePicker();
times.ApplyPreset(YuiDateRangePreset.Last24Hours);

var list = new YAlarmList { Dock = DockStyle.Fill };
var pager = new YPager { Dock = DockStyle.Bottom, PageSize = 25 };
list.AttachPager(pager);
list.SetAlarms(records);

void RefreshFilter() => list.SetFilter(new YuiAlarmFilter(
    times.Range, YuiSeverity.Warning, source: "PLC-01", acknowledged: false));

times.RangeChanged += (_, _) => RefreshFilter();
RefreshFilter();
```

- 时间范围包含起止瞬间，按 `DateTimeOffset` 比较。日期选择框显示本地时间，手动修改后通过 `TryApplyRange()` 或控件按钮提交。无效输入保留上一次提交的范围。快捷时段立即提交，`ApplyPreset(preset, now)` 可传入固定时刻用于测试。`StartText`、`EndText`、`ApplyText` 和 `SetPresetText` 可配置显示文字。
- 筛选条件同时生效，留空的条件不参与筛选。来源按完整名称匹配，忽略大小写。用 `FilteredCount` 和 `TotalAlarmCount` 读取筛选结果和快照总数。传入 `SetFilter(null)` 恢复全量。
- `AttachPager(pager)` 连接分页状态，请将分页条和列表放到窗体或容器各自需要的位置。每个列表使用自己的分页条，传 `null` 恢复不分页。为报警提供唯一 `Id` 可在重新加载快照时跟踪同一条记录。数据减少后，页码会调整到可用范围。
接入历史库时，把空的报警列表和独立分页条交给 `YuiAlarmPaging`。应用收到 `PageRequested` 后查询匹配总数和当前页。

```csharp
var list = new YAlarmList { Dock = DockStyle.Fill };
var pager = new YPager { Dock = DockStyle.Bottom, PageSize = 25 };
var history = new YuiAlarmPaging(list, pager);

history.PageRequested += (_, request) =>
{
    // records 可替换成应用自己的分页查询。数据库可直接使用 request.Filter 的各字段。
    var matches = records.Where(alarm => request.Filter?.Matches(alarm) ?? true).ToArray();
    int lastPage = matches.Length == 0 ? 1 : 1 + (matches.Length - 1) / request.PageSize;
    int page = Math.Min(request.PageNumber, lastPage);
    var rows = matches.Skip((page - 1) * request.PageSize).Take(request.PageSize);
    history.TryApplyPage(request, rows, matches.Length, effectivePage: page);
};

history.SetFilter(new YuiAlarmFilter(times.Range, YuiSeverity.Warning, "PLC-01", acknowledged: false));
times.RangeChanged += (_, _) =>
    history.SetFilter(new YuiAlarmFilter(times.Range, YuiSeverity.Warning, "PLC-01", acknowledged: false));
```

- 每条外部报警需要非空且稳定的 `Id`，同一页内必须唯一。提交成功时，仍在本页的选中记录会按 ID 恢复。筛选或每页条数变化时从第一页开始查询。
- `TryApplyPage` 接收当前页和筛选后的匹配总数。在外部模式下，列表的两个计数属性均报告匹配总数。若请求页超出新的总页数，查询最后可用页并传入 `effectivePage`。空结果提交第 1 页和总数 0。
- 异步查询完成后，在 WinForms UI 线程调用 `TryApplyPage` 或 `TrySetError`。被新请求取代的结果会被忽略。用 `IsLoading`、`ErrorText` 和 `StateChanged` 更新页面状态，用 `Reload()` 刷新或重试。控制器随列表或分页条释放。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -f net10.0-windows -- --alarm-history
```

## 通讯诊断

使用设计器创建的 `yuiHexView1` 时，收发回调可以直接传入实际报文字节。

```csharp
yuiHexView1.TryAppendReceived(receivedBytes, "PLC 响应");
yuiHexView1.TryAppendSent(sentBytes, "读取设备状态");
```

两个方法都接受后台线程调用并复制报文内容。后台调用须等控件句柄建立，通常在窗体加载后订阅通讯事件。短时间内收到多条报文时，控件合并刷新。返回 `false` 表示控件当前无法接收记录，例如队列已满、报文超限或窗体正在关闭。需要指定时间戳或取得序号时，可在 UI 线程调用 `AppendFrame`。TCP 数据先按应用需要组帧，或仅传递当次读取的有效字节。

从 Demo 主窗体打开 **通讯诊断**。可模拟收发、错误报文、断线、重连和数据过期。关闭 **跟随最新** 可保留选中报文。输入报文序号或十六进制偏移即可定位，**复制 HEX** 会复制整条选中报文。

```csharp
var status = new YConnectionStatus { StaleAfter = TimeSpan.FromSeconds(10) };
var hex = new YHexView { MaxFrames = 256, MaxBufferedBytes = 1024 * 1024 };

var receivedAt = DateTimeOffset.Now;
status.SetState(YuiConnectionState.Online, receivedAt, "PLC-101");
long number = hex.AppendFrame(new YuiHexFrame(
    receivedAt, YuiFrameDirection.Receive, capturedBytes, note: "读取响应"));

hex.TrySelectFrame(number);
hex.TryGoToOffset(0);
string? selectedHex = hex.GetSelectedHex();
```

- `State` 是调用方报告的状态，`EffectiveState` 反映当前显示状态。在线且有收包时间时，达到 `StaleAfter` 会转为数据过期。`TimeSpan.Zero` 关闭自动过期，`EffectiveStateChanged` 通知显示状态变化。
- `YuiHexFrame` 复制传入字节，单条最多 65,536 字节。缓冲同时受条数和字节上限控制，超限时先移除最早记录。单帧超过当前字节预算会被拒绝。序号在同一控件内递增，清空后也继续编号。
- `ClearFrameSelection()` 清除选中帧及字节视图，缓冲中的报文仍可重新选择。
- `TryGoToOffset` 接收从 0 开始的字节偏移，定位到包含该字节的 16 字节行。`GetSelectedHex` 返回大写、空格分隔的完整报文。`TryCopySelectedHex` 在剪贴板不可用或没有内容时返回 `false`。
- 通讯、协议解析和错误判断由调用方处理。请在 WinForms UI 线程更新控件。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -f net10.0-windows -- --communication
```

## 工序与联锁

从 Demo 主窗体打开 **工序联锁**，可试用含 24 步的模拟流程。输入序号可定位到对应步骤，点选联锁可查看完整原因。切换到正常联锁场景后，可以恢复、推进、暂停和模拟异常。

```csharp
var steps = new YStepTimeline { Dock = DockStyle.Fill };
steps.SetSteps(new[]
{
    new YuiStep("scan", "扫描载具", YuiStepState.Completed),
    new YuiStep("inspect", "视觉检测")
});
steps.TrySelectStep("inspect");
steps.TryUpdateStep(new YuiStep("inspect", "视觉检测", YuiStepState.Running, "正在采集图像"));

var interlocks = new YInterlockPanel { Dock = DockStyle.Fill };
interlocks.SetConditions(new[]
{
    new YuiInterlockCondition("guard", "防护门", YuiInterlockState.Blocked, "门未闭合"),
    new YuiInterlockCondition("vision", "检测反馈", YuiInterlockState.Stale, "反馈超时")
});
```

- `SetSteps`、`SetConditions` 按输入顺序替换快照，刷新时按 ID 保留仍存在的选择。每个视图最多 4,096 项，ID 在同一视图内必须唯一。无结果时选中项为 `null`。
- `TryUpdateStep`、`TryUpdateCondition` 只更新匹配 ID 的项目。应用可通过 `SelectedStepChanged`、`SelectedConditionChanged` 更新详情。选中项的数据发生变化时也会触发事件。
- `AttentionCount` 统计阻塞、故障、未知及过期的项目，供界面提示。联锁状态、设备指令和安全逻辑由应用层及设备控制器处理。请在 WinForms UI 线程更新控件。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -f net10.0-windows -- --process
```

## 点位状态和配方

从主窗体打开 **点位状态**，可切换工位点位分组、将选中点位设为未知，并模拟塔灯的运行、注意和故障等状态。**配方对比** 可查看两份示例配方，也可修改草稿，经校验和预览后模拟应用。

```csharp
var tower = new YTowerLight();
tower.SetLights(red: false, amber: null, green: true);

var io = new YIoMonitor { ShowGroupColumn = true };
io.SetPoints(new[]
{
    new YuiIoPoint("X01", "上料请求", YuiIoDirection.Input, true, "上料"),
    new YuiIoPoint("X11", "工位就绪", YuiIoDirection.Input, null, "检测")
});
io.GroupFilter = "检测";

var differences = new YRecipeCompare { Dock = DockStyle.Fill };
differences.SetRecipes(referenceFields, candidateFields);
if (editor.TryGetChanges(out var changes))
{
    differences.SetChanges(changes);
}
```

- `SetLights` 接收三路独立的塔灯反馈，`null` 表示未知。`SetLabels` 和 `SetStateLabels` 可自定义图例和状态文字。
- 点位组名忽略大小写。`GroupFilter = null` 显示全部，空字符串显示未分组的点位。被筛掉的点位仍可用 `TryUpdateState` 更新。`SelectedPoint` 返回点位定义，读取实时缓存值用 `TryGetState`。
- `SetRecipes` 比较字段键、类型和单位相同的两份配方，并按参考配方的规则检查候选值。结果只包含差异。无效的候选值保留上一次有效比较结果。草稿使用 `YParameterEditor` 校验并生成预览，应用前用 `AcceptChanges` 确认当前预览仍有效。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -f net10.0-windows -- --points
dotnet run --project .\samples\Yui.Forms.Demo -f net10.0-windows -- --recipes
```

## 外部分页表格

从 Demo 主窗体打开 **外部分页**。点击列头切换排序，按 Enter 查询，使用底部分页栏换页。可点击 **模拟一次失败** 验证表格仍显示上次结果，再用 **刷新 / 重试** 重发最近一次请求。

`YuiTablePaging<T>` 接收一个空的只读单选 `YDataGridView`、独立的 `YPager` 和唯一行键选择器。希望由应用排序的列，应设置 `Name` 和 `SortMode = DataGridViewColumnSortMode.Programmatic`。在 UI 线程应用查询结果或错误。下面的 `repository` 代表应用自己的数据读取服务。

```csharp
var paging = new YuiTablePaging<DeviceRow>(deviceGrid, pager, row => row.Id);
paging.PageRequested += async (_, request) =>
{
    try
    {
        var result = await repository.ReadPageAsync(request);
        paging.TryApplyPage(request, result.Rows, result.TotalItems, result.PageNumber);
    }
    catch (Exception)
    {
        paging.TrySetError(request, "读取设备列表失败");
    }
};
paging.Reload();
```

每次查询使用自己的请求对象。结果和错误只会被对应的最新请求接受，应用也可取消先前的网络请求。页总数变小时，读取服务应返回实际最后一页及其页码。报错时页码回到上次成功的位置，行和选中键保留。用 `StateChanged` 获取加载和错误状态。释放表格或分页栏会解除订阅，也可以提前调用 `Dispose()`。

## 窗体与控件结构

`YForm` 提供同一窗口内的主题和 DPI 缩放。设备监控、报警工序和拓扑的布局与状态留在各自窗体里。相同的主题切换控件通过组合复用，现有 WinForms 窗体也能直接使用卡片、表格等控件。

`YTreeGrid` 组合内部虚拟表格，让调用方通过节点和列 API 更新数据。树校验和遍历独立于表格渲染，支持很深的父子链。兼容性脚本检查键盘处理、数据拒绝、选中状态以及 2 万个合成节点的加载、展开和收起耗时。

## 节点流程示例

### 从 WinForms 工具箱开始

[查看设计器引导](images/YuiFlowStartupDesigner.png) · [查看运行时入门窗口](images/YuiFlowStartupDialog.png)

1. 把 `YFlowEditor` 拖到窗体，按需把 `Dock` 设为 `Fill`。设计器会显示接入步骤。开启 `YPreviewData` 可预览两节点流程。
2. 按 F5，点击 **开始使用 → 载入示例**。可立即拖动节点和改接线条。已有配置可通过 **打开 JSON** 加载。
3. 流程载入后，点击画布左上角的 **播放动画**。有判断节点时，可用 **判断取真** 选择预览的分支。再次点击可暂停或继续，也可以直接停止。
4. 进入画布后，点击 **流程工具 → 保存 JSON**。要在程序启动时恢复流程，把保存的文件放到程序目录，在窗体的 `Load` 事件中调用 `LoadJson`。若文件作为项目内容管理，可设为**如果较新则复制**到输出目录。

也可在窗体设计器的 **Yui.Forms → 编辑初始节点 → …** 配置窗体启动时加载的节点。控件自动排列节点，运行后仍可通过图形画布拖放、连线、编辑节点属性和保存完整流程。

```csharp
yFlowEditor1.LoadJson(System.IO.Path.Combine(Application.StartupPath, "flow.json"));
```

把 `yFlowEditor1` 改成实际控件名称。已有 `YuiFlowDocument` 的宿主可调用 `SetDocument`。使用自己的工具栏时，可关闭 `YShowStartupGuide` 和 `YShowPreviewControls`。内置入门工具可拖动、改接、排版和读写 JSON。将 `YShowEditorTools` 设为 `true` 后，可从控件的 **编辑流程** 入口新增节点、录入动作参数、设置延时和播放动画。可单击图形栏添加节点，也可把节点拖到画布指定位置。窗口内编辑为草稿，点 **应用到控件** 后一次提交。回到宿主窗体，点画布左上角的 **播放动画**。`YShowPreviewControls` 默认为 `true`，关闭它的项目可设回 `true` 或调用 `StartFlowPreview()` 使用自己的按钮。播放会按节点和连线的延时进行离线预览。完整 Demo 还提供设备样例和单步模拟。

### 完整节点流程 Demo

从当前源码运行 **节点流程** Demo。右上角可切换 **基础分支**、**失败重试**、**本站重复 5 次**、**双片键合**、**LP 取片与传值**、**单片设备全流程** 和 **双片键合与 TTV**。切换时各示例的草稿会在该窗口内保留。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -f net10.0-windows -- --flow-editor
```

[查看基础分支排版](images/YuiFlowDecisionArrange.png) · [查看分流汇合排版](images/YuiFlowArrange.png) · [查看蛇形排版](images/YuiFlowSerpentine.png)

右键单击画布空白处，勾选 **蛇形排版（第二行从右向左）**。第一行仍从左向右，第二行反向，以后逐行交替。端口跟随行方向换边，保存 JSON 时会记录端口方向和位置。在属性窗口或代码中可把 `YSerpentineLayout` 设为 `true`，下次调用 `AutoArrange()` 时生效。

- 按工具栏左侧下拉选择节点类型，再点 **新增**。拖动节点调整位置，点 **一键排版** 可按连线顺序重排并适应画布。连线会绕过中间节点，延时标记和动画使用同一条路径。排版作为一次操作撤销，运行中的预览保留当前步骤。
- 在空白处按住左键拖出选框，松开后拖动任一选中节点即可移动整组。方向键也能微调整组。移动只产生一次撤销记录，拖动时按 Esc 可取消。
- 从输出圆点、已有线段或有单条连线的输入端拖动。普通节点可直接拖到卡片上，双路汇合节点上半部对应 A，下半部对应 B。目标吸附后松手才会应用，按 Esc 可取消。点选连线后按 Delete，或右键选择 **断开连线**。也可以把已有连线拖到画布空白处断开。
- 中键拖动画布，滚轮以指针为中心缩放，点 **适应画布** 恢复总览。拉远时文字随节点缩小，低倍率逐级隐藏端口、类型和标题。画布获得焦点后，Page Up／Page Down 切换选中节点，方向键移动节点，Delete 删除节点，Ctrl+Z／Ctrl+Y 撤销及重做。
- 选中节点后可编辑名称与应用参数键。**保存 JSON** 和 **打开 JSON** 支持保存草稿。结构校验会拒绝格式版本不符、悬空连接或成环的文件，当前画布会保留。
- 在 **离线流程预览** 中，取消 **载具就绪** 后，可看到单步停在等待节点。先恢复载具就绪，再用 **检测合格** 切换合格或异常分支。进入预览前会校验必需节点、连线与参数键。

```csharp
var graph = new YuiFlowGraph(
    new[] {
        new YuiFlowNode("start", YuiFlowNodeKind.Start, "开始"),
        new YuiFlowNode("end", YuiFlowNodeKind.End, "结束")
    },
    new[] { new YuiFlowConnection("start", YuiFlowOutput.Next, "end") });

yFlowEditor1.SetDocument(new YuiFlowDocument(graph));
yFlowEditor1.FitToView();
```

`YuiFlowDocument` 保存流程图和独立画布坐标，使用 `Save(Stream)` 和 `Load(Stream)` 读写 JSON。`Graph.Validate()` 返回执行前的问题，`GetTarget(nodeId, output)` 读取某一分支的下一个节点。应用可用 `SelectedNodeId` 联动属性面板，用 `ActiveNodeId` 回写执行位置，并通过 `YReadOnly` 锁定画布编辑。

### 保存草稿和上机执行

在节点流程 Demo 选 **双片键合与 TTV**，点击右下角 **发布流程**。填写流程编号、流程版本、名称和发布人，再选择存放目录。每个版本保存为独立的 `flow-bond-ttv.r1.yuiflow.json`。同一目录中已有的同编号、同版本文件会保留，下一次发布可填写新版本。点击 **查看流程发布版** 可校验并只读查看流程。早期本地构建导出的 `.yuirecipe.json` 可通过打开窗口里的「早期流程发布版」读取。

[查看发布流程窗口](images/YuiFlowReleasePublish.png) · [查看已发布流程](images/YuiFlowReleaseView.png)

草稿 JSON 的 `version` 记录文件结构。发布文件额外保存流程编号、流程版本、发布人、UTC 时间、设备配置标识和流程快照。发布与加载都会检查图结构、动作目录、固定值、条件键、任务输入和下游的输出依赖。定义 `YuiFlowActionTemplate` 时，可通过构造参数 `outputKeys` 声明产出的键。任务数据和输出的实际值到运行时再用 `TryResolveInputs` 校验。设备配置发生不兼容变更时，应使用新的配置标识。

```csharp
var profile = new YuiFlowReleaseProfile("bonder.v1", actionCatalog,
    conditionKeys: new[] { "carrier.ready" },
    jobInputKeys: new[] { "slot" });

var issues = profile.Validate(editor.Document);
if (issues.Count == 0)
{
    var release = YuiFlowRelease.Publish(editor.Document, profile,
        "bond-ttv", 1, "双片键合与 TTV", currentOperator);
    string path = release.SaveNew(flowReleaseDirectory);
    YuiFlowRelease loaded = YuiFlowRelease.LoadFile(path, profile);
}
```

使用 **校验流程** 查看全部可定位问题。双击一项或点 **定位问题**，会选中对应节点、连线或参数。使用 `ValidateIssues()` 获取 `NodeId`、`Output`、`ArgumentKey` 与诊断文字。动作的 `outputTypes` 和设备配置的 `jobInputTypes` 可声明文本、数值或布尔类型。已经声明的类型会在发布前匹配，具体值仍在运行时校验。

打开 **查看流程发布版** 后，点节点查看固定值、任务输入或节点输出的来源。点击 **对比版本**，选择同一流程的另一个发布版，可看见节点、连线和参数的变化。节点画布坐标属于布局，移动卡片时产生的坐标变化不计入流程定义差异。 [查看校验窗口](images/YuiFlowValidation.png)

发布人取自宿主提供的身份。流程发布文件的发放权限、变更审批和完整性验证由宿主部署流程管理。

`YuiFlowCursor` 接收应用提供的动作完成和判断结果，按 A 路、B 路顺序推进双路分流。设备层负责并发调度、设备互锁、超时、异常恢复和执行记录。对接 GEM300 的设备应按客户接口约定映射加工任务、控制任务和基板追踪状态。[SEMI GEM300 概览](https://www.semi.org/en/standards-watch-2021Dec/gem300-tutorial-overview)

### 设备执行反馈

发布版窗口提供 **反馈模拟**。应用可为一个发布版创建 `YuiFlowExecution`。调用 `BeginStep(timeout)` 领取此次动作凭据，随后携带该凭据调用 `Confirm` 或 `Fail`。宿主定期调用 `CheckTimeout()` 检查截止时间。超时、故障和取消会保留当前步骤，并拒绝迟到或重复反馈。设备状态确认后，可用 `RetryStep()` 重新准备并领取新凭据。会话保留选定版本，当前进度由宿主负责持久化。取消与恢复涉及设备的物理操作时由宿主发送相应指令。 [查看反馈模拟](images/YuiFlowFeedback.png)

### 执行诊断与故障回放

`YuiFlowExecution.GetTrace()` 返回当前执行记录的快照，包含节点 ID、尝试编号、事件类型、UTC 时间、耗时和可选的故障原因。默认保留最近 1024 条记录，可用 `new YuiFlowExecution(release, traceCapacity: 2048)` 调整容量，传入 `0` 可关闭。界面轮询时可先读 `TraceVersion`，发生变化再读取快照。需要跨会话回放时，由宿主将诊断与设备采样共同保存。

```csharp
var failure = execution.GetTrace().LastOrDefault(entry =>
    entry.Kind is YuiFlowTraceKind.Failed or YuiFlowTraceKind.TimedOut);
if (failure != null)
{
    flowEditor.SelectedNodeId = failure.NodeId;
    // 使用 failure.Time 在设备回放中定位事件发生时刻。
}
```

Demo 的 **反馈模拟** 会生成诊断时间轴，点击标记可选中对应节点。点击 **故障回放** 可在回放窗口打开当前诊断并定位到所选时刻，反馈模拟会显示「无设备采样」。应用有真实设备记录时，可将诊断与趋势、报警和报文放在同一条时间轴上。失败和超时使用报警标记，定位精度为事件时间，设备视图显示该时刻最近一次采样的值。

### 本站重复与双片键合

**本站重复 5 次**。新增 **计次循环** 和 **本轮结束**。选中计次循环，在右侧选择配对的 **本轮结束**，设置次数并应用。上方 ↻ 输出接本站的第一步，本站最后一步接 **本轮结束**。下方 → 输出接归位或后续工序。单步预览会显示「第 1/5 轮」到「第 5/5 轮」。 [计次循环画面](images/YuiFlowRepeat.png)

**双片键合**。新增 **分流** 和 **汇合**，选中分流并指定配对的汇合。分流 A、B 输出分别接两片的准备流程。各支路最后一步接到汇合对应的 A、B 输入。分流和双路汇合都用上顶点接 A、下顶点接 B，反向排版时 A、B 位置保持固定。择一汇合用一个入口汇入替代路径，任一路到达便继续。汇合输出再接键合和成片归位。离线预览依次确认 A、B，两个输入完成后才显示汇合并进入键合。可以把完整的双片流程放进计次循环，每轮从新的双支路状态开始。 [双片键合画面](images/YuiFlowBond.png)

应用可从已通过校验的 `YuiFlowGraph` 创建 `YuiFlowCursor`。读取 `CurrentNode` 后由应用执行当前步骤，收到完成反馈后调用 `Advance()`，判断节点传入 `Advance(true)` 或 `Advance(false)`。JSON 保存循环次数、配对节点和双输入端口。带重试的流程使用 v5，可继续打开 v1 到 v4 的草稿。v1 到 v3 的节点和连线延时默认为 0。

### 节点和连线时序

[查看独立编辑窗口和汇合等待](images/YuiFlowJoinPlayback.png) · [查看判断连线避障](images/YuiFlowRoutedDecision.png) · [查看延时编辑窗口](images/YuiFlowDelayEditor.png)

右键单击节点或连线，选择 **设置延时**。窗口显示目标、毫秒值及对应秒数，可选择常用预设，也可直接输入。节点延时从进入节点起算，连线延时从离开来源节点起算。0 表示无额外延时。离线动画会为这些零延时的节点和线条留出短暂的显示时间，方便跟踪。

在 Demo 选 **双片键合**，点击 **动画预览**。两支路独立推进，较快的一侧会显示等待标记。A 和 B 都到达后，才开始汇合节点本身的延时，最后只从汇合输出一次。动画可暂停、继续或复位。它用于检查编排和时序，实际设备反馈仍由宿主处理。

**判断**只会走真或假中的一路。如果两路末尾要接同一步，请用 **择一汇合**，任一路到达就继续。已把判断接进双路汇合的草稿，可选中汇合并点 **改为择一汇合**，保留现有连线和延时。离线动画按结构预览，草稿中的动作可先留空参数键。新建分流时，把 A、B 两路接到同一个双路汇合的对应输入，动画可自动识别唯一的配对。应用执行流程时，请保存明确的分流配对和业务参数键，并调用 `Graph.Validate()`。

把 `YLoopPreview` 设为 `true`，或在画布空白处右键勾选「循环播放动画」。点击播放后，每轮结束自动重播。拖动、接线或编辑属性时暂停，松手或完成编辑后按当前流程继续。手动暂停则需要手动继续。校验失败时，阻塞的连线标红，缺失出口以红色虚线标出。修正后，仍启用的循环会重新起播。自定义属性面板可用 `SetPreviewEditing(true/false)` 同步编辑状态。

动画播放时会复用静态画布和已计算的连线，视口、主题或图发生变化时刷新。可从项目根目录执行大数据与长跑检查。以下命令用 90 秒真实定时器验证 256 节点、509 条连线，并检查大流程 JSON 往返、反馈去重和控件关闭后的资源释放。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -c Release -f net10.0-windows -- --flow-stress 90 .\artifacts\flow-stress-net10.log
```

代码可用 `node.WithDelay(350)` 设置节点延时，用 `editor.SetConnectionDelay("start", YuiFlowOutput.Next, 250)` 设置连线延时，并用 `StartFlowPreview` 启动动画。

### LP 取片参数和晶圆传值

[查看参数表单截图](images/YuiFlowPick.png)

1. 在「节点流程」右上角选择 **LP 取片与传值**。选中「LP 取片」，右侧动作模板会显示来源 LP、槽号与手臂。**图选** 可以从 LP Mapping 选槽并填入固定槽号。选择 **使用任务槽号** 后，槽号由启动预览时的任务输入提供。
2. 点击 **应用属性**，再点击 **保存 JSON**。从 **打开 JSON** 重新打开时，模板键、已填值和引用会一起恢复。
3. 「记录晶圆」节点在晶圆编号来源处选择「LP 取片 · 晶圆输出」。依次点击 **单步** 查看取片和下游收到的 Wafer ID。若槽位无片，预览会停在取片节点。点击 **复位** 可用新的任务槽号开始另一轮。

应用可用 `YuiFlowActionTemplate` 定义字段，并用 `YuiFlowActionCatalog` 注册。模板字段使用现有的 `YuiParameterField`，可生成右侧固定值表单。参数使用明确的类型或引用。

```csharp
var pick = new YuiFlowNode("pick", "取片", "lp.pick",
    new Dictionary<string, YuiFlowArgument>
    {
        ["lp"] = YuiFlowArgument.Literal("LP-01"),
        ["slot"] = YuiFlowArgument.FromJob("slot"),
        ["arm"] = YuiFlowArgument.Literal("Robot-01")
    });
var record = new YuiFlowNode("record", "记录", "wafer.record",
    new Dictionary<string, YuiFlowArgument>
    {
        ["waferId"] = YuiFlowArgument.FromOutput("pick", "pickedWafer")
    });
```

在执行步骤前调用 `catalog.TryResolveInputs(node, jobInputs, outputs, out var values, out var error)`，一次校验全部必需参数。运行输入和输出由应用按任务及当前轮次维护。设备确认成功后，以 `(nodeId, outputKey)` 登记结果，再推进 `YuiFlowCursor`。保存流程时，文件记录的是字面量和引用；运行时的实际 Wafer ID 由应用管理。

### 单片设备全流程

[查看节点画布](images/YuiFlowSingle.png) · [查看步骤表](images/YuiFlowSingleSteps.png)

1. 从右上角选择 **单片设备全流程**。用 **步骤表** 查看十个节点和取放位置。点击表格中的行，在右侧编辑传片参数，点 **应用属性** 后表格和画布会同步更新。
2. 连续点击 **单步**。样片 `WF-LP1-003` 从 LP1 经过 ClampAlign1、C1 和 Bonder1。停在 `Clamp_WaitFinish` 或 `Bond_WaitFinish` 时，打开 **工位已完成**，再点 **单步**。两处等待各自确认。
3. 到达结束节点后，底部显示晶圆到达 `LP2, Slot1`。这个 Demo 的 `Any` 从低到高选槽，取片时查找匹配的物料，放片时查找空槽。槽位不属于对应工位、目标槽被占或来源无匹配晶圆时，步骤会停住。
4. 点击 **保存 JSON** 保存流程配置。位置、手臂、物料和两个翻转参数在打开 JSON 时恢复。离线运行状态随 **复位** 重新初始化。

应用可用 `YuiEquipmentModule` 声明工位及合法槽号，用 `YuiEquipmentPosition` 表达精确槽位或自动选槽。把 `YuiTransferTemplate.Template` 注册到动作目录，通过 `CreateArguments` 给节点赋值，再用 `TryResolve` 取得已校验的传片请求。

```csharp
var transfer = new YuiTransferTemplate(
    new[] { new YuiEquipmentModule("LP1", 1, 25), new YuiEquipmentModule("ClampAlign1", 0, 0) },
    new[] { new YuiSelectItem("Efem1", "Efem1") },
    new[] { new YuiSelectItem("Arm2", "Arm2") },
    new[] { new YuiSelectItem("Wafer", "Wafer") });

var node = new YuiFlowNode("infeed", "LP_TO_LL", transfer.Template.Key,
    YuiTransferTemplate.CreateArguments("Efem1", "Arm2", "Wafer",
        new YuiEquipmentPosition("LP1"), new YuiEquipmentPosition("ClampAlign1", 0)));
```

`TryResolve` 校验配置和槽号范围。物料库存、设备反馈及实际调度由应用提供。

### 动作失败后重试

判断菱形的来线和 **是** 分别使用左右顶点，反向排版时镜像。**否** 使用下顶点。配置重试后，上顶点用于 **耗尽**。

1. 将动作的输出连到判断，判断的 **是** 接成功后的下一步。
2. 把判断的 **否** 接回该动作。编辑器生成虚线重试回路，默认可额外重试 3 次。选中回路线，可在属性区修改 **最多重试** 和 **延时**，再点 **应用属性**。
3. 将判断的 **耗尽** 接到失败结束或明确的恢复流程。选择 Demo 中的 **失败重试**，关闭 **检测合格** 可模拟连续失败。重试期间重新开启 **检测合格**，下一次判断通过后走成功出口。
4. 实际设备运行时，应用在判断节点确认本次动作的业务结果。使用 `YuiFlowExecution.Confirm(attempt, false)` 走重试或耗尽路线。通信超时和设备状态不明由宿主按原有故障恢复处理。

### 双片键合与 TTV

[查看节点画布](images/YuiFlowBondTtv.png) · [查看步骤表](images/YuiFlowBondTtvSteps.png)

1. 选 **双片键合与 TTV**，点 **步骤表** 查看 14 步。Sapphire 从 LP2 经 PreAligner1 进入 Bonder1，Wafer 从 LP1 经 C1 和 PreAligner1 到同一台 Bonder1。
2. 在 Demo 中，Bonder1 的 Slot0 暂存 Sapphire，Slot1 暂存 Wafer。键合完成后两片输入被消耗，生成带父片编号和键合配方的成片 `BW-001`，由 Bonder1 的 Slot0 送往 TTV。每次到夹持或键合的等待步骤，打开 **工位已完成** 后再单步。
3. 选中 **Bond_Start** 或 **TTV_Start**，在右侧改配方后点 **应用属性**。键合配方随成片记录。TTV 配方控制模拟上限，`TTV-STD` 为 8 µm，`TTV-FINE` 为 5 µm。默认测量值是 6 µm。
4. 到 **TTV_Start** 时填写测量值，打开 **工位已完成**，再点 **单步**。超限会停在检测步骤。修改测量值后重新确认，合格成片可到达 `LP3, Slot1`。
5. **保存 JSON** 保存步骤、槽位和配方选择。测量值、两片编号和成片编号属于本次预览。使用「记录晶圆」模板时，可以选择键合完成或 TTV 步骤的成片编号作为输入。

在代码中可通过 `YuiFlowArgument.FromOutput("bond-wait", "sapphireId")` 引用 Sapphire 编号。同一节点还提供 `waferId`、`bondRecipe` 和成片编号 `pickedWafer`。检测节点 `ttv-check` 在合格后提供 `ttv`、`ttvRecipe` 和 `pickedWafer`。

所有测量和上限均为 Demo 数据。设备项目需按实际工位、配方和测量反馈配置。

## 手臂取放片

在 Demo 主窗体点击 **手臂取放片**，逐步模拟 LP1 取片、手臂移动和晶圆旋转、LP2 放片。也可以用 `--robot-arm` 单独打开。

在 WinForms 设计器中，把 `YRobotArmView` 放入窗体，再把 `YWaferView` 拖入手臂容器。运行时将晶圆加入 `arm.Controls` 即可使用相同的布局。第一臂自动采用未分配给第二臂的第一个晶圆子控件。启用 `YDualArm` 后，通过 `YSecondaryWafer` 指定第二臂的晶圆，并通过 `YSecondaryMechanism`、`SetSecondaryPose` 和 `YSecondaryHasWafer` 独立配置机构、姿态和承片。Demo 可切换机构并指定用哪条手臂取放片。同一帧包含两臂的姿态和承片反馈时，用 `SetStates` 一次提交。空手时可配置是否显示承片位轮廓。移除子控件可以解除关联。

`SetPose(degrees, reach)` 一次更新手臂角度和 0–1 的伸展比例。晶圆的 `YRotationAngle` 独立设置。UI 线程上可根据应用收到的设备反馈更新这些属性。`samples/Yui.Forms.Demo/RobotArmForm.cs` 提供窗体及设计器示例。

## 晶圆视图

[查看晶圆旋转预览](images/YuiWaferView.png)

在 Demo 主窗体打开 **晶圆视图**。拖动滑块设置旋转角度，或点击 **旋转预览** 连续观察缺口。右侧可设置缺口起始方向、可见性、填充和轮廓颜色。角度以正上方为 0°，顺时针增加，旋转跨过 360° 时自动回绕。

```csharp
yuiWaferView1.YWaferColor = Color.SeaGreen;
yuiWaferView1.YBorderColor = Color.DarkGreen;
yuiWaferView1.YShowNotch = true;
yuiWaferView1.YNotchAngle = 0;
yuiWaferView1.YRotationAngle = 90;
```

可用 `YRotationAngleChanged` 监听角度变化。颜色留空时随主题切换。控件在可用区域内居中保持正圆，使用 `YPadding` 和 `YMargin` 设置间距。

## 设备监控与工序示例

在 Windows 上安装 .NET 10 SDK，然后在 `Yui.Forms` 目录运行。示例提供设备搜索、列表选择、详情联动、模拟状态切换和深浅主题切换。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -f net10.0-windows
```

在主窗体点击 **报警与工序**，可试用报警确认、日志跟随、料槽选择、工序推进和采样参数。也可以单独运行该窗口。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -f net10.0-windows -- --workstation
```

主窗体里的 **设备拓扑** 展示树表格。可以在表格上方切换 **分页**，在底部选择每页行数。右侧的 **定位光学相机** 会展开相关路径并跳到目标所在页。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -f net10.0-windows -- --topology
```

主窗体里的 **实时监控** 可以试用双序列压力趋势、15／30／60 秒窗口、单步及连续模拟采样、I/O 筛选和两联 LP 料槽。点击 **开始采样** 后再点 **暂停画面**，即可在采样继续运行时查看历史。回看时点击曲线，游标会吸附到最近的实际采样点，压力读数、设备详情、I/O 和 LP 同步显示该时刻。顶部显示暂停后新增的采样数。

回看保留暂停那一刻最近 80 条采样，实时列表继续按同样的容量滚动。回看时按 Esc 清除游标，会显示暂停时最新的一条采样。点 **返回实时** 会切到当前最新一条并清除历史游标，同时保留点位筛选、选中的 I/O 地址和 LP 槽位。**暂停采样** 单独控制模拟采样定时器。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -f net10.0-windows -- --monitoring
```

主窗体里的 **故障回放** 内置一段从压力反馈丢失到联锁阻塞、恢复和上料完成的模拟记录。拖动时间条、点击 **上一时刻** 或 **下一时刻** 可以按记录时刻查看，也可以按原始时间间隔播放或暂停。选择一条报警、报文或趋势采样点，其他视图会跳到相应时刻。压力缺失时趋势显示断点，I/O 显示未知，料槽保留当时的状态和 Wafer ID。点 **导入记录** 加载现场采集导出的 XML，或点 **内置样例** 切回模拟记录。 [文件格式和示例](device-replay.md)

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -f net10.0-windows -- --replay
```

在 **报警与工序** 的日志卡片里点 **写入一批** 可一次追加 32 条模拟日志。用 `AppendBatch` 在 UI 线程提交多条日志，控件一次更新列表并按 `MaxEntries` 保留最新条目。单条仍可调用 `Append`。

```csharp
var logView = new YLogView { MaxEntries = 2_000 };
DateTimeOffset time = DateTimeOffset.Now;
logView.AppendBatch(new[]
{
    new YuiLogEntry(time, "PLC-103 采集完成"),
    new YuiLogEntry(time.AddMilliseconds(10), "CH-02 气压低于设定值", YuiSeverity.Warning)
});
```
