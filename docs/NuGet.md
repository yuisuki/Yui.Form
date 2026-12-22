# Yui.Forms

面向 WinForms 桌面软件、工业上位机与半导体设备软件的 **Element Plus 现代风格 UI 框架**。  
原生支持 Windows 上的 `.NET 8 / 9 / 10` 与 `.NET Framework 4.8 / 4.8.1`，**零第三方运行时依赖**，内建 **全局品牌主色换肤（`YuiTheme.AccentColor`）**、**60 个零依赖矢量图标（`YuiIcons`）**、**XML IntelliSense 文档**与 **782 条中文设计器属性/事件说明**。

## 快速安装

```powershell
dotnet add package Yui.Forms
```

## 界面实拍总览（76 个公开控件 · 浅色 / 深色双主题）

### 1. 半导体多腔体总览看板 (`YChamberView`) 与可视化组装工作台（v1.1.0 新增）

| 6 腔整机总览看板 + 右侧联动控制（浅色） | 6 腔总览看板（深色主题） |
| :---: | :---: |
| ![6 腔总览看板 浅色](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/YChamberDashboardLight.png) | ![6 腔总览看板 深色](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/YChamberDashboardDark.png) |

| 所见即所得「腔体可视化组装工作台」（浅色） | 所见即所得「腔体可视化组装工作台」（深色） |
| :---: | :---: |
| ![腔体可视化组装工作台 浅色](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/YChamberAssemblerLight.png) | ![腔体可视化组装工作台 深色](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/YChamberAssemblerDark.png) |

### 2. Element Plus 通用组件全家桶
![Yui.Forms Element Plus 通用组件全家桶](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/YuiElementShowcase.png)

### 3. 三层应用架构（`YForm + YNavMenu + YPage + YTree + YTransfer`）

| 浅色主题（Light） | 深色主题（Dark · 一键切换） |
| :---: | :---: |
| ![YForm 浅色三层架构](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/YFormShellLight.png) | ![YForm 深色三层架构](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/YFormShellDark.png) |

### 4. 节点流程编排 (`YFlowEditor`) 与生产流程实时监控 (`YFlowMonitor`)
![YFlowMonitor 动态运行演示](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/YFlowMonitorDemo.gif)

![YFlowEditor 开箱即用工作台](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/controls/YFlowEditor.png)

### 5. 半导体工艺、工业上位机与虚拟树表格精选

| 虚拟树形表格 (`YTreeGrid` · 10 万行虚拟滚动) | 晶圆厚度 / TTV 热力图 (`YWaferHeatmap`) |
| :---: | :---: |
| ![YTreeGrid](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/controls/YTreeGrid.png) | ![YWaferHeatmap](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/controls/YWaferHeatmap.png) |

| 多通道工艺曲线 (`YProcessCurveEditor`) | 工艺腔室状态卡 (`YChamberCard`) |
| :---: | :---: |
| ![YProcessCurveEditor](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/controls/YProcessCurveEditor.png) | ![YChamberCard](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/controls/YChamberCard.png) |

| SEMI E84 握手信号 (`YE84SignalPanel`) | 工业视觉与 ROI (`YVisionView`) |
| :---: | :---: |
| ![YE84SignalPanel](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/controls/YE84SignalPanel.png) | ![YVisionView](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/controls/YVisionView.png) |

| 伺服点动安全面板 (`YMotionJogPanel`) | 触控全键盘 (`YVirtualKeyboard`) |
| :---: | :---: |
| ![YMotionJogPanel](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/controls/YMotionJogPanel.png) | ![YVirtualKeyboard](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/controls/YVirtualKeyboard.png) |

![Yui.Forms 精选模组总览](https://raw.githubusercontent.com/yuisuki/Yui.Form/main/docs/images/YuiFormsShowcase.png)

## 核心能力（76 个公开控件 + 完整桌面框架）

- **半导体多腔体看板与组装体系（v1.1.0）**：`YChamberView`（6 种预设秒出、2D/2.5D 切换、自适应多腔平铺、内置所见即所得可视化组装工作台与 JSON 模板导入导出、Latest-Wins 高频 PLC 帧合并 `PostSnapshot / PostTagValues` 与通讯超时看门狗）、`YChamberPanel`（`BindChamber` 一行联动）及 4 个单 HWND 模组条（`YAxisModule / YThermalModule / YVacuumModule / YValveModule`）。

- **三层应用架构**：`YForm`（DWM 主题标题栏 / Element Plus 自绘标题栏，嵌套自动去重）、`YPage`（菜单切页 + 进出生命周期）、`YModalForm`（可设计圆角弹窗 + `YShowFooter` 校验底栏）。
- **Element Plus 通用组件全覆盖**：`YButton`、`YTextBox`、`YSelectBox`、`YCheckBox`、`YRadioButton`、`YSegmented`、`YSlider`、`YSwitch`、`YAlert`、`YTag`、`YBadge`、`YCollapse`、`YEmpty`、`YLoadingOverlay`、`YDrawer`、`YNotification`、`YTooltip`、`YDropdown`、`YBreadcrumb`、`YSteps`、`YTimePicker`、`YColorPicker`、`YCascader`、`YFilePicker`、`YTree`、`YTransfer`、`YSplitter`。
- **工业与半导体独占能力**：`YFlowEditor` / `YFlowMonitor`、`YTreeGrid`、`YWaferHeatmap`、`YWaferMap`、`YTrayMap`、`YProcessCurveEditor`、`YE84SignalPanel`、`YChamberCard`、`YVisionView`、`YMotionJogPanel`、`YThermalZoneBar`、`YGauge`、`YSoftKeypad`、`YVirtualKeyboard`、`YAuthStatusBar`、`YLoginDialog`，全库内置后台线程安全 `Post*` 推送。

## 文档导航

- [完整使用手册](https://github.com/yuisuki/Yui.Form/blob/main/docs/UserGuide.md) · [多腔体看板与组装指南](https://github.com/yuisuki/Yui.Form/blob/main/docs/ChamberGuide.md) · [控件图鉴（76 控件实拍）](https://github.com/yuisuki/Yui.Form/blob/main/docs/ControlGallery.md) · [逐控件 C# 示例](https://github.com/yuisuki/Yui.Form/blob/main/docs/ControlExamples.md) · [流程编排与监控指南](https://github.com/yuisuki/Yui.Form/blob/main/docs/FlowGuide.md) · [版本更新](https://github.com/yuisuki/Yui.Form/blob/main/CHANGELOG.md)

## 问题反馈与联系作者

- **GitHub Issues**：https://github.com/yuisuki/Yui.Form/issues
- **作者邮箱**：`yuisukir@qq.com` / `yuisukir@gmail.com`
