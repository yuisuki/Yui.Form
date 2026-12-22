# Yui.Forms

面向 WinForms 桌面软件、工业上位机与半导体设备软件的 **Element Plus 现代风格 UI 框架**。  
原生支持 **.NET 8 / 9 / 10** 与 **.NET Framework 4.8 / 4.8.1**，**零第三方运行时依赖**；内置浅色/深色双主题、**全局品牌主色一键换肤（`YuiTheme.AccentColor`）**、**60 个零依赖矢量图标（`YuiIcons`）**、XML IntelliSense 文档与 **782 条中文设计器属性/事件说明**。

[![NuGet](https://img.shields.io/nuget/v/Yui.Forms.svg?style=flat-square)](https://www.nuget.org/packages/Yui.Forms/)
[![Downloads](https://img.shields.io/nuget/dt/Yui.Forms.svg?style=flat-square)](https://www.nuget.org/packages/Yui.Forms/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg?style=flat-square)](LICENSE.txt)

[快速开始与使用手册](docs/UserGuide.md) · [多腔体看板指南](docs/ChamberGuide.md) · [流程编排与监控](docs/FlowGuide.md) · [控件图鉴（76 控件）](docs/ControlGallery.md) · [逐控件 C# 示例](docs/ControlExamples.md) · [版本更新](CHANGELOG.md)

| 浅色主题 · `YForm + YNavMenu + YPage` | 深色主题 · 一键无闪烁切换 |
| :---: | :---: |
| ![YFormShellLight](docs/images/YFormShellLight.png) | ![YFormShellDark](docs/images/YFormShellDark.png) |

---

## 快速开始

### 方式一：安装 NuGet 包到现有项目

```powershell
dotnet add package Yui.Forms
```

在 Visual Studio 重新生成后，按 `Ctrl+Alt+X` 即可在工具箱 **Yui.Forms** 分组中拖放全部 **73 个工具箱控件**，并可继承 `YForm`、`YPage`、`YModalForm` 快速搭建应用。

### 方式二：用开箱模板 10 秒建新工程（`v1.2.0`）

```powershell
dotnet new install .\templates\yui-winforms
dotnet new yui-winforms -n MyEquipmentHmi
cd MyEquipmentHmi
dotnet run
```

> 模板已预置 `YForm` 自绘标题栏、明暗切换、6 套品牌主色切换、`YNavMenu` 图标导航、`YPage` 多页生命周期与 `YModalForm` 弹窗，支持 `--Framework net8.0-windows / net9.0-windows / net10.0-windows / net48`（详见 [模板说明](templates/yui-winforms/README.md)）。

---

## 30 秒搭出完整应用（三层架构 + 换主色 + 矢量图标）

```csharp
using System.Drawing;
using System.Windows.Forms;
using Yui.Forms;

public sealed class MainForm : YForm
{
    public MainForm()
    {
        Text = "上位机主控台 · Yui.Forms 1.2";
        YChromeStyle = YuiFormChromeStyle.Custom;   // Element Plus 自绘标题栏（支持 Aero Snap 与高 DPI 最大化）
        YSubtitle = "腔室 A · v1.2";
        YShowThemeToggle = true;                    // 右上角一键切换浅色/深色主题
        ClientSize = new Size(1024, 660);

        // 一行切换全库品牌主色（支持 DefaultBlue / Emerald / Violet / Amber / Cyan / Rose 或任意 Color）
        YuiTheme.ApplyPreset(YuiAccentPreset.Cyan);

        var nav = new YNavMenu { Dock = DockStyle.Left, Width = 200 };
        nav.SetItems([
            new YuiNavItem("overview", "工艺总览", YuiIconKind.Home, "监控"),
            new YuiNavItem("params", "参数配方", YuiIconKind.Sliders, "维护")
        ]);

        var page = new YPage
        {
            Dock = DockStyle.Fill,
            YShowHeader = true,
            YPageTitle = "工艺参数与检索",
            YPageSubtitle = "自动继承主窗体明暗与品牌主色，支持 OnPageEnter / OnPageLeave 生命周期",
            YPadding = new Padding(18)
        };

        var search = new YTextBox
        {
            Dock = DockStyle.Top,
            Height = 36,
            YPrefixIcon = YuiIconKind.Search,
            YClearable = true,
            YPlaceholderText = "搜索配方（支持一键清空）"
        };
        var saveBtn = new YButton
        {
            Text = "保存并下发",
            YIcon = YuiIconKind.Save,
            YVariant = YuiButtonVariant.Primary,
            Dock = DockStyle.Top,
            Height = 38,
            YMargin = new Padding(0, 10, 0, 0)
        };
        saveBtn.Click += (_, _) => page.ShowToast("配方已下发至 PLC", YuiToastKind.Success);

        page.Controls.AddRange([saveBtn, search]);
        Controls.AddRange([page, nav]);
    }
}
```

---

## 核心能力全景（76 个公开控件）

### 1. 现代桌面框架、全局换肤与 60 个矢量图标（`v1.0` ~ `v1.2`）

![Yui.Forms Element Plus 通用组件全家桶](docs/images/YuiElementShowcase.png)

- **三层窗体体系**：`YForm`（`System` DWM 主题标题栏 / `Custom` 自绘标题栏，嵌套自动去重）、`YPage`（菜单/Tab 子页基类）、`YModalForm`（圆角弹窗基类，支持 `YShowFooter` 校验底栏与 `ShowDialogOn`）。
- **主题与矢量图标（`v1.2.0`）**：`YuiTheme.AccentColor` 全局品牌换肤（自动校准深浅亮度与 WCAG 前景对比度）；60 个零依赖 `YuiIcons` 矢量图标原生接入 `YButton`（`YIcon` / `YLoading`）、`YNavMenu`（折叠居中图标）、`YTabControl`（页签图标）与 `YTextBox`（前置图标 / 一键清空 / 密码眼睛）。
- **Element Plus 通用组件**：`YButton`、`YTextBox`、`YSearchBox`、`YNumericUpDown`、`YSelectBox`、`YSwitch`、`YCheckBox`、`YRadioButton`、`YSegmented`、`YSlider`、`YDateRangePicker`、`YTimePicker`、`YColorPicker`、`YCascader`、`YFilePicker`、`YTreeGrid`、`YDataGridView`、`YPager`、`YTree`、`YTransfer`、`YSplitter`、`YTabControl`、`YNavMenu`、`YDropdown`、`YBreadcrumb`、`YSteps`、`YCollapse`、`YCard`、`YAlert`、`YTag`、`YBadge`、`YStatusBadge`、`YProgressBar`、`YDivider`、`YEmpty`、`YLoadingOverlay`、`YDrawer`、`YNotification`、`YTooltip`、`YDialog`、`YToast`。

### 2. 半导体多腔体看板 (`YChamberView`) 与单 HWND 模组（`v1.1.0`）

支持 6 种开箱腔体预设（键合 / 工艺 / 冷却 / 传输 / 烘烤 / 空腔）、2D/2.5D 一键切换、4~8 腔自适应平铺、**所见即所得可视化组装工作台**（设计时与运行时共用 + JSON 模板复用）及 **Latest-Wins 高频 PLC 帧合并 `PostSnapshot / PostTagValues`**；配套 `YChamberPanel` + 4 个单 HWND 模组条（`YAxisModule / YThermalModule / YVacuumModule / YValveModule`）支持 `BindChamber` 一行联动。

| 6 腔整机总览看板 + 右侧联动控制 | 所见即所得「腔体可视化组装工作台」（深色） |
| :---: | :---: |
| ![YChamberDashboardLight](docs/images/YChamberDashboardLight.png) | ![YChamberAssemblerDark](docs/images/YChamberAssemblerDark.png) |

### 3. 节点流程编排 (`YFlowEditor`) 与生产流程监控 (`YFlowMonitor`)

默认开启内嵌工作台（10 种工业节点、拖放/拖线建节点、蛇形排版、版本化 JSON）；配套 `YFlowMonitor` 实时呈现已走过、当前流光、并行合流 `等待 1/2` 与故障原因定位，内置跨线程安全。

![YFlowMonitor 动态运行演示](docs/images/YFlowMonitorDemo.gif)

### 4. 33 个半导体与工业专业控件

覆盖晶圆热力图 `YWaferHeatmap`、Die 级晶圆图 `YWaferMap`、晶圆视图 `YWaferView`、料盘 `YTrayMap`、料槽 `YSlotMap`、LoadPort `YLoadPortMap`、机械手 `YRobotArmView`、工艺腔室卡 `YChamberCard`、SEMI E84 `YE84SignalPanel`、多通道工艺曲线 `YProcessCurveEditor`、工业视觉 `YVisionView`、伺服点动 `YMotionJogPanel`、温区棒图 `YThermalZoneBar`、高真空仪表 `YGauge`、实时趋势 `YTrendChart`、报文 `YHexView`、日志 `YLogView`、报警 `YAlarmList`、I/O `YIoMonitor`、联锁 `YInterlockPanel`、触控键盘与分级权限，全面支持后台线程安全 `Post*` 推送。

![Yui.Forms 精选模组总览](docs/images/YuiFormsShowcase.png)

---

## 文档地图（按需直达）

| 分类 | 文档 | 适合你做什么 |
| --- | --- | --- |
| **新手入门** | [使用手册](docs/UserGuide.md) | 安装、三层窗体架构、**全局换肤**、**60 个矢量图标**、`Post*` 线程安全规范与 FAQ |
| **新手入门** | [开箱工程模板](templates/yui-winforms/README.md) | 用 `dotnet new yui-winforms` 一键生成可运行的现代 WinForms 项目 |
| **专题深入** | [多腔体看板与组装指南](docs/ChamberGuide.md) | `YChamberView` 6 预设、可视化组装工作台、`PostSnapshot` 与 `BindChamber` 联动 |
| **专题深入** | [流程编排与监控指南](docs/FlowGuide.md) | `YFlowEditor` 10 种节点详解与 `YFlowMonitor` 三种 PLC/引擎接入方式 |
| **专题深入** | [树表与平面表指南](docs/examples/tree-grid-table.md) | `YTreeGrid` 树表/平面表、10 万行分页、固定列、合并编辑与字典绑定 |
| **专题深入** | [设备故障回放协议](docs/device-replay.md) | `YReplayTimeline` XML 回放文件格式与性能验收命令 |
| **控件查阅** | [控件图鉴（76 控件实拍）](docs/ControlGallery.md) | 按场景浏览全部 76 个控件的真实渲染效果 |
| **控件查阅** | [逐控件 C# 示例](docs/ControlExamples.md) | 复制即用的单控件最小 C# 接入代码 |
| **控件查阅** | [综合业务案例](docs/ApplicationExamples.md) | 报警、通讯、配方、工序、点位与多联 LP 完整组合示例 |
| **版本记录** | [版本更新日志](CHANGELOG.md) | 历代版本变更与最新 [`1.2.0`](docs/releases/1.2.0.md) 发布说明 |

---

## 问题反馈与联系作者

- **GitHub Issues**：https://github.com/yuisuki/Yui.Form/issues
- **作者邮箱**：`yuisukir@qq.com` / `yuisukir@gmail.com`
