# 设备故障回放文件

[项目主页](../README.md) · [使用手册](UserGuide.md) · [综合业务案例](ApplicationExamples.md) · [版本更新](../CHANGELOG.md)

在 Yui.Forms Demo 主窗体打开 **故障回放**，点 **导入记录** 选择 XML。内置样例仍可随时切回。可先下载或复制 [示例记录](examples/device-replay.xml)，其中包含乱序记录、毫秒级的报警和报文，以及压力反馈中断和恢复。

导入成功后从首个时刻开始，时间栏使用电脑的本地时区。**上一时刻**、**下一时刻**和滑块按时间点定位。播放按文件里的真实时间差以 1 倍速推进。报警或报文发生在两条采样之间时，游标停在该事件的时间，点位和料槽沿用上一条采样。XML 顺序不影响回放。同一时刻的多条报警或报文按文件顺序保留，可分别选择。

## XML 结构

根元素为 `<yuiReplay version="1">`。根元素下可以混放 `sample`、`alarm` 和 `frame`。每类记录都有 `time` 属性，使用带时区的 ISO 8601 时间，例如 `2026-12-01T16:00:00.250+08:00` 或 `2026-12-01T08:00:00.250Z`。报警和报文时间须处于首尾采样之间，含两个端点。

| 元素 | 必填属性 | 可选属性 |
| --- | --- | --- |
| `sample` | `time`、`interlock`、`reason` | `pressure` 为 kPa，范围 ±1,000,000。`pressureReady` 和 `carrierPresent` 使用 `true` 或 `false`。省略压力会形成趋势断点，省略点位会显示未知。 |
| `slot`，放在 `sample` 中 | `port`、`number`、`status` | `waferId`。当前 Demo 有两联 LP，每联两槽，联号和槽号从 1 开始。每条采样描述当时的完整状态，省略的槽位按空槽处理。 |
| `alarm` | `time`、`severity`、`source`、`message`、唯一 `id` | `acknowledged` 默认为 `false`。 |
| `frame` | `time`、`direction`、`hex` | `error` 默认为 `false`，也可附 `note`。十六进制可以连写，也可以用空白分隔。 |

- `interlock` 取 `Unknown`、`Satisfied`、`Blocked`、`Fault` 或 `Stale`。把鼠标移到联锁状态上可查看完整 `reason`。
- `status` 取 `Empty`、`Ready`、`Processing`、`Completed` 或 `Alarm`。`Empty` 时省略 `waferId`。
- `severity` 取 `Info`、`Warning`、`Error` 或 `Critical`。`direction` 取 `Send` 或 `Receive`。
- `reason`、`waferId`、`source` 和 `id` 最长 128 字符。`message` 和 `note` 最长 512 字符。可选字段无值时直接省略。

文件最大 4 MiB，允许 1 至 10,000 条采样、最多 1,000 条报警、2,048 帧报文。单帧最多 65,536 字节，全部报文合计最多 1 MiB。采样时刻按 UTC 判重。格式错误会提示行号并保留正在查看的记录。

当前 Demo 展示腔体压力、`X01` 压力反馈、`X02` 载具到位、两联 LP、联锁、报警和报文。现场采集程序可以按这个格式导出用于排查的一段记录。

## 性能验收

在 `Yui.Forms` 目录运行以下命令。检查自动生成 10,000 条采样、1,000 条报警和 2,048 帧报文，报文合计 1 MiB。程序在三种窗口尺寸分别测量导入、定位和趋势渲染，连续播放期间每 5 秒记录时钟延迟、内存和句柄。窗口关闭后会检查对象与句柄是否回收。日志中的播放延迟为观察计时器采到的录制时间差，趋势渲染耗时来自每种窗口的一次离屏绘制。每次窗口轮换会单独记录尺寸设置与后续显式布局的耗时。尺寸设置触发的子控件布局和同步背景绘制计入尺寸设置耗时。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -c Release -f net10.0-windows -- --replay-soak 120 .\artifacts\replay-soak-net10.log
```
