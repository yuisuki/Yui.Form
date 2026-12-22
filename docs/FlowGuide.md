# 节点流程编排与生产监控指南（YFlowEditor & YFlowMonitor）

[项目主页](../README.md) · [使用手册](UserGuide.md) · [多腔体看板](ChamberGuide.md) · [控件图鉴](ControlGallery.md) · [逐控件示例](ControlExamples.md) · [版本更新](../CHANGELOG.md)

`Yui.Forms` 采用工业工作流标准的 **「一份流程定义，双视角渲染」** 架构：

- **`YFlowEditor`（配置态）**：开箱即用的可视化节点流程编辑器，用于工艺工程师拖拽编排步骤、配置延时/重试/参数并导出版本化 JSON。
- **`YFlowMonitor`（生产监控态）**：与编辑器共享同一套渲染、布线与蛇形排版引擎，用于设备主界面实时展示生产走到哪一步、走过哪条分支、并行合流等待进度以及故障定位。

---

## 1. YFlowEditor 开箱即用工作台

拖入 `YFlowEditor` 并设置 `Dock = DockStyle.Fill`，默认开启内嵌工作台（`YShowWorkbench = true`），运行即可直接编排流程：

![YFlowEditor 开箱即用工作台](images/controls/YFlowEditor.png)

### 常用工作台属性

| 属性 | 默认值 | 说明 |
| --- | --- | --- |
| `YShowWorkbench` | `true` | 启用内置完整工作台（关闭后退回纯净画布模式） |
| `YShowToolbar` | `true` | 显示顶部工具栏（撤销/重做/删除/排版/适应/示例/打开/保存/播放） |
| `YShowPalette` | `true` | 显示左侧可折叠分组节点库（窄窗自动折叠，只读自动隐藏） |
| `YShowInspector` | `true` | 显示右侧可折叠实时属性面板（修改即时生效，只读自动隐藏） |
| `YShowZoomBar` | `true` | 显示画布右下角缩放控制条（`- / 100% / + / 适应`） |
| `YSerpentineLayout` | `false` | 开启后一键排版采用蛇形折行（第二行从右向左，端口自动换边） |
| `YReadOnly` | `false` | 开启后锁定编辑并自动收起编辑面板 |

### 核心就地编辑交互与快捷键

- **创建节点**：从左侧节点库单击添加或拖拽到画布指定落点；或**右键画布空白处**选择「新增节点」；或从空输出端口**拖线到空白处松手**弹出菜单自动创建并连接。
- **重命名与属性**：**双击节点**或按 `F2` 原地改名；选中节点/连线后在右侧属性面板修改名称、延时、参数键、循环次数、配对节点、重试次数，失焦或回车**即时生效**。
- **画布操控**：`空格 + 左键` 或中键平移画布，滚轮 / `Ctrl++` / `Ctrl+-` / `Ctrl+0` 缩放，支持框选多选、`Delete` 批量删除、`Ctrl+C / Ctrl+V / Ctrl+D` 复制粘贴（自动保留组内连线）、`Ctrl+A` 全选、`Ctrl+Z / Ctrl+Y` 撤销重做。

---

## 2. 全部 10 种节点类型详解

`YFlowEditor` 内置 10 种面向工业设备与工艺编排的节点类型（`YuiFlowNodeKind`），均可在属性面板自定义显示名称（`YEditKindCaptions`）：

