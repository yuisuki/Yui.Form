# 逐控件 C# 示例

[项目主页](../README.md) · [使用手册](UserGuide.md) · [多腔体看板](ChamberGuide.md) · [流程编排与监控](FlowGuide.md) · [控件图鉴](ControlGallery.md) · [综合业务案例](ApplicationExamples.md) · [版本更新](../CHANGELOG.md)

> 本页收录**单个控件复制即用的最小 C# 示例**（统一使用 `Y` 前缀类型）。系统入门、三层架构与 60 个 `YuiIcons` 速查见 [使用手册](UserGuide.md)；多控件组合场景见 [综合业务案例](ApplicationExamples.md)。

## 用字典接入数据

```csharp
using System.Collections.Generic;

yuiSelectBox1.SetOptions(new Dictionary<string, string> { ["auto"] = "自动" });
yuiKeyValueList1.SetValues(new Dictionary<string, decimal> { ["压力"] = 42.6m });
yuiIoMonitor1.UpdateStates(new Dictionary<string, bool> { ["X001"] = true });
yuiTrendChart1.AppendSamples(sampleTime, new Dictionary<string, double> { ["pressure"] = 42.6 });
```

先定义 I/O 地址和趋势曲线键。批量更新在 UI 线程执行，搜索或分组隐藏的点位仍会保留更新后的值。

## 窗体与基础控件

### YForm

![YForm 主题窗体](images/controls/YForm.png)

**主题窗体**。用 `YThemeMode` 切换浅/深主题，`YChromeStyle = Custom` 启用 Element Plus 自绘标题栏与主题按钮，全局品牌主色可通过 `YuiTheme.ApplyPreset` / `YuiTheme.AccentColor` 一行切换。

```csharp
YuiTheme.ApplyPreset(YuiAccentPreset.Cyan); // 可选：全局切换品牌主色
var control = new YForm
{
    Text = "设备监控",
    YThemeMode = YuiThemeMode.Dark,
    YChromeStyle = YuiFormChromeStyle.Custom,
    YShowThemeToggle = true
};
control.Controls.Add(new YButton { Text = "打开监控", YIcon = YuiIconKind.Play, Location = new Point(24, 64) });
```

### YCard

![YCard 圆角卡片](images/controls/YCard.png)

**圆角卡片**。用 `Padding` 设置内容留白，卡片内可放 WinForms 原生控件或 Yui.Forms 控件。`YAspectRatio` 可约束停靠填充的内容。

```csharp
var control = new YCard { YRadius = 16, YShowBorder = true, Padding = new Padding(16) };
control.Controls.Add(new Label { Dock = DockStyle.Top, Text = "检测概况" });
control.Controls.Add(new Label { Dock = DockStyle.Bottom, Text = "本班已完成 128 片" });
```

### YButton

![YButton 样式按钮](images/controls/YButton.png)

**样式按钮**。用 `YVariant` 设置样式，`YIcon` / `YIconPosition` 内嵌矢量图标，`YLoading` 开启旋转加载环并自动拦截重复点击。

```csharp
var control = new YButton
{
    Text = "保存设置",
    YVariant = YuiButtonVariant.Primary,
    YIcon = YuiIconKind.Save,
    YIconPosition = YuiButtonIconPosition.Left
};
control.Click += async (_, _) =>
{
    control.YLoading = true;
    await Task.Delay(800);
    control.YLoading = false;
};
```

### YTextBox

![YTextBox 文本输入](images/controls/YTextBox.png)

**文本输入**。单行模式原生支持 `YPrefixIcon`（前置图标）、`YClearable`（右侧一键清空 `×`）与 `YShowPasswordToggle`（密码明文切换眼睛），可用 `YInputState` 标示警告或错误。

```csharp
var search = new YTextBox
{
    YVariant = YuiInputVariant.Outlined,
    YPrefixIcon = YuiIconKind.Search,
    YClearable = true,
    YPlaceholderText = "输入设备地址",
    Text = "192.168.1.10"
};

var password = new YTextBox
{
    YPrefixIcon = YuiIconKind.Lock,
    YShowPasswordToggle = true,
    UseSystemPasswordChar = true
};
```

### YSwitch

![YSwitch 开关](images/controls/YSwitch.png)

**开关**。用 `Checked` 读取或设置开关状态，用 `CheckedChanged` 监听变化。

```csharp
var control = new YSwitch { Text = "启用日志", Checked = true };
control.CheckedChanged += (_, _) => System.Diagnostics.Debug.WriteLine(control.Checked);
```

### YStatusBadge

![YStatusBadge 状态徽标](images/controls/YStatusBadge.png)

**状态徽标**。同时设置文字和状态色，可用 `YTone` 在正常、警告、故障等样式间切换。

```csharp
var control = new YStatusBadge { Text = "设备在线", YTone = YuiStatusTone.Success };
```

### YNumericUpDown

![YNumericUpDown 数值输入](images/controls/YNumericUpDown.png)

