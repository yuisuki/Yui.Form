# Yui.Forms 多腔体看板、可视化组装与高频遥测指南

[项目主页](../README.md) · [使用手册](UserGuide.md) · [流程编排与监控](FlowGuide.md) · [控件图鉴](ControlGallery.md) · [逐控件示例](ControlExamples.md) · [版本更新](../CHANGELOG.md)

`Yui.Forms 1.1.0` 新增了一套专为半导体与高端真空工艺设备打造的 **6 控件腔体体系**：既支持 **4~8 腔整机总览看板** 选预设 3 秒成型，也支持 **所见即所得可视化组装工作台** 定制非标腔体，并内置 **工业级 Latest-Wins 高频 PLC 遥测传输层**。

| 6 腔整机总览看板 + 右侧联动控制（浅色） | 深色主题（一键无闪烁切换） |
| :---: | :---: |
| ![6 腔总览看板 浅色](images/YChamberDashboardLight.png) | ![6 腔总览看板 深色](images/YChamberDashboardDark.png) |

---

## 目录

- [1. 三层腔体控件选型](#1-三层腔体控件选型)
- [2. YChamberView：多腔总览与 6 种预设模板](#2-ychamberview多腔总览与-6-种预设模板)
- [3. 所见即所得「腔体可视化组装工作台」](#3-所见即所得腔体可视化组装工作台)
- [4. 工业级 PLC 高频数据传输（PostSnapshot / 点位字典 / 超时看门狗）](#4-工业级-plc-高频数据传输postsnapshot--点位字典--超时看门狗)
- [5. YChamberPanel 与 4 个单 HWND 模组条 + BindChamber 一行联动](#5-ychamberpanel-与-4-个单-hwnd-模组条--bindchamber-一行联动)
- [6. JSON 模板导入导出与多腔复用](#6-json-模板导入导出与多腔复用)

---

## 1. 三层腔体控件选型

| 控件 | 句柄开销 | 定位与典型场景 |
| --- | :---: | --- |
| **`YChamberView`** | 1 HWND | **图形化腔体视图**（2D CAD 剖面 / 2.5D 圆柱剖视一键切换）。支持 `Auto / Compact / Detailed` 自适应密度：平铺 4~8 个做整机总览，放大自动展开零件详图读数。 |
| **`YChamberPanel`** | 容器 | **可拼接腔体控制面板**，支持 `Stack / Grid / Free` 自动排版、子模组健康汇总、腔体级互锁锁定，以及 `BindChamber(YChamberView)` 自动遥测联动。 |
| **`YAxisModule / YThermalModule / YVacuumModule / YValveModule`** | 各 1 HWND | **纯 GDI+ 自绘轻量设备模组条**，可拖入 `YChamberPanel` 或独立使用，支持高频点动防失控、温区控制、对数真空条、双限位气缸/门阀控制。 |
| **`YChamberCard`**（1.0 已有） | 1 HWND | 纯文本结构化指标状态卡，适合不需要图形剖面的纯数字参数墙。 |

---

## 2. YChamberView：多腔总览与 6 种预设模板

拖入 `YChamberView`（默认尺寸 `340×260`），直接切换 `YPreset` 即可秒出完整腔体结构，无需手工拼装：

| `YuiChamberPreset` | 适用腔型 | 默认装配内容 |
| --- | --- | --- |
| `Bonding`（默认） | 键合腔 / 热压腔 | 可开合上盖 + 双压头 + 上压板 + 加热载台 + 3 顶针 + 真空法兰 + 右侧门阀 |
| `Process` | 工艺 / 刻蚀 / 镀膜腔 | 顶部加热灯阵 + 左侧 N2 MFC 气路 + 载台 + 3 顶针 + 真空法兰 + 右侧门阀 |
| `Cooling` | 冷却腔 | 低温冷盘（`<= 15°C` 显现冰蓝冷光与冷环）+ 氮气吹扫口 + 2 顶针 + 门阀 |
| `LoadLock` | 真空传输腔 | 双侧门阀（`ATM-V` / `VAC-V`）+ 晶圆托架 + 真空法兰 + 破空氮气口 |
| `Bake` | 真空烘烤腔 | 顶部灯阵 + 加热载台 + 氮气口 + 真空法兰 + 门阀 |
| `Empty` | 非标空腔 | 空腔骨架，可用可视化组装工作台或链式 API（`AddLiftPins / AddActuator / AddGasPort / AddValve / AddHeater`）自由组装 |

| 2.5D 圆柱剖视（高温 + 高真空稳态） | 2D CAD 工程剖面（抽真空流向动画） |
| :---: | :---: |
| ![YChamberView 2.5D](images/controls/YChamberView.png) | ![YChamberView 2D](images/YChamber2DView.png) |

### 自适应密度与多腔看板交互

- **`YDisplayDensity = Auto`（默认）**：宽度 `< 430px` 时自动进入紧凑看板模式（顶部状态色带 + 名称/状态胶囊 + 紧凑温压徽标 + 底部晶圆/步骤/进度条/附加指标，自动隐藏零散零件读数框）；放大至 `>= 430×310` 时自动展开全部零件详图读数。
- **内置常用事件**：`ChamberClicked`（单击选腔）、`ChamberDoubleClicked`（双击放大详图/返回总览）、`ActuatorClicked`、`GasPortClicked`、`ValveClicked`、`ChuckClicked`。

---

## 3. 所见即所得「腔体可视化组装工作台」

遇到非标机台（例如双气路 + 侧壁气缸 + 节流蝶阀 + 自定义顶针位置）时，无需手写坐标代码：

| 可视化组装工作台（浅色） | 可视化组装工作台（深色） |
| :---: | :---: |
| ![腔体可视化组装工作台 浅色](images/YChamberAssemblerLight.png) | ![腔体可视化组装工作台 深色](images/YChamberAssemblerDark.png) |

### 两种打开方式
1. **Visual Studio 设计时**：选中 `YChamberView`，属性栏默认聚焦 **`可视化组装腔体 (YEditLayout)`**，点击右侧 `...` 弹出工作台；点击「应用组装」后自动序列化为一行紧凑 JSON 写入 `InitializeComponent()`。
2. **运行时 / 现场配置**：一行代码直接唤起同一工作台：
   ```csharp
   if (chamberView.OpenAssemblerDialog(this))
   {
       string savedJson = chamberView.ExportLayoutJson(indented: true);
       File.WriteAllText("pm1-layout.json", savedJson);
   }
   ```

### 工作台快捷手势速查
- **拖入 / 点加**：底部零件按钮支持单击快速安装，也支持**按住直接拖到画布任意一面腔壁**，松手即按磁吸位置安装。
- **画布直拖磁吸**：按住已有壁面零件直接拖动，自动高亮目标壁面并以 2% 步进 + 对称锚点（`18% / 25% / 33% / 50%`）磁吸对齐。
- **画布右键菜单**：右键零件可「镜像复制 / 同壁均分 / 切换挂载壁面 / 删除」；右键空白腔壁可直接「在此处添加」各类零件。
- **键盘与历史**：方向键微调 `1%`（`Shift + 方向键` 微调 `5%`）、`Delete` 删除、`Ctrl+Z` 撤销、`Ctrl+Y` 重做。
- **当场试跑**：内置「试跑上盖开合 / 试跑顶针升降 / 试跑温度 / 试跑真空阶段」，组装完无需编译运行即可预览机械联动与冷暖真空效果。

---

## 4. 工业级 PLC 高频数据传输（PostSnapshot / 点位字典 / 超时看门狗）

### 4.1 按零件 ID 批量快照推送（Latest-Wins 帧合并）

`PostSnapshot` 专为后台线程 20~50ms 高频扫 PLC 设计：连续推送的多条局部快照会自动**无损合并**，且通过 `Interlocked` 保证 UI 消息队列中最多只排队 **1 个回调**，彻底避免 UI 卡顿或消息堆积：

```csharp
// 后台 PLC 采集线程直接调用，无需 BeginInvoke
llChamber.PostSnapshot(new YuiChamberSnapshot
{
    State = YuiChamberState.Running,
    TemperatureC = 265.0,
    TargetTemperatureC = 265.0,
    PressureTorr = 3.2e-5,          // 自动格式化 "3.2E-5 Torr" 并自动推导 HighVacuum 视觉
    HasWafer = true,
    WaferId = "W08",
    RecipeStep = "Step 3/5 · 高温键合",
    Progress = 68,
    ExtraMetric = "22.4 kN"
}
.WithActuator("Z1", 12.1)
.WithActuator("Z2", 12.0)
.WithActuator("Z3", 11.9)
.WithValve("ATM-V", 0.0)            // LoadLock 双门阀独立控制与独立报警
.WithValve("VAC-V", 1.0, alarmActive: false)
.WithGasPort("MFC-N2", 450, flowing: true)
.WithHeater("HZ-1", 265.0, outputPercent: 48, heating: true));
```

单零件快捷跨线程推送同样走帧合并：`PostState`、`PostTemperature`、`PostPressure`、`PostWafer`、`PostProgress`、`PostActuatorPosition`、`PostGasPort`、`PostValveOpenRatio`、`PostHeater`。

### 4.2 PLC 点位字典一行直喂（`PostTagValues`）

Modbus / OPC-UA / TwinCAT 等驱动直接读回扁平字典时，无需手工拆字段：

```csharp
var plcTags = new Dictionary<string, double>
{
    ["TEMP"] = 265.2,
    ["SV"] = 265.0,
    ["PRESSURE"] = 3.1e-5,
    ["PROGRESS"] = 72,
    ["Z1"] = 12.0,
    ["ATM-V"] = 0.0,
    ["VAC-V"] = 1.0,
    ["MFC-N2"] = 450
};
chamberView.PostTagValues(plcTags);
```

### 4.3 WinForms `DataBindings` 与通讯超时看门狗

- **标准数据绑定**：`ReportedSnapshot` + `ReportedSnapshotChanged` 支持 WinForms `Control.DataBindings` 原子绑定，配合 `CaptureSnapshot()` 可随时导出当前整腔快照用于日志或回放。
- **通讯超时保护**：设置 `chamberView.YStaleAfterSeconds = 5`；当超过 5 秒未收到新的遥测数据时，腔体自动压暗并切换为 **「通讯超时」** 告警状态，防止现场操作员误把冻结旧数据当实时值；新数据到达瞬间自动恢复。

---

## 5. YChamberPanel 与 4 个单 HWND 模组条 + BindChamber 一行联动

`YChamberPanel` 用来承载单腔手动控制模组（`YAxisModule`、`YThermalModule`、`YVacuumModule`、`YValveModule`），每个模组仅占 **1 个 Win32 句柄**，同样内置 Latest-Wins 帧合并 `Post*`。

![YChamberPanel 模组容器](images/controls/YChamberPanel.png)

### 多腔看板 ↔ 右侧控制区一行绑定

在 4~8 腔总览页中，切换当前选中腔室只需要一行 `BindChamber`：

```csharp
// 点击左侧任意 YChamberView 时，把右侧控制面板直接绑定到该腔室
chamberView.ChamberClicked += (_, _) =>
{
    selectedChamber = chamberView;
    detailPanel.BindChamber(chamberView); // 自动按 YModuleKey 同步标题、轴、温控、真空、门阀
};
```

此后后台线程每次调用 `chamberView.PostSnapshot(...)`，**左侧多腔总览卡片与右侧 `YChamberPanel` 内的全部模组自动同步刷新**，无需手写任何胶水代码；而点击右侧按钮触发的 `MoveRequested / ToggleHeatRequested / PumpRequested / OpenRequested` 事件依然完全独立，直接交给 PLC 下发命令。

---

## 6. JSON 模板导入导出与多腔复用

```csharp
// 从已组装好的 PM-1 导出结构蓝图，一键复用到 PM-2 ~ PM-4
string templateJson = pm1.ExportLayoutJson();
pm2.ImportLayoutJson(templateJson);
pm3.ImportLayoutJson(templateJson);
pm4.ImportLayoutJson(templateJson);
```

> 运行 `Yui.Forms.Demo.exe --chamber-schematic` 可体验完整 6 腔总览看板、双击放大详图、右键菜单、后台线程模拟与可视化组装工作台；运行 `Yui.Forms.Demo.exe --chamber-compose` 可体验 `YChamberPanel` 的 `Stack / Grid` 混合排版与互锁联动。
