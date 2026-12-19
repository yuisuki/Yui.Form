# Yui.Forms v1.1.0 深度打磨计划

> **定位**：在 `1.0.0` 已具备 **70 个公开控件 + `YForm / YPage / YModalForm` 三层应用架构** 的基础上，不盲目堆砌冷门控件，集中做 **3 项全库高感知横向升级** + **1 项开发者体验加速**，让现有 70 个控件整体质感再上一个台阶。

---

## 一、核心任务清单（按优先级排序）

### 任务 1：全局一键换主色（`YuiTheme.AccentColor` 主题换肤）
- **目标**：支持开发者通过一行代码将全库主色从默认蓝切换为任意品牌色（如翡翠绿、极客紫、工业橙、青蓝等），同时保持浅色 / 深色 / 高对比度下文字可读性与对比度达标。
- **技术要点**：
  - 在 `YuiTheme`（[YuiAnimator.cs](file:///D:/Yui/CSharp/Yui.Sdk/Yui.Forms/src/Yui.Forms/YuiAnimator.cs) 或独立 `YuiTheme.cs`）新增 `AccentColor`（可空 `Color?`，`null` 为默认 Element Plus 蓝）及内置色板预设（`DefaultBlue` / `Emerald` / `Violet` / `Amber` / `Cyan` / `Rose`）与 `ThemeOptionsChanged` 事件。
  - 在 `YuiPalette.ForMode(...)` 中动态接入自定义 `AccentColor`，并自动计算深色模式适配亮度与 `OnAccent` 前景色（根据相对亮度自动选纯白或深灰字，保证 WCAG 对比度）。
  - 所有已绑定 `YuiPalette.Bind(...)` 的 70 个控件与 `YForm` 标题栏/DWM 边框自动实时刷新，无需重启窗体。
- **验收标准**：在 `Yui.Forms.Demo` / `DesignerDemo` 中切换 5 种预设主色 + Light/Dark 双主题，全库按钮、选中态、滑块、步骤条、导航菜单、流程节点即时联动无闪烁。

---

### 任务 2：高频控件全面接入 `YuiIcons` 矢量图标
- **目标**：把 `1.0.0` 已沉淀的零依赖高 DPI 矢量图标库 `YuiIcons`（`YuiIconKind`）接入最常用的交互控件，实现“零图片资源、一行属性配图标、自动随主题色与 DPI 缩放”。
- **优先接入范围**：
  1. **`YButton`**：新增 `YIcon`（`YuiIconKind`，默认 `None`）、`YIconPosition`（`Left / Right`）与 `YLoading`（按钮内联旋转加载环，防重复点击）。
  2. **`YNavMenu`**：`YuiNavItem` 支持可选 `YuiIconKind Icon`，折叠窄栏模式自动居中显示矢量图标。
  3. **`YTabControl`**：标签页支持可选前置矢量图标。
  4. **`YTextBox`**：新增 `YPrefixIcon`（前置矢量图标）、`YClearable`（右侧一键清空 `×`）与 `YShowPasswordToggle`（密码框明文切换眼睛图标）。
  5. **扩展 `YuiIcons`**：按上位机高频需求从 34 个扩充至 ~60 个（增加 `Save`、`Play`、`Pause`、`Stop`、`Link`、`Unlink`、`Cpu`、`Database`、`Chart`、`List`、`Grid`、`Shield`、`Key`、`Printer`、`Power`、`Undo`、`Redo`、`ZoomIn`、`ZoomOut`、`Fullscreen` 等）。
- **验收标准**：全部新增属性带完整中文 `[Description]`，通过 `--designer-check` 与 5 目标框架 0 警告编译。

---

### 任务 3：高 DPI（125% / 150% / 200%）实机精细化巡检
- **目标**：针对 2K/4K 笔记本与高分工业触控屏，系统巡检高 DPI 下字体行高、图标线宽、弹窗尺寸与控件最小边界。
- **重点排查项**：
  1. `YForm` `Custom` 标题栏（图标、副标题间距、右上角按钮、最大化边界与 `DisplayRectangle`）；
  2. `YPage` 页头高度与 `YModalForm` 标题栏 / 底部按钮栏；
  3. `YuiPopupHost` 浮层定位与屏幕边缘翻转（`YDropdown`、`YTimePicker`、`YColorPicker`、`YCascader`）；
  4. `YAlert` 多行文本行高、`YSteps` 节点圆环与连线、`YTree` / `YTransfer` 行高与复选框对齐；
  5. `YFlowEditor` / `YFlowMonitor` 缩放条、节点文字与高 DPI 画布清晰度。
- **验收标准**：在 100% / 125% / 150% 缩放下无文字裁切、无按钮重叠、无模糊锯齿。

---

### 任务 4（可选加分项）：`dotnet new yui-winforms` 开箱项目模板
- **目标**：提供独立模板包（或在仓库 `templates/` 目录），让用户一行命令生成包含 `YForm`（自绘标题栏 + 一键明暗/换肤）+ `YNavMenu` + 多 `YPage`（带生命周期）+ `YModalForm` 弹窗示例的完整可运行工程，极大降低新用户上手成本。

---

## 二、统一回归门禁（每次推进必过）

1. **5 目标框架 0 警告构建**：`net48`、`net481`、`net8.0-windows`、`net9.0-windows`、`net10.0-windows`（含 `GenerateDocumentationFile`）。
2. **全量回归（`Yui.Forms.Demo.exe --check`）**：功能全通 + `--designer-check` 中文说明 + `--resource-check` GDI/USER 零泄漏 + `--layout-check` 多分辨率双主题零溢出。
3. **深色模式像素扫描**：全工具箱控件深色初始化与动态 `Light -> Dark` 切换零白边残留。
4. **文档同步**：更新 `CHANGELOG.md`、`docs/releases/1.1.0.md`、`docs/UserGuide.md` 并同步至公开仓 `Pxyui/Yui.Form`。
