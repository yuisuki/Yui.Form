# `dotnet new yui-winforms` 开箱项目模板

一键生成包含 `YForm`（自绘标题栏 + 明暗主题切换）+ `YuiTheme.AccentColor` 品牌换肤 + `YNavMenu`（矢量图标折叠导航）+ `YPage` 多页生命周期 + `YModalForm` 弹窗示例的完整 WinForms 工程。

## 本地安装与使用

```powershell
# 1. 从仓库安装本地模板（仅需执行一次）
dotnet new install .\Yui.Forms\templates\yui-winforms

# 2. 创建新项目（默认 net8.0-windows）
dotnet new yui-winforms -n MyEquipmentHmi

# 可选指定框架（net8.0-windows / net9.0-windows / net10.0-windows / net48）
dotnet new yui-winforms -n MyLegacyHmi --Framework net48

# 3. 运行
cd MyEquipmentHmi
dotnet run
```

## 卸载本地模板

```powershell
dotnet new uninstall .\Yui.Forms\templates\yui-winforms
```