| 分组 | 节点名称 | 枚举值 | 图形特征 | 端口规则 | 关键属性与典型工业场景 |
| --- | --- | --- | --- | --- | --- |
| **起止** | **开始** | `Start` | 圆角胶囊 + 居中 `▶` 播放图标 | 无入端口；1 个出端口（`Next`） | 流程唯一入口（每张图仅允许 1 个）。用于标记生产任务或配方启动。 |
| **起止** | **结束** | `End` | BPMN 双环圆角胶囊 + 居中 `■` 终点图标 | 1 个入端口（`In`）；无出端口 | 流程终结收束点，可配置多个（如「合格完成」「异常终止」）。 |
| **执行** | **动作** | `Action` | 柔和圆角卡片 | 1 入（`In`） / 1 出（`Next`） | 核心执行工步。支持配置 **参数键（`ParameterKey`）**、**节点延时** 与 **类型化动作参数（文本/数值/布尔/上游节点输出引用）**，如取片、对准、键合、光学检测。 |
| **执行** | **等待** | `Wait` | 右侧半圆胶囊形（Delay 符号） | 1 入（`In`） / 1 出（`Next`） | 阻塞等待外部信号或条件满足（如载具就绪、真空达标、门锁闭合）。支持 `ParameterKey` 与延时。 |
| **控制** | **判断** | `Decision` | 菱形网关 | 1 入（`In`）；2~3 出（`WhenTrue` 是 / `WhenFalse` 否 / 启用重试时自动出现 `WhenRetriesExhausted` 耗尽） | 条件分支网关。将「否」出口连回紧邻上游动作节点即可自动形成**带上限次数的失败重试回路**，超次后走「耗尽」分支处理。 |
| **控制** | **循环开始** | `Repeat` | 顶部斜切六边形 | 1 入（`In`）；2 出（`Body` 循环体 `↻` / `Next` 循环结束出口 `→`） | 有界循环起点。配置 **循环次数（`RepeatCount`）** 与 **配对节点（`BoundaryId` → `RepeatEnd`）**，如本站重复工艺 5 次。 |
| **控制** | **循环结束** | `RepeatEnd` | 底部斜切六边形 | 1 入（`In`） / 1 出（`Next`） | 与 `Repeat` 配对的循环边界节点，单轮执行到达此处后按剩余次数决定回跳或退出循环。 |
| **并行** | **分流** | `Fork` | 菱形网关（内含 `+` 标记） | 1 入（`In`）；2 出（`BranchA` A 路 / `BranchB` B 路） | 并行分流起点，将流程同时派发到两条独立支路（如左臂取片与右臂预热并行）。配对目标为 `Join`。 |
| **并行** | **双路汇合** | `Join` | 菱形网关（内含 `+` 标记） | 2 入（`BranchA` / `BranchB`）；1 出（`Next`） | 并行同步点（AND-Join）：**必须等待 A、B 两路全部到达后**才继续向下游流转；监控态自动显示 `等待 1/2`。 |
| **并行** | **择一汇合** | `Merge` | 菱形网关（内含 `×` 标记） | 多入（`In`） / 1 出（`Next`） | 互斥分支合并点（XOR-Merge）：任意一条上游分支到达即立刻继续向下游流转，常用于 `Decision` 后的路径汇合。未配对的 `Join` 支持一键转换为 `Merge`。 |

---

## 3. YFlowMonitor 生产流程监控视图

`YFlowMonitor` 专为设备主界面与生产监控场景打造，内置顶部实时状态胶囊、当前步/进度摘要、5 色状态图例、蛇形排版开关、自动跟随开关与适应画布按钮。

### 动态运行效果（并行 + 合流等待 + 流光推进）

![YFlowMonitor 动态运行演示](images/YFlowMonitorDemo.gif)

### 三种核心运行态实拍样式

#### ① 正常执行样式（已走绿 · 当前蓝流光 · 未走灰）

已完成步骤与走过的连线以**绿色**清晰标出当前实际路径；正在执行的节点以**品牌蓝双层呼吸边框**突出，进入该节点的连线带有动态流光圆点；未走过的下游保持柔和淡灰退居背景。

![YFlowMonitor 正常执行样式](images/YFlowMonitorNormal.png)

#### ② 并行合流等待样式（支路 A 完成绿 · 合流琥珀黄 `等待 1/2` · 支路 B 运行蓝）

在 `Fork → Join` 双路并行场景中，当支路 A（等离子清洗）先完成到达汇合口、支路 B（预热保温）仍在执行时，控件**自动推导**并将 `双路汇合` 渲染为**琥珀黄呼吸边框 + 内部 `等待 1/2`**，同时已到达的 A 入边亮绿、未到达的 B 入边保持淡灰，一眼看清卡在哪一路。

