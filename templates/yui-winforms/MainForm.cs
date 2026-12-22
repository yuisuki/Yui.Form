using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Yui.Forms;

namespace YuiWinFormsApp;

public sealed class MainForm : YForm
{
    private readonly TableLayoutPanel shell;
    private readonly YNavMenu navMenu;
    private readonly YPage overviewPage;
    private readonly YPage settingsPage;

    public MainForm()
    {
        Text = "YuiWinFormsApp · 设备上位机工作台";
        YChromeStyle = YuiFormChromeStyle.Custom;
        YSubtitle = "Yui.Forms 1.2.0";
        YShowThemeToggle = true;
        ClientSize = new Size(1080, 680);
        MinimumSize = new Size(820, 540);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Microsoft YaHei UI", 10f);

        shell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty
        };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        navMenu = new YNavMenu { Dock = DockStyle.Fill, Margin = Padding.Empty };
        navMenu.SetItems([
            new YuiNavItem("overview", "设备总览", YuiIconKind.Home, "运行监控"),
            new YuiNavItem("settings", "参数与外观", YuiIconKind.Sliders, "系统维护")
        ]);

        overviewPage = BuildOverviewPage();
        settingsPage = BuildSettingsPage();
        settingsPage.Visible = false;

        var pageHost = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
        pageHost.Controls.AddRange([overviewPage, settingsPage]);

        navMenu.SelectedItemChanged += (_, _) =>
        {
            overviewPage.Visible = navMenu.SelectedKey == "overview";
            settingsPage.Visible = navMenu.SelectedKey == "settings";
        };