**数值输入**。用原生 `Minimum`、`Maximum` 和 `Increment` 设置范围与步长，业务值从 `Value` 获取。

```csharp
var control = new YNumericUpDown
{
    Minimum = 50, Maximum = 5000, Increment = 50, Value = 500
};
```

### YSelectBox

![YSelectBox 键值选择框](images/controls/YSelectBox.png)

**键值选择框**。显示文字可以改名或翻译。通过 `SelectedKey` 将稳定键交给业务代码。

```csharp
var control = new YSelectBox();
control.SetItems(new[]
{
    new YuiSelectItem("auto", "自动模式"), new YuiSelectItem("manual", "手动模式")
});
control.SelectedKey = "auto";
```

### YSearchBox

![YSearchBox 搜索输入](images/controls/YSearchBox.png)

**搜索输入**。`TextChanged` 适合即时筛选，`SearchRequested` 在输入区按 Enter 时触发。

```csharp
var control = new YSearchBox { YPlaceholderText = "搜索地址或名称", Text = "PLC-01" };
control.SearchRequested += (_, _) => System.Diagnostics.Debug.WriteLine(control.Text);
```

### YProgressBar

![YProgressBar 工序进度条](images/controls/YProgressBar.png)

**工序进度条**。进度范围为 0 到 100。`Text` 可显示工序名，用 `YShowPercentage` 控制百分比。

```csharp
var control = new YProgressBar { Text = "光学检测", YValue = 64, YShowPercentage = true };
```

## 数据展示与筛选

### YDataGridView

![YDataGridView 数据表格](images/controls/YDataGridView.png)

**数据表格**。按标准 `DataGridView` 的方式绑定数据或添加行。可用 `YHoverBackColor` 和 `YSelectedBackColor` 分别设置悬停色和选中色。

```csharp
var control = new YDataGridView { YHighlightHoveredRow = true };
control.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
control.Columns.Add("device", "设备");
control.Columns.Add("status", "状态");
control.Rows.Add("PLC-01", "在线");
control.Rows.Add("PLC-02", "待检查");
control.Rows.Add("VISION-01", "在线");
```

按业务键绑定选择时，可使用 `YTreeGrid.SelectedNodeId`、`YIoMonitor.SelectedAddress`、`YStepTimeline.SelectedStepId`、`YInterlockPanel.SelectedConditionId`、`YRecipeCompare.SelectedDifferenceKey`、`YLoadPortMap.SelectedSlotAddress` 和 `YHexView.SelectedFrameNumber`。这些属性支持 WinForms 的 `OnPropertyChanged` 双向绑定，设为 `null` 可清除选择。

### YPager

![YPager 分页条](images/controls/YPager.png)

**分页条**。在 `PageChanged` 中读取 `FirstItemIndex` 和 `YPageSize`，从内存或数据源取当前页。

```csharp
var control = new YPager { YPageSizeText = "每页行数", YTotalItems = 126 };
control.SetPageSizes(10, 25, 50);
control.YPageSize = 25;
```

### YDateRangePicker

![YDateRangePicker 日期区间](images/controls/YDateRangePicker.png)

**日期区间**。用 `ApplyPreset` 选择快捷时段，或监听 `RangeChanged` 以提交控件上选定的时段。

```csharp
var control = new YDateRangePicker
{
    YStartText = "开始", YEndText = "结束", YApplyText = "应用"
};
control.SetPresetText(YuiDateRangePreset.Last24Hours, "最近 24 小时");
control.ApplyPreset(YuiDateRangePreset.Last24Hours);
```

### YKeyValueList

![YKeyValueList 键值详情列表](images/controls/YKeyValueList.png)

**键值详情列表**。`SetItems` 按顺序替换整份详情，名称、值和单位可分别提供。

```csharp
var control = new YKeyValueList();
control.SetItems(new[]
{
    new YuiKeyValueItem("腔体压力", "42.6", "kPa"),
    new YuiKeyValueItem("采样间隔", "500", "ms"),
    new YuiKeyValueItem("当前配方", "标准配方")
});
```

### YParameterEditor

![YParameterEditor 参数编辑器](images/controls/YParameterEditor.png)

**参数编辑器**。`SetFields` 定义表单。用 `TryGetChanges` 校验草稿并获取差异，由业务代码确认后调用 `AcceptChanges` 更新基线。

```csharp
var control = new YParameterEditor();
control.SetFields(new[]
{
    YuiParameterField.Number("interval", "采样间隔", 500m, 50m, 5000m, unit: "ms"),
    YuiParameterField.Text("recipe", "配方名称", "标准配方", required: true),
    YuiParameterField.Toggle("logging", "记录日志", true)
});
```

### YRecipeCompare

![YRecipeCompare 配方差异](images/controls/YRecipeCompare.png)

**配方差异**。`SetRecipes` 比较字段键、类型和单位匹配的两份配方，也可用 `SetChanges` 展示参数编辑器的待应用改动。

