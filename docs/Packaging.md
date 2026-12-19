# NuGet 打包与验证

## 维护版本更新

每次迭代把变化写入 `docs/releases/<版本>.md`，并在根目录 `CHANGELOG.md` 添加同版本链接。正式发布前按真实变化填写 **新增**、**修复**，有明显行为改进时可加 **改进**。写清可见效果和必要的兼容说明。

`docs/NuGet.md` 保持为产品亮点模板。打包时会根据实际包版本读取同名更新文件，将它同时写入包内 `README.md` 和 `releaseNotes` 元数据。仓库 README 和使用手册继续维护在 GitHub。临时测试版本缺少同名更新文件时，包页面仍提供亮点和历史入口。

发布顺序为 GitHub 文档先上架，然后预览 NuGet 候选包的亮点、版本更新和手册链接，最后按目标版本发布。已经发布的包说明需要通过新版本更新。

GitHub 文档使用公开仓库 `yuisuki/Yui.Form` 的 `main` 分支。将文档包的 `README.md`、`CHANGELOG.md` 和 `docs/` 按原目录结构并入仓库根目录。确认书签和图片可访问后，再提交 NuGet 发布。正式版更改版本号时，同步新增对应版本的更新文件及版本索引。

## 构建与验收

以下命令在 `Yui.Forms` 目录执行。兼容性脚本用独立项目安装包，验证五个目标实际选到的程序集，并核对每个公开控件都有功能和布局检查。资源检查重复打开并关闭各示例，验证对象回收并记录 GDI、USER 句柄。

路线开发期间用 `./scripts/Test-Compatibility.ps1` 按当前源码临时打候选包并运行检查。完成本轮验收后统一确定发布版本。

```powershell
dotnet pack .\src\Yui.Forms\Yui.Forms.csproj -c Release -o artifacts
.\scripts\Test-Compatibility.ps1 -PackagePath .\artifacts\Yui.Forms.0.1.2.nupkg
```

可在独立进程中复测资源回收。以下命令生成 `net48` 目标的报告，包含回收的对象数量和预热后的 GDI、USER 句柄变化。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -c Release -f net48 -- --resource-check .\artifacts\resource-check-net48.log
```

单独查看布局时可输出 1024×768（4:3）、1280×720 和 1920×1080（16:9）的深浅主题截图。报告还包含各窗体最小尺寸及 LP 的 800×600 专项。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -c Release -f net10.0-windows -- --layout-check .\artifacts\layout
```

连续负载检查接受 15 至 86,400 秒。它会切换三种窗口尺寸，持续更新趋势和多联载具，循环筛选和分页 10,000 条报警，分批追加日志。趋势图在 UI 线程里渲染到离屏位图。每 5 秒写入窗口尺寸、计时器频率、绘图和批处理耗时、内存及 Windows GUI 句柄，并在关闭后检查句柄是否回到基线附近。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -c Release -f net10.0-windows -- --soak 120 .\artifacts\monitoring-soak.log
```

运行变长日志负载时改用 `--soak-variable-log`。报警、趋势和槽位沿用相同的监控负载，日志使用自动宽度。报告分别统计含超长报文的追加批次和其他批次的耗时。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -c Release -f net10.0-windows -- --soak-variable-log 120 .\artifacts\variable-log-monitoring.log
```

故障回放压力测试会自动生成接近容量上限的 XML，通过正常导入路径重复加载。在 4:3 和两种 16:9 窗口下分别测量导入、滑块定位和趋势渲染，然后按原始时间连续播放。报告记录播放进度、内存和 GDI／USER 句柄，并检查关闭后的资源回收。可指定 15 至 86,400 秒。

```powershell
dotnet run --project .\samples\Yui.Forms.Demo -c Release -f net10.0-windows -- --replay-soak 120 .\artifacts\replay-soak-net10.log
```

完整运行需要 .NET 8、9、10 的 Windows Desktop Runtime，以及 .NET Framework 4.8.1。`net48` 在只装有 4.8 的 Windows 上可以单独用 `-Framework net48` 验证。脚本会输出实际安装的 .NET Framework Release 值。

稳定版现场验收可先用 `--display-preflight <输出目录>` 在隐藏窗口中探测各屏实际 DPI、高对比度及 .NET Framework Release。用 `--display-check <输出目录>` 打开示例，核对窗体和可见子控件的 DPI，并保存每个 Demo 在各屏上的截图。用 `Test-DisplayAcceptance.ps1 -Profile MixedDpi125150` 可指定 125% 和 150% 实机双屏往返，用 `-Profile HighContrast` 要求系统开启高对比度，用 `-RequireNativeNet48` 要求以原生 .NET Framework 4.8 执行显示验收。缺少指定条件时命令返回失败。 [验收命令和记录](../ROADMAP.md#稳定版现场验收)