![YFlowMonitor 合流等待样式](images/YFlowMonitorWaiting.png)

#### ③ 错误 / 故障样式（警示红边框 + 故障原因 + 顶栏红徽章）

当设备返回故障或超时时，故障节点切换为**警示红边框与淡红底色**，节点内部直接展示故障原因（如 `真空度超时`），顶部状态胶囊同步变为红色「故障」并汇总已完成步数，便于操作员秒级定位。

![YFlowMonitor 故障样式](images/YFlowMonitorFault.png)

---

## 4. 节点与连线颜色语义速查表

| 运行态枚举 | 语义说明 | 节点颜色与视觉 | 连线颜色与视觉 |
| --- | --- | --- | --- |
| `Pending` | 未执行 | 柔和中性灰边框 + 淡灰文字（退居背景） | 淡灰细线 |
| `Completed` | 已走过 / 成功 | **绿色边框** + 浅绿底色（可显示耗时如 `300 ms`） | **实心绿色加粗线** |
| `Running` | 当前执行中（支持多路并行） | **高亮品牌蓝边框** + 柔和外圈呼吸光晕 | **高亮蓝加粗线 + 动态流光圆点** |
| `Waiting` | 条件 / 信号等待 | **琥珀黄边框** + 柔和呼吸光晕 | 上游已到达边为绿色 |
| `WaitingJoin` | 并行合流等待（自动推导） | **琥珀黄边框** + 呼吸光晕 + 菱形内显示 **`等待 1/2`** | **已到达支路亮绿，未到达支路淡灰** |
| `Failed` | 故障 / 超时 | **警示红边框** + 淡红底色 + 内部红字显示原因 | 警示红加粗线 |
| `Skipped` | 未命中分支 / 已跳过 | 淡灰边框 + 半透明底色 | 淡灰细线 |

---

## 5. 三种工业现场接入方式（内置跨线程安全）

`YFlowMonitor` 的所有状态更新方法均支持按 **`NodeId`、`ParameterKey`（业务键/PLC 步号）或 `Title`** 自动匹配节点，且**内置跨线程安全**（后台 PLC / 通讯线程可直接调用，无需手动 `Invoke`）。

### 方式 A：上位机调度代码直接上报（支持多路并行与自动合流推导）

```csharp
// 1. 载入与 YFlowEditor 相同的流程 JSON
monitor.LoadJson("recipe-flow.json");
monitor.YSerpentineLayout = true; // 可选：长流程启用蛇形折行

// 2. 新一轮生产开始
monitor.ResetRuntime();
monitor.MarkCompleted("start");

// 3. 按步上报（传 NodeId 或 ParameterKey 均可）
monitor.MarkRunning("step.load", "300 ms");
await equipment.LoadWaferAsync();
monitor.MarkCompleted("step.load", "300 ms");

// 4. 双路并行：两路同时亮蓝；armA 先完成时，Join 自动亮黄显示「等待 1/2」
monitor.MarkCompleted("fork");
monitor.MarkRunning("step.armA", "取片中");
monitor.MarkRunning("step.armB", "对准中");

// 5. 故障上报
monitor.MarkFailed("step.bond", "真空度超时");
```

### 方式 B：PLC 步号轮询一键对齐（`AdvanceTo`）

配置节点时将 `ParameterKey` 设为 PLC 步号（如 `"10"`、`"20"`、`"30"`），上位机轮询到当前步号后仅需一行代码——控件自动沿图谱将所有上游节点与连线标绿，当前步标蓝：

```csharp
// 定时器轮询 PLC 寄存器 D100
int plcStep = plc.ReadInt16("D100");
monitor.AdvanceTo(plcStep.ToString(), $"PLC Step {plcStep}");
```

### 方式 C：绑定内置 `YuiFlowExecution` 引擎自动同步

```csharp
var execution = new YuiFlowExecution(release);
monitor.SetDocument(release.Document);

// 每次 BeginStep / Confirm / Fail / RetryStep 后调用一行即可同步全图状态
monitor.SyncFromExecution(execution);
```