```csharp
var control = new YRecipeCompare();
control.SetHeadings("参数", "原值", "新值", "单位");
control.SetRecipes(
    new[] { YuiParameterField.Number("interval", "采样间隔", 500m, 50m, 5000m, unit: "ms") },
    new[] { YuiParameterField.Number("interval", "采样间隔", 750m, 50m, 5000m, unit: "ms") });
```

## 报警与通讯工序

### YAlarmList

![YAlarmList 报警列表](images/controls/YAlarmList.png)

**报警列表**。用 `SetAlarms` 提交报警快照。可用 `SetFilter` 筛选，或用 `AttachPager` 连接独立分页条。设备历史库可用 `YuiAlarmPaging` 接收日期、等级、来源、确认状态和页码，然后提交当页记录和匹配总数。外部记录需提供稳定 ID，查询完成后在 WinForms UI 线程回传结果。

```csharp
var control = new YAlarmList();
control.SetAlarms(new[]
{
    new YuiAlarm(DateTimeOffset.Now, YuiSeverity.Warning, "PLC-01", "气压低于设定值"),
    new YuiAlarm(DateTimeOffset.Now, YuiSeverity.Info, "VISION", "相机已就绪", acknowledged: true)
});
```

### YLogView

![YLogView 运行日志](images/controls/YLogView.png)

**运行日志**。连续采集可用 `AppendBatch` 批量追加。日志达到 `YMaxEntries` 后会从最早一条开始淘汰。

如果日志格式固定，应用可按当前字体和 DPI 计算最长行的宽度，再给 WinForms `HorizontalExtent` 设置相应像素值。这样批量淘汰时可跳过自动测量。消息长度浮动时可使用默认的自动宽度。批量新增和淘汰的消息都短于当前滚动范围时，控件会复用已测得的宽度。

```csharp
var control = new YLogView { YMaxEntries = 500 };
control.Append("PLC-01 已建立连接");
control.Append("采样任务启动");
control.Append("接收响应超时", YuiSeverity.Warning);
```

以下示例适用于格式固定、最长行已知的采集日志。测量文本要包含 `AppendBatch` 添加的时间戳、级别和空格，并按应用允许的最长内容取样。字体和显示器 DPI 变化时重新测量。

```csharp
var log = new YLogView { YMaxEntries = 2000 };

void UpdateLogWidth(object? sender, EventArgs e)
{
    if (!log.IsHandleCreated) return;

    const string widestRow = "23:59:59.999  [ERROR]  PLC-10  Simulated log 88888888";
    using var device = log.CreateGraphics();
    log.HorizontalExtent = TextRenderer.MeasureText(device, widestRow, log.Font, Size.Empty,
        TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
}

log.HandleCreated += UpdateLogWidth;
log.FontChanged += UpdateLogWidth;
log.DpiChangedAfterParent += UpdateLogWidth;
```

### YConnectionStatus

![YConnectionStatus 连接状态](images/controls/YConnectionStatus.png)

**连接状态**。用 `SetState` 设置连接反馈和最后收包时间，或绑定 `ReportedStatus`。达到 `YStaleAfter` 后，在线状态会显示为过期。

```csharp
var control = new YConnectionStatus { YStaleAfter = TimeSpan.FromSeconds(10) };
control.SetStateText(YuiConnectionState.Online, "在线");
control.SetState(YuiConnectionState.Online, DateTimeOffset.Now, "PLC-01");
```

### YHexView

![YHexView 十六进制报文](images/controls/YHexView.png)

**十六进制报文**。追加原始收发字节后，可按报文序号或字节偏移定位，使用 `GetSelectedHex` 取出选中帧。

```csharp
var control = new YHexView { YMaxFrames = 256 };
control.TryAppendReceived(new byte[] { 0x01, 0x03, 0x04, 0x00, 0x2A, 0x00, 0x64 }, "读取响应");
```

### YReplayTimeline

将按时间升序排列的记录时间传给 `SetTimeline`。应用可以使用 `SelectedIndex` 主动定位，也可以监听 `SelectedIndexChanged`，把 `SelectedTime` 同步给趋势图或事件列表。

```csharp
var timeline = new YReplayTimeline { Dock = DockStyle.Top };
timeline.SetTimeline(orderedTimestamps);
timeline.SelectedIndexChanged += (_, _) => ShowRecord(timeline.SelectedIndex);
```

需要回放时，应用在 `PlaybackRequested` 中启动或暂停自己的计时器，并通过 `IsPlaying` 更新按钮。实时监控的暂停回看可设置 `YShowPlayback = false`，保留定位与前后步进。

可在 `SetTimeline` 之后调用 `SetMarkers` 添加报警或通讯标记。相同记录序号的事件会合并显示。点击单个标记可直接跳转，点击密集标记会打开可滚动的事件列表，显示附近事件的类别、时间和记录序号。时间滑块聚焦后也可按 Ctrl 加左右方向键逐个定位事件。更换记录会清除上一份记录的标记。

### YStepTimeline

![YStepTimeline 工序步骤](images/controls/YStepTimeline.png)

