# Yui.Forms 全库控件「大厂级开箱即用」分批体检与改造计划

> 本文档用于跨会话持续追踪 `Yui.Forms` 全部 **47 个公开控件** 的开箱即用体验、交互完整度、抗锯齿视觉质感与工业现场接入易用性改造。  
> 下次继续时，直接提示：**“请阅读 `Yui.Forms/docs/ControlAuditPlan.md`，继续执行下一批次体检与改造。”**

---

## 一、统一验收标尺（大厂级 WinForms 控件标准）

每个控件按以下 5 条标准逐一核查：

1. **开箱即用与空态友好**：拖入设计器、按 F5 运行就有清晰直观的交互入口，不出现“空白一片不知道怎么用”或把编辑功能藏在模态弹窗里的割裂体验。
2. **完整就地交互手感**：可编辑/可视口类控件支持右键快捷菜单、双击原地编辑/自适应、撤销重做（`Ctrl+Z / Ctrl+Y`）、悬停实时读数或光标反馈。
3. **API 直观与跨线程安全**：高频监控/设备回调方法（如 `SetImage`、`SetActualPoints`、`SetValue`、`MarkRunning`、`AdvanceTo` 等）内置 `InvokeRequired` 自动封送回 UI 线程。
4. **视觉高精度抗锯齿**：杜绝 GDI+ `PenAlignment.Inset` 毛边，统一采用浮点 `RectangleF` 内缩对齐 + `SmoothingMode.AntiAlias` + `PixelOffsetMode.HighQuality`；高 DPI 下文字与按钮动态测量宽度，绝不截断。
5. **100% 兼容与回归全绿**：
   - 全 5 个目标框架（`net48` / `net481` / `net8.0-windows` / `net9.0-windows` / `net10.0-windows`）0 警告 0 错误；
   - 所有新增可见属性/事件具备中文 `[Description]`，运行期只读属性标 `[Browsable(false)]`；
   - 通过 `Yui.Forms.Demo.exe --designer-check` / `--layout-check` / `--check`（零 GDI/USER 句柄泄漏）。

---

## 二、总体进度总览

| 批次 | 主题范围 | 控件数量 | 当前状态 |
| --- | --- | :---: | --- |
| **基线** | 节点流程编排与生产监控 | 2 | ✅ **已完成并发布 `0.2.1`** |
| **第 1 批** | 交互式编辑与图表曲线 | 7 | ✅ **代码已落地**（待最终 commit & push） |
| **第 2 批** | 数据表格与诊断视图 | 8 | ✅ **代码已落地** |
| **第 3 批** | 半导体晶圆、料盘与腔室工位 | 10 | ✅ **代码已落地** |
| **第 4 批** | 伺服运动、I/O 与联锁通讯 | 6 | ✅ **代码已落地** |
| **第 5 批** | 基础输入、导航容器与权限弹窗 | 14 + 弹窗族 | ✅ **全部 5 批已完成** |

---

## 三、已完成批次记录

### ✅ 基线：流程编排与监控（已发布 NuGet `0.2.1` + 推送 GitHub）
- **`YFlowEditor`**：内置开箱即用工作台（顶部工具栏、左侧分组节点库、右侧实时属性检查器、右下角缩放条）、右键新建节点、空端口拖线新建并连接、双击/`F2` 原地改名、多选批量删除、`Ctrl+C/V/D/A`、`空格+左键`平移。
- **`YFlowMonitor`**：配套生产流程实时监控视图、7 态节点/4 态连线语义着色（自动推导合流等待 `1/2` 与入边绿/灰）、跨线程安全 API（`MarkRunning/Completed/Waiting/Failed`、`AdvanceTo`、`SyncFromExecution`）、蛇形布局与动态测宽顶栏。
- **全库底座**：`YuiPaint.FillRounded` 与 `YuiFlowNodeVisuals.Draw` 去毛边抗锯齿重构。

### ✅ 第 1 批：交互式编辑与图表曲线（7 个，代码已完成，尚未 commit）
1. **`YProcessCurveEditor`**（已升级）：
   - 双击曲线/空白自动插入拐点；双击已有拐点弹出精确时间/数值/阶段名编辑框；
   - 右键菜单支持精确编辑、删除拐点、指定通道加点、撤销/重做；
   - 内置 32 步 `Ctrl+Z / Ctrl+Y` 撤销重做、`PixelOffsetMode.HighQuality`、跨线程安全 `SetActualPoints`。
2. **`YVisionView`**（已升级，空图像右键问题已修）：
   - 右键轻点弹出上下文菜单（有图时右键按住拖动仍保留平移；无图时右键直接弹菜单）：适应窗口、100% 原始尺寸、切换十字准星、切换 ROI 开关及矩形/圆形/旋转框形态、打开本地图像、**载入示例对位靶标**、另存当前图像；
   - 补齐 `PixelOffsetMode.HighQuality` 与跨线程安全 `SetImage / SetOverlays`。
3. **`YTrendChart`**（已升级）：
   - 鼠标悬停实时追踪虚线游标与顶部浮动读数（左键仍可锁定游标；右键有锁定时清游标，无锁定时弹菜单切换暂停/继续与清空采样）；
   - 补齐 `PixelOffsetMode.HighQuality`。
4. **`YGauge`**（已升级）：
   - 中央数值读数按表盘尺寸自动放大加粗；补齐 `PixelOffsetMode.HighQuality` 与跨线程安全 `SetValue`。
5. **`YParameterEditor` / `YReplayTimeline` / `YStepTimeline`**：体检通过，保持现状（兼顾已有回归测试契约）。

---

## 四、待执行批次清单