        shell.Controls.Add(navMenu, 0, 0);
        shell.Controls.Add(pageHost, 1, 0);
        Controls.Add(shell);
    }

    private YPage BuildOverviewPage()
    {
        var page = new YPage
        {
            Dock = DockStyle.Fill,
            YShowHeader = true,
            YPageTitle = "设备运行总览",
            YPageSubtitle = "内置 YForm 自绘标题栏 + YNavMenu 矢量图标导航 + YPage 生命周期 + YModalForm 弹窗",
            YPadding = new Padding(20, 14, 20, 16)
        };

        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, WrapContents = false };
        var btnEdit = new YButton { Text = "编辑工艺参数", YIcon = YuiIconKind.Edit, YVariant = YuiButtonVariant.Primary, AutoSize = true, YMargin = new Padding(0, 4, 10, 0) };
        var btnRun = new YButton { Text = "执行自检", YIcon = YuiIconKind.Play, YVariant = YuiButtonVariant.Secondary, AutoSize = true, YMargin = new Padding(0, 4, 10, 0) };
        var btnCollapse = new YButton { Text = "折叠侧栏", YIcon = YuiIconKind.List, YVariant = YuiButtonVariant.Ghost, AutoSize = true, YMargin = new Padding(0, 4, 0, 0) };

        btnEdit.Click += (_, _) => OpenParameterModal();
        btnRun.Click += async (_, _) =>
        {
            btnRun.YLoading = true;
            btnRun.Text = "自检中...";
            await Task.Delay(1000);
            if (!btnRun.IsDisposed)
            {
                btnRun.YLoading = false;
                btnRun.Text = "执行自检";
                page.ShowToast("设备自检通过，状态正常", YuiToastKind.Success);
            }
        };
        btnCollapse.Click += (_, _) =>
        {
            navMenu.YCollapsed = !navMenu.YCollapsed;
            shell.ColumnStyles[0].Width = navMenu.YCollapsed ? navMenu.YCollapsedWidth : navMenu.YExpandedWidth;
            btnCollapse.Text = navMenu.YCollapsed ? "展开侧栏" : "折叠侧栏";
        };
        toolbar.Controls.AddRange([btnEdit, btnRun, btnCollapse]);

        var alert = new YAlert
        {
            Dock = DockStyle.Top,
            Height = 62,
            YType = YuiAlertType.Info,
            YTitle = "欢迎使用 Yui.Forms 1.2.0 工程模板",
            YDescription = "点击右上角太阳/月亮可切换浅色/深色主题，前往左侧「参数与外观」可一键切换全局品牌主色。",
            YMargin = new Padding(0, 10, 0, 10)
        };

        var steps = new YSteps
        {
            Dock = DockStyle.Top,
            Height = 76,
            YActiveStep = 2,
            YMargin = new Padding(0, 6, 0, 12)
        };

        page.Controls.AddRange([steps, alert, toolbar]);
        return page;
    }

    private YPage BuildSettingsPage()
    {
        var page = new YPage
        {
            Dock = DockStyle.Fill,
            YShowHeader = true,
            YPageTitle = "参数与品牌主题",
            YPageSubtitle = "通过 YuiTheme.ApplyPreset 一行代码切换全库品牌主色",
            YPadding = new Padding(20, 14, 20, 16)
        };

        var accentRow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, WrapContents = false };
        (string name, YuiAccentPreset preset)[] presets =
        [
            ("默认蓝", YuiAccentPreset.DefaultBlue),
            ("翡翠绿", YuiAccentPreset.Emerald),
            ("极客紫", YuiAccentPreset.Violet),
            ("工业橙", YuiAccentPreset.Amber),
            ("半导体青", YuiAccentPreset.Cyan),
            ("玫瑰红", YuiAccentPreset.Rose)
        ];
        foreach ((string name, YuiAccentPreset preset) in presets)
        {
            var btn = new YButton { Text = name, YVariant = YuiButtonVariant.Secondary, AutoSize = true, YMargin = new Padding(0, 4, 10, 0) };
            btn.Click += (_, _) =>
            {
                YuiTheme.ApplyPreset(preset);
                page.ShowToast($"已切换全局主色：{name}", YuiToastKind.Info);
            };
            accentRow.Controls.Add(btn);
        }

        var search = new YTextBox
        {
            Dock = DockStyle.Top,
            Height = 36,
            YPrefixIcon = YuiIconKind.Search,
            YClearable = true,
            YPlaceholderText = "输入参数关键字筛选（支持一键清空）",
            YMargin = new Padding(0, 10, 0, 10)
        };

        var pwd = new YTextBox
        {
            Dock = DockStyle.Top,
            Height = 36,
            YPrefixIcon = YuiIconKind.Lock,
            YShowPasswordToggle = true,
            UseSystemPasswordChar = true,
            Text = "Engineer@2026",
            YMargin = new Padding(0, 0, 0, 12)
        };

        page.Controls.AddRange([pwd, search, accentRow]);
        return page;
    }

    private void OpenParameterModal()
    {
        using var modal = new YModalForm
        {
            Text = "编辑工艺参数",
            ClientSize = new Size(420, 250),
            YShowFooter = true,
            YConfirmText = "保存",
            YCancelText = "取消",
            YPadding = new Padding(20, 14, 20, 10)
        };

        var txtRecipe = new YTextBox
        {
            Dock = DockStyle.Top,
            Height = 36,
            YPrefixIcon = YuiIconKind.File,
            YClearable = true,
            Text = "BOND-STD-265C"
        };
        var slider = new YSlider
        {
            Dock = DockStyle.Top,
            Height = 38,
            YMinimum = 100,
            YMaximum = 350,
            YValue = 265,
            YMargin = new Padding(0, 14, 0, 0)
        };
        modal.Controls.AddRange([slider, txtRecipe]);

        modal.ConfirmClosing += (_, e) =>
        {
            if (string.IsNullOrWhiteSpace(txtRecipe.Text))
            {
                ShowToast("配方名称不能为空", YuiToastKind.Warning);
                e.Cancel = true;
            }
        };

        if (modal.ShowDialogOn(this) == DialogResult.OK)
            ShowToast($"已保存配方 {txtRecipe.Text}（{slider.YValue}°C）", YuiToastKind.Success);
    }
}