**工序步骤**。用稳定 ID 组织步骤。通过 `TryUpdateStep` 更新单步状态，或按 ID 定位。

```csharp
var control = new YStepTimeline();
control.SetHeadings("序号", "工序", "状态");
control.SetStateText(YuiStepState.Completed, "完成");
control.SetStateText(YuiStepState.Running, "执行中");
control.SetStateText(YuiStepState.Queued, "排队中");
control.SetSteps(new[]
{
    new YuiStep("load", "载具上料", YuiStepState.Completed),
    new YuiStep("inspect", "视觉检测", YuiStepState.Running, "正在采集图像"),
    new YuiStep("sort", "结果分类")
});
```

### YInterlockPanel

![YInterlockPanel 联锁状态面板](images/controls/YInterlockPanel.png)

**联锁状态面板**。显示设备控制器或应用已经得出的联锁状态和原因，可用 `AttentionCount` 汇总需关注的项目。

```csharp
var control = new YInterlockPanel();
control.SetHeadings("联锁条件", "状态", "原因");
control.SetStateText(YuiInterlockState.Blocked, "阻塞");
control.SetStateText(YuiInterlockState.Satisfied, "满足");
control.SetConditions(new[]
{
    new YuiInterlockCondition("guard", "防护门", YuiInterlockState.Blocked, "门未闭合"),
    new YuiInterlockCondition("vision", "相机联机", YuiInterlockState.Satisfied)
});
```

## 上位机状态与料槽

### YAxisView

![YAxisView 轴位置视图](images/controls/YAxisView.png)

**轴位置视图**。用 `SetTravelRange` 设置行程，通过 `ReportedPosition` 绑定设备回传，或直接给 `YPosition` 赋值。`AnimateTo` 可用于演示画面的伸缩动画。

```csharp
var control = new YAxisView { YAxisName = "Z 顶针", YUnit = "mm", YShowBorder = true };
control.SetTravelRange(0, 12);
control.YPosition = 7.5;
```

### YSlotMap

![YSlotMap 单载具槽位图](images/controls/YSlotMap.png)

**单载具槽位图**。用 `YColumnCount` 设置网格列数，或将 `YLayoutMode` 设为 `Vertical`。槽位从 1 开始，`SlotInvoked` 在每次激活时触发。

```csharp
var control = new YSlotMap { YSlotCount = 6, YColumnCount = 3 };
control.SetStatusCaption(YuiSlotStatus.Ready, "就绪");
control.SetStatusCaption(YuiSlotStatus.Processing, "处理中");
control.SetStatusCaption(YuiSlotStatus.Completed, "完成");
control.SetStatusCaption(YuiSlotStatus.Empty, "空");
control.SetSlotStatus(1, YuiSlotStatus.Ready);
control.SetSlotStatus(2, YuiSlotStatus.Processing);
control.SetSlotStatus(3, YuiSlotStatus.Completed);
```

### YLoadPortMap

![YLoadPortMap 竖向多联 LP](images/controls/YLoadPortMap.png)

**竖向多联 LP**。用 `YPortCount` 设置并排联数。`SetPortSlotCount` 可覆盖某联的槽数，`SetSlot` 可写入单槽状态和 Wafer ID。

```csharp
var control = new YLoadPortMap
{
    YPortCount = 2, YSlotCount = 5, YDisplayMode = YuiSlotDisplayMode.NumberAndWaferId
};
control.SetPortTitle(1, "LP-01");
control.SetPortTitle(2, "LP-02");
control.SetSlot(1, 5, YuiSlotStatus.Ready, "WF-01-005");
control.SetSlot(1, 3, YuiSlotStatus.Processing, "WF-01-003");
control.SetSlot(2, 4, YuiSlotStatus.Completed, "WF-02-004");
control.SelectSlot(2, 4);
```

### YTrendChart

![YTrendChart 实时趋势](images/controls/YTrendChart.png)

**实时趋势**。用 `SetSeries` 定义曲线后，按时间顺序追加数据。用 `null` 表示缺测，可暂停画面回看并用游标读取样本。

```csharp
var control = new YTrendChart { YTimeWindow = TimeSpan.FromSeconds(30) };
control.SetSeries(new YuiTrendSeries("pressure", "腔体压力"));
var start = DateTimeOffset.Now.AddSeconds(-21);
double[] samples = { 40.8, 41.0, 41.5, 40.9, 42.6, 41.8, 42.0, 43.2 };
for (int i = 0; i < samples.Length; i++)
    control.Append("pressure", start.AddSeconds(i * 3), samples[i]);
```

### YIoMonitor

![YIoMonitor I/O 监视](images/controls/YIoMonitor.png)

**I/O 监视**。以地址读取或更新点位。状态为 `true`、`false` 或 `null`，对应开启、关闭和未知。