### ✅ 第 2 批：数据表格与诊断视图（8 个，代码已完成）
1. **`YLogView`**（已升级）：
   - 右键快捷菜单（复制选中行 `Ctrl+C` / 复制全部日志 / 导出日志文件… / 切换自动滚动 / 切换按严重等级着色 / 清空日志）；
   - 新增 `Ctrl+C` 复制快捷键、跨线程安全 `Post(...)` 方法与可选 `YColorizeSeverity` 彩色日志属性（WARN 琥珀黄、ERROR/CRIT 警示红，默认关闭保持既有原生横向滚动条测试 100% 兼容）。
2. **`YHexView`**（已升级）：
   - 为报文列表与字节视图新增右键快捷菜单（复制选中帧 Hex 字节串 / 复制 ASCII / 切换自动跟随最新帧 / 清空报文列表）。
3. **`YDataGridView`**（已升级，同步惠及 **`YAlarmList` / `YKeyValueList` / `YRecipeCompare`**）：
   - 当宿主未自定义 `ContextMenuStrip` 时，右键数据单元格自动选中并弹出「复制单元格」「复制整行」菜单。
4. **`YTreeGrid`**（已升级）：
   - 当宿主未自定义 `ContextMenuStrip` 时，右键弹出「复制当前行」及树模式下的「全部展开 / 全部折叠」。
5. **`YPager`**：体检通过，保持现状。

### ✅ 第 3 批：半导体晶圆、料盘与腔室工位（10 个，代码已完成）
1. **`YWaferHeatmap`**（已升级）：新增右键快捷菜单（切换色阶 Thermal/Viridis/CoolWarm、显隐采样点/右侧色标/Notch、复制 TTV 与均匀性统计摘要、导出 PNG 图片）+ `PixelOffsetMode.HighQuality`。
2. **`YWaferMap`**（已升级）：新增右键轻点菜单（不冲突右键拖动平移：复位视图、显隐十字准星/Bin 图例/Notch、复制良率统计摘要、导出 PNG 图片）。
3. **`YTrayMap` & `YChamberCard`**（已升级）：新增右键实用菜单（`YTrayMap` 复制已选格位/清除选择；`YChamberCard` 复制腔室实时指标摘要）+ `PixelOffsetMode.HighQuality`。
4. **`YThermalZoneBar` / `YWaferView` / `YRobotArmView` / `YSlotMap` / `YLoadPortMap` / `YTowerLight`**：统一补齐 `PixelOffsetMode.HighQuality` 抗锯齿，并为 `YThermalZoneBar` 补充跨线程安全 `PostZones`。

### ✅ 第 4 批：伺服运动、I/O 与联锁通讯（6 个，代码已完成）
1. **`YMotionJogPanel`**（已升级）：新增跨线程安全 `PostFeedback(YuiAxisFeedback)`。
2. **`YAxisView`**（已升级）：`OnPaint` 补齐 `SmoothingMode.AntiAlias` + `PixelOffsetMode.HighQuality`。
3. **`YE84SignalPanel`**（已升级）：新增跨线程安全 `PostPort(...)`、右键「复制 E84 握手信号快照」与 `PixelOffsetMode.HighQuality`。
4. **`YIoMonitor` & `YConnectionStatus`**（已升级）：新增跨线程安全 `PostState` / `PostStates`。
5. **`YInterlockPanel`**：已自动继承 `YDataGridView` 右键复制能力，体检通过。

### ✅ 第 5 批：基础输入、导航容器与权限弹窗（14 个 + 弹窗族，代码已完成）
1. **高精度抗锯齿统一收口**：`YuiAuthStatusBar`、`YuiDialog`、`YuiModalForm`、`YuiNavMenu`、`YuiToast` 补齐 `PixelOffsetMode.HighQuality`；其余圆角控件（`YButton / YCard / YSwitch / YTabControl / YProgressBar / YStatusBadge`）均统一走重构后的 `YuiPaint.FillRounded`，全库零 `PenAlignment.Inset`。
2. **后台线程安全推送**：`YProgressBar.PostValue`、`YStatusBadge.PostStatus`、`YuiToast.Post`（不破坏原有 `Show` 的线程检查测试）。

### ✅ 额外收口：全部 46 个工具箱控件默认尺寸像素扫描
1. **`YConnectionStatus`**：开启 `AutoSize = true`（`GrowAndShrink`）+ `GetPreferredSize` + 无明细隐藏 `summary`，默认由 `240×58` 收紧至 `83×26`（填充率 `100% × 96%`），设置 `YDetail` / 时间戳自动撑开。
2. **`YLoadPortMap` / `YMotionJogPanel` / `YTowerLight`**：分别收紧 `DefaultSize` 至 `280×576`、`440×114`、`180×126`，消除工具箱拖放后的多余留白。

---

## 五、验收与发布记录（v0.2.2）

- **5 目标框架构建**：`net48` / `net481` / `net8.0-windows` / `net9.0-windows` / `net10.0-windows` 全部 `0 警告 / 0 错误`。
- **全量回归（`Yui.Forms.Demo.exe --check`）**：
  - 47 个公开控件功能全通；
  - 47 个 `Y*` 控件（46 个工具箱项）、511 条中文设计器属性/事件说明全部通过；
  - 27 示例 × 5 轮资源泄漏检测：GDI `102 -> 102`、USER `59 -> 59`（零泄漏）；
  - 27 示例 × 多分辨率 × 最小尺寸 × Light/Dark 双主题布局全部通过。
- **文档与版本**：已更新 `docs/releases/0.2.2.md`、`CHANGELOG.md` 与 `Yui.Forms.csproj`（`0.2.2`）。
