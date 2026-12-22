# Yui.Forms

面向 WinForms 桌面软件、工业上位机与半导体设备软件的 **Element Plus 现代扁平圆角风格 UI 框架**。  
原生支持 Windows 上的 **.NET 8 / 9 / 10** 与 **.NET Framework 4.8 / 4.8.1**，**零额外第三方 NuGet 运行时依赖**，内置浅色/深色双主题、全局品牌主色一键换肤（`YuiTheme.AccentColor`）、60 个零依赖矢量图标（`YuiIcons`）、高对比度适配、XML IntelliSense 文档与 **782 条中文设计器属性/事件说明**。

[![NuGet](https://img.shields.io/nuget/v/Yui.Forms.svg?style=flat-square)](https://www.nuget.org/packages/Yui.Forms/)
[![Downloads](https://img.shields.io/nuget/dt/Yui.Forms.svg?style=flat-square)](https://www.nuget.org/packages/Yui.Forms/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg?style=flat-square)](LICENSE.txt)

[快速开始与使用手册](docs/UserGuide.md) · [多腔体看板与组装指南](docs/ChamberGuide.md) · [控件图鉴（76 控件实拍）](docs/ControlGallery.md) · [逐控件 C# 示例](docs/ControlExamples.md) · [流程编排与监控指南](docs/FlowGuide.md) · [综合业务案例](docs/ApplicationExamples.md) · [版本更新](CHANGELOG.md)

| 浅色主题 · `YForm + YNavMenu + YPage + YTransfer` | 深色主题 · 一键无闪烁切换 |
| :---: | :---: |
| ![YFormShellLight](docs/images/YFormShellLight.png) | ![YFormShellDark](docs/images/YFormShellDark.png) |

---

## 快速安装

```powershell
dotnet add package Yui.Forms
```

或在 Visual Studio **NuGet 包管理器**中搜索 `Yui.Forms` 安装，重新生成后按 `Ctrl+Alt+X` 即可在工具箱 **Yui.Forms** 分组中直接拖放全部 **73 个工具箱控件**，并可通过继承 `YForm`、`YPage`、`YModalForm` 快速搭建完整应用。

---

## 30 秒搭出 Element Plus 三层应用（主窗体 + 子页 + 弹窗）

```csharp
using System.Windows.Forms;
using Yui.Forms;

public sealed class MainForm : YForm
{
    public MainForm()
    {
        Text = "上位机主控台 · Yui.Forms 1.0";
        YChromeStyle = YuiFormChromeStyle.Custom; // Element Plus 自绘标题栏（Aero Snap / 任务栏安全最大化）
        YSubtitle = "腔室 A · v1.0";
        YShowThemeToggle = true;                  // 标题栏右上角一键切换浅色/深色主题
        ClientSize = new Size(1024, 660);

        var page = new YPage
        {
            Dock = DockStyle.Fill,
            YShowHeader = true,
            YPageTitle = "工艺参数与通道配置",
            YPageSubtitle = "自动继承主窗体主题，支持 OnPageEnter / OnPageLeave 生命周期",
            YPadding = new Padding(18)
        };
        var transfer = new YTransfer { Dock = DockStyle.Fill };
        page.Controls.Add(transfer);
        Controls.Add(page);
    }
}
```

---

## 核心能力矩阵（76 个公开控件 + 服务组件）

### 1. 三层窗体/页面体系与 Element Plus 全套通用组件

![Yui.Forms Element Plus 通用组件全家桶](docs/images/YuiElementShowcase.png)

- **窗体与页面**：`YForm`（`System` DWM 主题标题栏 / `Custom` 自绘标题栏，支持嵌套自动去重）、`YPage`（菜单子页基类）、`YModalForm`（圆角弹窗基类，支持 `YShowFooter` 与 `ShowDialogOn`）。
- **基础与表单**：`YButton`、`YTextBox`、`YSearchBox`、`YNumericUpDown`、`YSelectBox`、`YSwitch`、`YCheckBox`、`YRadioButton`、`YSegmented`、`YSlider`、`YDateRangePicker`、`YTimePicker`、`YColorPicker`（含 RGBA 透明预览）、`YCascader`、`YFilePicker`。
- **数据、导航与反馈**：`YTreeGrid`、`YDataGridView`、`YPager`、`YTree`、`YTransfer`、`YSplitter`、`YTabControl`、`YNavMenu`、`YDropdown`、`YBreadcrumb`、`YSteps`、`YCollapse`、`YCard`、`YAlert`、`YTag`、`YBadge`、`YStatusBadge`、`YProgressBar`、`YDivider`、`YEmpty`、`YLoadingOverlay`、`YDrawer`、`YNotification`、`YTooltip`、`YDialog`、`YToast`。

### 2. 节点流程编排 (`YFlowEditor`) 与生产流程监控 (`YFlowMonitor`)
`YFlowEditor` 默认开启开箱即用内嵌工作台（分组节点库、实时属性检查器、拖放/右键/拖线建节点与蛇形排版）；配套 `YFlowMonitor` 实时呈现已走过、执行中流光、合流等待 `1/2` 与故障定位（详见 [流程编排与监控指南](docs/FlowGuide.md)）。

![YFlowMonitor 动态运行演示](docs/images/YFlowMonitorDemo.gif)

### 3. 多腔体总览看板 (`YChamberView`)、可视化组装工作台与单 HWND 设备模组（v1.1.0 重磅新增）
面向半导体多腔体工艺设备，`YChamberView` 支持 6 种开箱预设（键合 / 工艺 / 冷却 / 传输 / 烘烤 / 空腔）、2D/2.5D 一键切换、4~8 腔自适应平铺、**所见即所得可视化组装工作台**（设计时与运行时共用，直拖壁面磁吸 + JSON 模板导入导出）及 **Latest-Wins 高频 PLC 帧合并 `PostSnapshot` / `PostTagValues` / 超时看门狗**；配套 `YChamberPanel` + 4 个单 HWND 模组条（`YAxisModule / YThermalModule / YVacuumModule / YValveModule`）支持 `BindChamber` 一行联动（详见 [多腔体看板与组装指南](docs/ChamberGuide.md)）。

| 6 腔整机总览看板 + 右侧联动控制 | 所见即所得「腔体可视化组装工作台」（深色） |
| :---: | :---: |
| ![YChamberDashboardLight](docs/images/YChamberDashboardLight.png) | ![YChamberAssemblerDark](docs/images/YChamberAssemblerDark.png) |

### 4. 33 个工业/半导体专业控件（独占护城河）
涵盖多腔体 2D/2.5D 视图 `YChamberView`、模组容器 `YChamberPanel`、单 HWND 轴/温/真空/门阀模组（`YAxisModule / YThermalModule / YVacuumModule / YValveModule`）、晶圆厚度热力图 `YWaferHeatmap`、Die 级晶圆图 `YWaferMap`、晶圆视图 `YWaferView`、料盘 `YTrayMap`、料槽 `YSlotMap`、LoadPort `YLoadPortMap`、机械手 `YRobotArmView`、工艺腔室卡 `YChamberCard`、SEMI E84 `YE84SignalPanel`、多通道工艺曲线 `YProcessCurveEditor`、工业视觉 `YVisionView`、伺服点动 `YMotionJogPanel`、温区 `YThermalZoneBar`、真空仪表 `YGauge`、趋势图 `YTrendChart`、报文 `YHexView`、日志 `YLogView`、报警 `YAlarmList`、I/O `YIoMonitor`、联锁 `YInterlockPanel`、触控全键盘/数字键盘与分级权限，全部支持高频后台线程安全 `Post*` 推送。

![Yui.Forms 精选模组总览](docs/images/YuiFormsShowcase.png)

> 查看全部 76 个公开控件实拍图与用法，请访问 [控件图鉴](docs/ControlGallery.md) 与 [逐控件 C# 示例](docs/ControlExamples.md)。

---

## 完整文档索引

| 文档 | 内容说明 |
| --- | --- |
| [使用手册](docs/UserGuide.md) | 安装、三层窗体架构、`Post*` 线程安全规范与 FAQ |
| [多腔体看板与组装指南](docs/ChamberGuide.md) | `YChamberView` 6 预设、可视化组装工作台、高频 `PostSnapshot` 与 `BindChamber` 联动 |
| [控件图鉴（76 控件）](docs/ControlGallery.md) | 按场景分类的全部 76 个公开控件真实渲染截图 |
| [逐控件 C# 示例](docs/ControlExamples.md) | 每个控件可直接复制运行的最小 C# 接入代码 |
| [流程编排与监控指南](docs/FlowGuide.md) | `YFlowEditor` 10 种节点详解与 `YFlowMonitor` 工业接入范式 |
| [综合业务案例](docs/ApplicationExamples.md) | 报警、通讯、配方、工序、点位与多联 LP 完整场景 |
| [版本更新](CHANGELOG.md) | 各版本更新记录与 `1.2.0` 发布说明 |

---

## 问题反馈与联系作者

- **GitHub Issues**：https://github.com/yuisuki/Yui.Form/issues
- **作者邮箱**：`yuisukir@qq.com` / `yuisukir@gmail.com`