```csharp
var control = new YIoMonitor();
control.SetHeadings("地址", "信号", "方向", "状态");
control.SetStateLabels("开启", "关闭", "未知");
control.SetPoints(new[]
{
    new YuiIoPoint("X01", "上料请求", YuiIoDirection.Input, true),
    new YuiIoPoint("X02", "托盘到位", YuiIoDirection.Input, null),
    new YuiIoPoint("Y01", "电磁阀", YuiIoDirection.Output, false)
});
```

### YTowerLight

![YTowerLight 三色塔灯](images/controls/YTowerLight.png)

可绑定 `Lights`，类型为 `(bool? Red, bool? Amber, bool? Green)`。绑定值和 `SetLights` 都以整组灯态更新。

**三色塔灯**。用三路独立反馈更新红、黄、绿灯。每路传 `null` 表示反馈未知。

```csharp
var control = new YTowerLight();
control.SetLabels("故障", "注意", "运行");
control.SetStateLabels("亮", "灭", "未知");
control.SetLights(red: false, amber: null, green: true);
```

### YRobotArmView

**手臂取放片**。将 `YWaferView` 放入手臂控件，晶圆会跟随承片位。手臂角度和伸展量由应用传入，晶圆可独立显示自己的缺口角度。空手状态会隐藏晶圆，并可显示承片位轮廓。

```csharp
var arm = new YRobotArmView { Dock = DockStyle.Fill };
var wafer = new YWaferView { YPadding = new Padding(2) };
arm.Controls.Add(wafer);

// 在 UI 线程上根据设备反馈更新显示。
arm.SetPose(degrees: 90, reach: 0.75);
wafer.YRotationAngle = 15;
arm.YHasWafer = true;
```

在 WinForms 设计器中可将晶圆直接拖入手臂容器。用 `YMechanism` 选择伸缩式、SCARA 或蛙腿式。启用 `YDualArm` 后，第二臂可独立设置机构、姿态和承片状态。

```csharp
var secondWafer = new YWaferView();
arm.Controls.Add(secondWafer);
arm.YSecondaryWafer = secondWafer;
arm.YMechanism = YRobotArmMechanism.Scara;
arm.YSecondaryMechanism = YRobotArmMechanism.FrogLeg;
arm.YDualArm = true;
arm.SetStates(
    new YRobotArmState(degrees: 90, reach: 0.75, hasWafer: false),
    new YRobotArmState(degrees: 270, reach: 0.6, hasWafer: true));
```

第一臂使用未分配给第二臂的第一个晶圆子控件。设计器里通过 `YSecondaryWafer` 指定第二臂的晶圆子控件，下拉列表只列出当前机器人里的晶圆。同一次采样包含两臂的姿态和承片反馈时，在 UI 线程调用 `SetStates`。任一臂的姿态无效时，控件保留两臂的上一帧。仅更新姿态时可调用 `SetPoses`。四个角度和伸展属性都支持 WinForms 数据绑定，并提供对应的 `Changed` 事件。关闭双臂显示会保留第二臂的配置和承片状态。Demo 的「双臂有片预览」可检查两片晶圆是否同时显示，在其中打开「重叠预览」可检查承片位提示。选择执行手臂后可用「连续预览」观察取片、缩回转向和放片。两条手臂都使用 0° 朝上、顺时针为正的角度约定。应用可以独立设置每片晶圆的缺口方向。

### YWaferView

![YWaferView 晶圆视图](images/controls/YWaferView.png)

**晶圆视图**。默认显示缺口。角度 0° 朝上，正值顺时针旋转，缺口跟随晶圆转动。将设备回传的角度在 UI 线程赋给 `YRotationAngle` 即可更新画面。

```csharp
var control = new YWaferView
{
    YWaferColor = Color.LightSteelBlue,
    YShowNotch = true,
    YNotchAngle = 0,
    YRotationAngle = 90
};
```

## 导航与反馈

### YTabControl

**现代扁平选项卡**。支持 `Line`、`Card`、`Pill` 三种样式和 `Top` / `Left` 两种排列，支持矢量图标（`YuiIconKind`）、红点/数量徽标与键盘导航。

```csharp
var tabs = new YTabControl { Dock = DockStyle.Fill, YTabStyle = YuiTabStyle.Line };
tabs.SetTabs(new[]
{
    new YuiTabItem("monitor", "实时监控", YuiIconKind.Activity, monitorPanel),
    new YuiTabItem("alarms", "未确认报警", YuiIconKind.Bell, alarmPanel, badgeText: "3", badgeSeverity: YuiSeverity.Error)
});
tabs.SetBadge("alarms", "5", YuiSeverity.Error);
```

### YNavMenu

**可折叠侧边导航栏**。支持分组折叠、前置矢量图标、展开/窄栏居中图标切换（`YCollapsed`）、权限禁用态与徽标提示，适用于多工位上位机主框架。

```csharp
var nav = new YNavMenu { Dock = DockStyle.Left, YExpandedWidth = 200 };
nav.SetItems(new[]
{
    new YuiNavItem("overview", "设备总览", YuiIconKind.Home, "运行监控", "总"),
    new YuiNavItem("alarms", "报警历史", YuiIconKind.Bell, "运行监控", "报", badgeText: "2"),
    new YuiNavItem("motion", "伺服调试", YuiIconKind.Sliders, "设备维护", "轴")
});
nav.SelectedItemChanged += (_, _) => SwitchPage(nav.SelectedKey);
```

