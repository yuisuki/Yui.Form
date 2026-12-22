# Yui.Forms 使用手册

[项目主页](../README.md) · [多腔体看板](ChamberGuide.md) · [流程编排与监控](FlowGuide.md) · [树表与平面表](examples/tree-grid-table.md) · [控件图鉴](ControlGallery.md) · [逐控件示例](ControlExamples.md) · [综合业务案例](ApplicationExamples.md) · [版本更新](../CHANGELOG.md)

> 本手册面向初次接入与日常开发，按**「安装起步 → 三层架构 → 主题换肤 → 矢量图标 → 后台线程规范 → 专题直达 → 常见问题」**组织。需要查单个控件的最小代码请看 [逐控件 C# 示例](ControlExamples.md)，需要看真实渲染图请看 [控件图鉴](ControlGallery.md)。

## 目录

- [1. 安装与快速开始](#1-安装与快速开始)
- [2. 三层应用架构：YForm / YPage / YModalForm](#2-三层应用架构yform--ypage--ymodalform)
- [3. 主题模式、全局换主色与高 DPI 规范](#3-主题模式全局换主色与高-dpi-规范)
- [4. 零依赖矢量图标体系（YuiIcons 与 4 大高频控件）](#4-零依赖矢量图标体系yuiicons-与-4-大高频控件)
- [5. 后台线程安全推送规范（Post* 全家桶）](#5-后台线程安全推送规范post-全家桶)
- [6. 核心专题导航](#6-核心专题导航)
- [7. 常见问题排查](#7-常见问题排查)
- [8. 问题反馈与联系作者](#8-问题反馈与联系作者)

---

## 1. 安装与快速开始

`Yui.Forms` 原生支持 Windows 上的 **.NET 8 / 9 / 10** 和 **.NET Framework 4.8 / 4.8.1**，无任何第三方运行时依赖。

### 方式一：安装 NuGet 包到现有项目

```powershell
dotnet add package Yui.Forms
```

或在 Visual Studio 中右键项目 → **管理 NuGet 程序包** → 搜索 `Yui.Forms` 安装。重新生成后按 `Ctrl+Alt+X` 即可在工具箱 **Yui.Forms** 分组中拖放全部 **73 个工具箱控件**；在属性窗口的 **Yui.Forms** 分类下可直接查看 **782 条中文属性与事件说明**。

### 方式二：使用 `dotnet new yui-winforms` 开箱模板（v1.2.0）

```powershell
# 从仓库本地安装一次模板
dotnet new install .\templates\yui-winforms

# 一键创建现代 WinForms 工程（默认 net8.0-windows）
dotnet new yui-winforms -n MyEquipmentHmi

# 可选目标框架：net8.0-windows / net9.0-windows / net10.0-windows / net48
dotnet new yui-winforms -n MyLegacyHmi --Framework net48
```

### 最小运行示例

```csharp
using System.Drawing;
using System.Windows.Forms;
using Yui.Forms;

public sealed class DemoForm : YForm
{
    public DemoForm()
    {
        Text = "设备调试 · Yui.Forms";
        ClientSize = new Size(960, 620);

        var btn = new YButton
        {
            Text = "开始检测",
            YIcon = YuiIconKind.Play,
            YVariant = YuiButtonVariant.Primary,
            Dock = DockStyle.Top,
            Height = 38
        };
        btn.Click += (_, _) => ShowToast("检测任务已下发", YuiToastKind.Success);
        Controls.Add(btn);
    }
}
```

> **提示**：主窗体继承 `YForm` 可获得整窗主题联动；所有 `Y*` 控件也可以直接放入标准 WinForms `Form` 中独立使用。

---

## 2. 三层应用架构：YForm / YPage / YModalForm

| 层级 | 基类 | 适用场景 | 核心能力 |
| --- | --- | --- | --- |
| **主窗体外壳** | `YForm` | 软件主窗口 | `YChromeStyle = System`（Win10/11 DWM 主题标题栏）或 `Custom`（Element Plus 自绘标题栏、`YSubtitle`、`YShowThemeToggle`、Aero Snap、高 DPI 任务栏安全最大化）；`TopLevel = false` 嵌套时自动隐藏重复标题栏并同步父窗体主题 |
| **业务子页** | `YPage` | 侧边菜单 / Tab 切换页面 | 基于 `UserControl` 零窗体句柄负担，自动继承主窗体主题；内置 `YShowHeader` / `YPageTitle` / `YPageSubtitle`、`OnPageEnter` / `OnPageLeave` 生命周期与 `ShowToast` |
| **业务弹窗** | `YModalForm` | 新建 / 编辑 / 确认对话框 | 支持 VS 设计器继承拖放；`DisplayRectangle` 自动避让标题栏与可选底部「取消/确定」栏（`YShowFooter` + `ConfirmClosing` 拦截校验）；`ShowDialogOn(owner)` 自动同步主题 |

```csharp
// 1) 业务子页：继承 YPage
public sealed class RecipePage : YPage
{
    public RecipePage()
    {
        YShowHeader = true;
        YPageTitle = "配方管理";
        YPageSubtitle = "自动继承主窗体明暗与品牌主色";
        YPadding = new Padding(16);
    }

    protected override void OnPageEnter() => ShowToast("已进入配方管理页");
}

// 2) 业务弹窗：使用或继承 YModalForm，并用 ShowDialogOn 打开
using var dlg = new YModalForm
{
    Text = "新建配方",
    ClientSize = new Size(420, 260),
    YShowFooter = true,
    YConfirmText = "保存配置",
    YCancelText = "取消"
};
dlg.ConfirmClosing += (_, e) => { /* 校验不通过时设置 e.Cancel = true */ };
if (dlg.ShowDialogOn(this) == DialogResult.OK)
    ShowToast("保存成功", YuiToastKind.Success);
```

---

## 3. 主题模式、全局换主色与高 DPI 规范

### 3.1 浅色 / 深色双主题

```csharp
// 切换整个主窗体及所有子控件、YPage、嵌套 YForm 的明暗主题
this.YThemeMode = YuiThemeMode.Dark; // 或 YuiThemeMode.Light
```

当 `YForm.YChromeStyle = YuiFormChromeStyle.Custom` 且 `YShowThemeToggle = true` 时，标题栏右上角自带太阳/月亮按钮，用户可一键切换且自动兼容 Windows 高对比度模式。

### 3.2 全局一键换主色（`YuiTheme.AccentColor`，v1.2.0）

通过一行代码即可将全库主色从默认蓝切换为任意品牌色，所有已打开的 `YForm`、Win11 DWM 边框及全部 76 个控件实时无闪烁刷新：

```csharp
// 方式 A：使用 6 套内置预设色板（DefaultBlue / Emerald / Violet / Amber / Cyan / Rose）
YuiTheme.ApplyPreset(YuiAccentPreset.Emerald);

// 方式 B：指定任意自定义品牌色（自动校准深浅模式亮度，并按 WCAG 相对亮度计算高对比度前景色 OnAccent）
YuiTheme.AccentColor = Color.FromArgb(0x0E, 0xA5, 0xE9);

// 恢复默认 Element Plus 工程蓝
YuiTheme.ResetAccent();

// 可选：低配工控机可关闭 60fps 过渡与加载旋转动画
YuiTheme.EnableAnimations = false;
```

### 3.3 布局、设计器预览与高 DPI 规范

- **自适应布局**：优先组合 `TableLayoutPanel`、`Dock`、`Anchor`，控件级内/外边距统一使用设计器属性 `YPadding` / `YMargin`。
- **设计器模拟预览**：复杂工业控件支持在属性窗口将 `YPreviewData` 设为 `true` 实时预览假数据，运行时自动还原空白由业务代码喂数。
- **高 DPI 支持**：在项目 `.csproj` 中配置 `<ApplicationHighDpiMode>PerMonitorV2</ApplicationHighDpiMode>`（.NET 8+），`YForm`、`YPage`、`YModalForm`、浮层弹窗与全部自绘控件在 `100% / 125% / 150% / 200%` 缩放及跨屏移动下自动重算字体、线宽与边界。

---

## 4. 零依赖矢量图标体系（YuiIcons 与 4 大高频控件）

`YuiIcons` 内置 **60 个纯 GDI+ 矢量线性图标（`YuiIconKind`）**，零图片资源依赖、自动随主题色与 DPI 清晰缩放。

### 4.1 四个高频控件原生接入（v1.2.0）

```csharp
// 1. YButton：矢量图标 + 左右位置 + 内联加载环（YLoading=true 自动防重复点击）
var saveBtn = new YButton
{
    Text = "保存配方",
    YIcon = YuiIconKind.Save,
    YIconPosition = YuiButtonIconPosition.Left,
    YVariant = YuiButtonVariant.Primary
};
saveBtn.Click += async (_, _) =>
{
    saveBtn.YLoading = true;
    await SaveAsync();
    saveBtn.YLoading = false;
};

// 2. YNavMenu：带矢量图标的导航项（折叠窄栏模式自动居中显示矢量图标）
navMenu.SetItems([
    new YuiNavItem("overview", "设备总览", YuiIconKind.Home, "运行监控"),
    new YuiNavItem("chamber", "腔体看板", YuiIconKind.Cpu, "运行监控"),
    new YuiNavItem("alarms", "报警历史", YuiIconKind.Bell, "运行监控", badgeText: "3"),
    new YuiNavItem("params", "参数配方", YuiIconKind.Sliders, "系统维护")
]);

// 3. YTabControl：顶部或左侧页签带前置矢量图标
tabControl.SetTabs([
    new YuiTabItem("trend", "实时趋势", YuiIconKind.Activity, trendPage),
    new YuiTabItem("config", "通道配置", YuiIconKind.Settings, configPage)
]);

// 4. YTextBox：前置图标 + 一键清空 + 密码明文切换眼睛（单 HWND 零额外子控件）
var searchBox = new YTextBox
{
    YPrefixIcon = YuiIconKind.Search,
    YClearable = true,
    YPlaceholderText = "搜索点位或设备编号"
};
var pwdBox = new YTextBox
{
    YPrefixIcon = YuiIconKind.Lock,
    YShowPasswordToggle = true,
    UseSystemPasswordChar = true
};
```

### 4.2 全部 60 个内置图标速查（`YuiIconKind`）

| 分类 | 枚举值 |
| --- | --- |
| **状态与反馈** | `None`, `Check`, `Close`, `Info`, `Success`, `Warning`, `Error`, `Bell`, `Shield`, `Activity` |
| **通用操作** | `Plus`, `Minus`, `Search`, `Refresh`, `Edit`, `Delete`, `Copy`, `Save`, `Upload`, `Download`, `Undo`, `Redo`, `Filter`, `More` |
| **方向与视图** | `ChevronLeft`, `ChevronRight`, `ChevronUp`, `ChevronDown`, `ZoomIn`, `ZoomOut`, `Fullscreen`, `List`, `Grid`, `Layers` |
| **设备与运行控制** | `Play`, `Pause`, `Stop`, `Power`, `Link`, `Unlink`, `Cpu`, `Database`, `Chart`, `Wrench`, `Sliders`, `Terminal`, `Printer` |
| **导航、文件与账号** | `Home`, `Folder`, `File`, `User`, `Lock`, `Key`, `Eye`, `EyeOff`, `Calendar`, `Clock`, `Settings`, `Sun`, `Moon` |

> 自定义控件中也可以直接调用 `YuiIcons.Draw(g, YuiIconKind.Cpu, rect, color)` 或 `YuiIcons.DrawSpinner(g, rect, color, angle)` 绘制任意尺寸的矢量图标。

---

## 5. 后台线程安全推送规范（Post* 全家桶）

PLC / 串口 / 相机 / SECS 等后台线程更新 UI 时，优先使用控件内置的跨线程安全 `Post*` 方法（无需手写 `InvokeRequired` / `BeginInvoke`）：

| 场景分类 | 控件与线程安全方法 |
| --- | --- |
| **多腔体看板与单 HWND 模组** | `YChamberView.PostSnapshot / PostTagValues / PostActuatorPosition / PostGasPort / PostValveOpenRatio / PostHeater`（内置 Latest-Wins 高频帧合并）、`YChamberPanel.BindChamber`、`YAxisModule.PostFeedback / PostPosition`、`YThermalModule.PostTelemetry`、`YVacuumModule.PostPressure`、`YValveModule.PostState` |
| **生产流程监控** | `YFlowMonitor.MarkRunning / MarkCompleted / MarkWaiting / MarkFailed / AdvanceTo / SyncFromExecution` |
| **设备状态与日志** | `YLogView.Post`、`YIoMonitor.PostState / PostStates`、`YConnectionStatus.PostState`、`YProgressBar.PostValue`、`YStatusBadge.PostStatus`、`YE84SignalPanel.PostPort`、`YThermalZoneBar.PostZones`、`YMotionJogPanel.PostFeedback` |
| **通知与提示** | `YToast.Post` / `YForm.ShowToast` / `YPage.ShowToast`、`YNotification.Post` |

> 其余标准 WinForms 属性（如 `Label.Text`、`DataGridView` 数据源替换）请仍遵循 WinForms 规范，通过 `BeginInvoke` 切回 UI 线程后更新。

---

## 6. 核心专题导航

以下复杂能力均拆分为独立深度指南，避免主手册冗长：

- **半导体多腔体看板、可视化组装与 PLC 遥测**：[ChamberGuide.md](ChamberGuide.md)（`YChamberView` 6 预设、可视化组装工作台、Latest-Wins 高频遥测、`YChamberPanel` + 4 个单 HWND 模组与 JSON 模板复用）
- **节点流程编排与生产监控**：[FlowGuide.md](FlowGuide.md)（`YFlowEditor` 10 种节点详解、`YFlowMonitor` 5 色状态语义与 3 种工业现场接入范式）
- **虚拟树表与 10 万行平面表**：[examples/tree-grid-table.md](examples/tree-grid-table.md)（CEID/RPTID/VID 层级绑定、普通表模式、服务器分页、固定列、单元格合并与编辑）
- **设备故障回放 XML 协议**：[device-replay.md](device-replay.md)（`YReplayTimeline` 采样/报警/报文 XML 规范与长稳压测）
- **全部 76 个控件实拍图与最小代码**：[ControlGallery.md](ControlGallery.md) · [ControlExamples.md](ControlExamples.md) · [ApplicationExamples.md](ApplicationExamples.md)

---

## 7. 常见问题排查

| 现象 | 排查与解决方法 |
| --- | --- |
| 工具箱未出现 `Yui.Forms` 分组 | 确认项目已引用 `Yui.Forms`，重新生成一次后关闭并重新打开窗体设计器。 |
| `YForm` 没显示副标题或明暗切换按钮 | 将 `YForm.YChromeStyle` 设为 `Custom`（默认 `System` 使用 Windows 原生 DWM 标题栏）。 |
| 修改 `YuiTheme.AccentColor` 后个别自定义颜色没变 | 自定义绘制处请通过 `YuiPalette` / 控件自带主题属性随主题刷新；系统高对比度模式下会自动遵循系统高亮色。 |
| `YTextBox` 设置 `YPrefixIcon` / `YClearable` 没生效 | 前后缀图标仅适用于单行模式（`Multiline = false`）；`YClearable` 仅在非只读、启用且存在文本时显示 `×`。 |
| `YBadge` / `YTag` / `YCheckBox` 无法手动拉大 | 默认 `AutoSize = true` 贴合内容；如需固定尺寸，将 `AutoSize` 设为 `false`。 |
| `YAlert` 多行描述显示不全 | 开启 `YAutoHeight = true` 自动撑高；固定高度时会自动整行截断并在悬停弹出完整气泡。 |
| 表格填满容器但列宽未自适应 | `Dock = Fill` 仅控制外框；需同时开启 `YAutoColumnWidth = true`。 |
| 双击表格无法进入编辑 | 检查 `YAllowEditing = true` 且目标列 `Editable = true`；合并单元格还需开启 `YAllowMergedCellEditing`。 |
| 找不到手册中的新控件或新属性 | 对照 [版本更新](../CHANGELOG.md) 确认当前项目安装的 NuGet 包版本为最新 **`1.2.0`**。 |

---

## 8. 问题反馈与联系作者

- **GitHub Issues**（建议附上 `Yui.Forms` 版本、目标框架与复现步骤）：https://github.com/yuisuki/Yui.Form/issues
- **作者邮箱**：`yuisukir@qq.com` / `yuisukir@gmail.com`