### YToast

**非阻塞消息提示条**。不抢焦点、不阻塞 UI 线程，支持自动堆叠、悬停暂停关闭，并自动同步宿主 `YForm` 的浅/深主题。

```csharp
YToast.Success(this, "配方已成功下发至腔室 A");
YToast.Warning(this, "LP-02 载具门未锁紧", position: YuiToastPosition.TopRight);
```

### YDialog

**主题化模态弹窗**。提供 `Alert`、`Confirm`、`ConfirmDanger`（支持强制关键字二次输入防误触）与 `Prompt`（支持密码与校验提示）。

```csharp
if (YDialog.ConfirmDanger(this, "将清空当前批次映射数据。", requireInput: "RESET"))
{
    ResetBatchMap();
}
```

## 半导体晶圆图与料盘

### YWaferMap

**Die 级半导体晶圆图**。离屏位图缓存支持数万颗 Die 流畅缩放平移，内置 Bin 色表与良率统计、十字准星与 Shift 框选。

```csharp
var waferMap = new YWaferMap { Dock = DockStyle.Fill, YNotchAngle = 180 };
waferMap.SetBins(new[]
{
    new YuiWaferBin(1, "PASS", Color.ForestGreen, isGood: true),
    new YuiWaferBin(2, "NG", Color.Crimson)
});
waferMap.SetMap(24, 24, dies);
waferMap.UpdateDie(10, 12, 1);
```

### YTrayMap

**二维矩阵料盘图（JEDEC Tray / 治具盘）**。单 HWND 纯自绘，支持行列标头、蛇形/逐行拾放路径、当前光标高亮与拖拽框选。

```csharp
var tray = new YTrayMap { Dock = DockStyle.Fill, YPathOrder = YuiTrayPathOrder.Serpentine };
tray.SetDimensions(8, 12);
tray.FillState(YuiTrayCellState.Pending);
tray.SetActiveCell(2, 4);
```

## 视觉视口与伺服点动

### YVisionView

**工业相机 / AOI 图像视口**。支持鼠标中心缩放、右键平移、实时像素坐标与灰度探测、矢量检测框叠加与矩形/圆形/旋转矩形交互式 ROI。

```csharp
var vision = new YVisionView
{
    Dock = DockStyle.Fill,
    YShowRoi = true,
    YRoiShape = YuiVisionRoiShape.RotatedRectangle,
    YRoiAngle = 15f
};
vision.SetImage(cameraFrame, takeOwnership: true);
vision.SetOverlays(new[]
{
    new YuiVisionOverlay("mark", new RectangleF(120, 80, 60, 60), YuiVisionOverlayKind.CrossMark, "Mark OK")
});
vision.RoiChanged += (_, e) => UpdateInspectionRoi(e.Bounds, e.Shape, e.Angle);
```

### YMotionJogPanel

**伺服轴点动与回零控制面板**。集成使能、回零、清报警、限位灯、定长步进与连续点动，并在失焦、窗口失活、报警或限位时强制触发 `JogStopRequested`。

```csharp
var jog = new YMotionJogPanel { YAxisName = "X 轴", YUnit = "mm", YSpeedPercent = 30 };
jog.UpdateFeedback(new YuiAxisFeedback(12.500, servoEnabled: true, homed: true));
jog.JogStartRequested += (_, e) => motionCard.StartJog(e.Direction, e.SpeedPercent);
jog.JogStopRequested += (_, _) => motionCard.StopAxis();
```

## 热工温区、真空仪表与触控键盘

### YThermalZoneBar

**多温区 SV/PV 偏差棒图**。支持 1~32 路温区，虚线标注设定值 SV，柱体按偏差自动切换正常/警戒/报警色。

```csharp
var zones = new YThermalZoneBar { Dock = DockStyle.Fill, YMinimum = 0, YMaximum = 300 };
zones.SetZones(new[]
{
    new YuiThermalZone("z1", "Z1", 200, 199.8),
    new YuiThermalZone("z2", "Z2", 240, 246.5)
});
zones.UpdateZone("z1", 200.2);
```

### YGauge

**现代弧形仪表**。支持线性刻度和面向高真空腔室的对数（`log10`）刻度。

```csharp
var vacuum = new YGauge { YTitle = "主腔室真空度", YUnit = "Torr" };
vacuum.SetRange(1e-7, 760d, logarithmic: true);
vacuum.YWarningThreshold = 1e-3;
vacuum.YAlarmThreshold = 1d;
vacuum.YValue = 2.4e-5;
```

### YSoftKeypad

**工控触摸屏数字键盘**。提供 4×4 大按键与范围/小数位校验，可一行代码挂载到 `YNumericUpDown`。

```csharp
YSoftKeypad.Edit(temperatureNumericUpDown, "设定目标温度", "°C");
```


---

## Element Plus 1.0 全套通用组件示例

### YPage

```csharp
var page = new YPage
{
    Dock = DockStyle.Fill,
    YShowHeader = true,
    YPageTitle = "工艺总览",
    YPageSubtitle = "自动继承主窗体主题与进出生命周期",
    YPadding = new Padding(16)
};
page.PageEntered += (_, _) => page.ShowToast("进入工艺总览页");
```

### YModalForm

```csharp
using var modal = new YModalForm
{
    Text = "编辑工艺参数",
    ClientSize = new Size(420, 260),
    YShowFooter = true,
    YConfirmText = "保存配置"
};
modal.ConfirmClosing += (_, e) => { /* 校验失败设 e.Cancel = true */ };
if (modal.ShowDialogOn(this) == DialogResult.OK)
    YToast.Success(this, "配置已保存");
```

### YCheckBox

```csharp
var chk = new YCheckBox { Text = "启用自动对位", YChecked = true, YBorder = true, YThreeState = true };
chk.CheckStateChanged += (_, _) => Text = chk.YCheckState.ToString();
```

### YRadioButton

```csharp
var r1 = new YRadioButton { Text = "单步模式", YGroupName = "mode", YChecked = true };
var r2 = new YRadioButton { Text = "连续模式", YGroupName = "mode", YBorder = true };
```

### YSegmented

```csharp
var seg = new YSegmented { YItems = ["日常", "维护", "工程"], YSelectedIndex = 0 };
seg.SelectedIndexChanged += (_, _) => YToast.Info(this, $"已切换至：{seg.SelectedValue}");
```

### YSlider

```csharp
var slider = new YSlider { YMinimum = 0, YMaximum = 100, YStep = 10, YValue = 60, YShowStops = true };
slider.ValueChanged += (_, _) => Text = $"设定值：{slider.YValue}%";
```

### YAlert

```csharp
var alert = new YAlert
{
    Dock = DockStyle.Top,
    YAutoHeight = true,
    YType = YuiAlertType.Success,
    YTitle = "工艺参数校验通过",
    YDescription = "所有温区与真空联锁均在设定范围内，\r\n可以安全启动批次生产。"
};
```

### YDivider

```csharp
var divider = new YDivider { Dock = DockStyle.Top, Text = "基础参数", YContentPosition = YuiDividerContentPosition.Left, YDashed = true };
```

### YTag

```csharp
var tag = new YTag { Text = "键合腔 CH-A", YType = YuiTagType.Success, YRound = true, YClosable = true };
tag.Closed += (_, _) => YToast.Info(this, "标签已关闭");
```

### YCollapse

```csharp
var collapse = new YCollapse { Dock = DockStyle.Fill, YAccordion = true };
collapse.SetItems([
    new YuiCollapseItem("p1", "温区设定", "1~4 温区目标 265°C，偏差容限 ±1.5°C。", expanded: true),
    new YuiCollapseItem("p2", "真空联锁", "高真空阈值 5E-5 Torr，低于阈值允许加热。")
]);
```

### YEmpty

```csharp
var empty = new YEmpty { Dock = DockStyle.Fill, YDescription = "暂无历史报警", YActionText = "重新查询" };
empty.ActionClick += (_, _) => YToast.Info(this, "正在刷新...");
```

### YLoadingOverlay

```csharp
var loading = new YLoadingOverlay { Dock = DockStyle.Fill, YLoading = true, YText = "正在同步 PLC 寄存器..." };
```

### YBadge

```csharp
var badge = new YBadge { YValue = 128, YMax = 99, YType = YuiTagType.Danger };
```

### YDrawer / YNotification / YTooltip

```csharp
// 侧边抽屉
using var body = new Label { Text = "抽屉内容区", Dock = DockStyle.Fill };
YDrawer.Show(this, "腔室参数抽屉", body, YuiDrawerDirection.Right, drawerSize: 360);

// 堆叠通知卡片（支持后台线程 Post）
YNotification.Post(this, "批次完成", "LOT-2604 全部 25 片已完成键合。", YuiAlertType.Success);

// 圆角气泡提示
YTooltip.SetTip(myButton, "点击下发工艺配方至设备");
```

### YDropdown

```csharp
var dropdown = new YDropdown { Text = "批量操作", YVariant = YuiButtonVariant.Primary, YItems = ["导出配置", "恢复默认", "清空"] };
dropdown.ItemClicked += (_, e) => YToast.Info(this, $"执行：{e.Text}");
```

### YBreadcrumb

```csharp
var breadcrumb = new YBreadcrumb { YItems = ["首页", "工艺配置", "腔室 A"], YSeparator = "/" };
breadcrumb.ItemClicked += (_, e) => YToast.Info(this, $"跳转到：{e.Text}");
```

### YSteps

```csharp
var steps = new YSteps { Dock = DockStyle.Top, YSteps = ["载片准备", "真空抽气", "工艺键合", "冷却出片"], YActiveStep = 2 };
```

### YTimePicker

```csharp
var timePicker = new YTimePicker { YValue = new TimeSpan(9, 30, 0), YShowSeconds = true };
timePicker.ValueChanged += (_, _) => Text = timePicker.YValue.ToString();
```

### YColorPicker

```csharp
var colorPicker = new YColorPicker { YColor = Color.FromArgb(64, 158, 255), YShowAlpha = true };
colorPicker.ColorChanged += (_, _) => BackColor = colorPicker.YColor;
```

### YCascader

```csharp
var cascader = new YCascader { Width = 260 };
cascader.SelectionChanged += (_, _) => YToast.Info(this, cascader.YSelectedPath);
```

### YFilePicker

```csharp
var filePicker = new YFilePicker { Dock = DockStyle.Top, YFilter = "配方文件 (*.json)|*.json|所有文件 (*.*)|*.*" };
filePicker.FilesSelected += (_, _) => YToast.Success(this, $"已选择：{filePicker.YSelectedPath}");
```

### YTree

```csharp
var tree = new YTree { Dock = DockStyle.Fill, YShowCheckBox = true };
tree.YFilterText = "配方";
```

### YTransfer

```csharp
var transfer = new YTransfer { Dock = DockStyle.Fill, YLeftTitle = "待选通道", YRightTitle = "已启用通道" };
transfer.TransferChanged += (_, _) => YToast.Info(this, $"已选 {transfer.GetSelectedKeys().Count} 路");
```

### YSplitter

```csharp
var splitter = new YSplitter { Dock = DockStyle.Fill, YOrientation = Orientation.Vertical, YSplitterDistance = 240 };
splitter.Panel1.Controls.Add(new YTree { Dock = DockStyle.Fill });
splitter.Panel2.Controls.Add(new YTransfer { Dock = DockStyle.Fill });
```

### YChamberView

```csharp
var pm1 = new YChamberView
{
    Size = new Size(340, 260),
    YChamberName = "PM-1 键合腔",
    YPreset = YuiChamberPreset.Bonding,
    YStaleAfterSeconds = 5
};
pm1.ChamberDoubleClicked += (_, _) => pm1.OpenAssemblerDialog(this);
pm1.PostSnapshot(new YuiChamberSnapshot
{
    State = YuiChamberState.Running,
    TemperatureC = 265.0,
    PressureTorr = 3.2e-5,
    HasWafer = true,
    WaferId = "W08",
    RecipeStep = "Step 3/5 · 键合",
    Progress = 68,
    ExtraMetric = "22.4 kN"
}.WithActuator("Z1", 12.0).WithValve("SV-1", 0.0));
```

### YChamberPanel

```csharp
var panel = new YChamberPanel
{
    Size = new Size(420, 420),
    YChamberName = "键合腔 PM-1",
    YLayoutMode = YuiChamberLayoutMode.Stack
};
panel.Controls.AddRange([
    new YAxisModule { YModuleKey = "Z1", YAxisName = "Z 顶针轴", YAxisRange = "0,50", Height = 94 },
    new YThermalModule { YModuleKey = "HZ-1", YZoneName = "主加热盘", Height = 72 },
    new YVacuumModule { YModuleKey = "VAC-1", YGaugeName = "腔室真空计", Height = 76 },
    new YValveModule { YModuleKey = "SV-1", YValveName = "传片门阀", Height = 48 }
]);
panel.BindChamber(pm1); // 自动将 pm1 的快照实时同步到右侧各模组
```

### YAxisModule

```csharp
var axis = new YAxisModule { YModuleKey = "X1", YAxisName = "X 龙门轴", YAxisRange = "0,300", Height = 96 };
axis.PostFeedback(new YuiAxisFeedback(124.85, servoEnabled: true, homed: true), target: 180.0);
axis.MoveRequested += (_, e) => { /* 下发点动/步进命令到运动控制卡 */ };
```

### YThermalModule

```csharp
var thermal = new YThermalModule { YModuleKey = "HZ-1", YZoneName = "主加热盘", Height = 74 };
thermal.PostTelemetry(264.8, 265.0, 42, isHeating: true);
thermal.ToggleHeatRequested += (_, _) => { /* 切换温控器启停 */ };
```

### YVacuumModule

```csharp
var vacuum = new YVacuumModule { YModuleKey = "VAC-1", YGaugeName = "腔室真空计", Height = 78 };
vacuum.PostPressure(3.2e-5, isPumping: false);
vacuum.PumpRequested += (_, _) => { /* 启动抽真空 */ };
vacuum.VentRequested += (_, _) => { /* 启动 N2 破空 */ };
```

### YValveModule

```csharp
var valve = new YValveModule { YModuleKey = "SV-1", YValveName = "传片门阀", Height = 48 };
valve.PostState(openSensor: false, closeSensor: true);
valve.OpenRequested += (_, _) => { /* 打开门阀 */ };
valve.CloseRequested += (_, _) => { /* 关闭门阀 */ };
```
