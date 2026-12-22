# YTreeGrid 平面表与树表

[项目主页](../../README.md) · [使用手册](../UserGuide.md) · [多腔体看板](../ChamberGuide.md) · [流程编排与监控](../FlowGuide.md) · [逐控件示例](../ControlExamples.md) · [版本更新](../../CHANGELOG.md)

在 VS 属性窗口的 **Yui.Forms** 分类设置 **显示模式**。CEID 页使用 `Tree`，通过父节点 ID 建立 CEID → RPTID → VID 的层级。VID、ECID 页可以使用 `Flat`，每条记录占一行，首列使用普通单元格对齐。现有数据绑定、注解、JSON 和字典入口均可继续使用。平面模式也会显示输入中的子节点。

## 普通表格示例

```csharp
var table = new YTreeGrid
{
    Dock = DockStyle.Fill,
    YDisplayMode = YuiTreeGridDisplayMode.Flat,
    YTreeColumnHeader = "VID",
    YTreeColumnSortable = true,
    YAutoColumnWidth = true,
    YShowIndexColumn = true,
    YShowCheckColumn = true,
    YStripe = true,
    YShowOverflowToolTip = true,
    YPaginationEnabled = true,
    YPageSize = 25
};

table.SetColumns(
    new YuiTreeGridColumn("名称", "Name", 180, null, true, 80, sortable: true),
    new YuiTreeGridColumn("当前值", "Value", 125, "N1", false, 72,
        alignment: DataGridViewContentAlignment.MiddleRight, sortable: true));
table.SetNodes(new[]
{
    new YuiTreeGridNode("vid:1", null, "1", new object?[] { "Clock", 23.5m }),
    new YuiTreeGridNode("vid:2", null, "2", new object?[] { "ControlState", 1 })
});
table.SetColumnFilter(1, value => value is string text && text.Contains("Clock"));
table.ClearFilter();
table.SetSort(2, SortOrder.Descending);
table.CellContextClick += (_, e) => Debug.WriteLine($"{e.NodeId} / {e.FieldName}");
```

排序、筛选和单元格事件使用网格逻辑列号：首列为 0，第一个附加列为 1。前置的复选、序号和详情列不改变数据列号。当前行由 `SelectedNodeId` 表示，批量勾选通过 `GetCheckedNodeIds()` 读取。表头复选框作用于当前页。

## 导入与刷新数据

| 数据来源 | 接入方式 |
| --- | --- |
| 一行一个节点 | `SetNodes(nodes)`。每行填写唯一 ID、父 ID、首列文字及 `Values`。根节点的父 ID 为 `null`。 |
| 二维位置数据 | `SetRows(rows)`。每行依次填写 ID、父 ID、首列文字、各附加列的值。支持交错数组和列表数组。 |
| 以 ID 为键的字典 | `BindRowsById(rows)` 按列绑定字段读取对象或字典值。`SetNodesById(rows)` 也接受父 ID、文字和附加值的元组。 |
| 对象列表或 BindingSource | 设置 `YDataSource`，使用 `YNodeIdMember`、`YParentIdMember`、`YTextMember` 和列的绑定字段进行映射。修改数据后调用 `RefreshDataSource()`。 |
| 带子节点属性的业务对象 | 使用 `SetTree<T>(roots, id, text, children)`，或在绑定列表时设置 `YChildrenMember`。属性可用 `YuiTreeGridColumnAttribute` 标记为显示列。 |
| JSON 对象数组或位置数组 | 使用 `YNodesJson`、`SetNodesJson(json)` 或 `LoadJson(path)`。默认对象字段为 `Id`、`ParentId`、`Text` 和 `Values`。 |

例如，将 JSON 的 `Status` 字段映射到状态列：

```csharp
var jsonTree = new YTreeGrid { YTreeColumnHeader = "区域 / 设备" };
jsonTree.SetColumns(new YuiTreeGridColumn("状态", "Status"));
jsonTree.SetNodesJson(@"[
    {""Id"":""area"", ""Text"":""装配区""},
    {""Id"":""plc"", ""ParentId"":""area"", ""Text"":""PLC-01"", ""Status"":""在线""}
]");
jsonTree.TrySelectNode("plc");
```

刷新树时会按稳定 ID 保留仍有效的展开状态和选中行。子节点可以先于父节点传入，同级顺序来自输入。重复 ID、缺失父节点或循环关系会使当前导入失败，已显示的有效数据继续保留。数据采集频率较高时，可以先聚合快照，再在 UI 线程提交更新。

## 树表格和高级功能

- `SetFilter` 可按整行筛选，`SetColumnFilter` 可按原始列值筛选。多个条件同时生效。树模式在筛选期间展开匹配路径，清除筛选后恢复之前的展开状态。
- `SetSort` 在平面模式对整表排序，在树模式对同级节点排序。可传自定义比较器。允许表头排序时，点击可切换升序、降序和原始顺序。
- `YShowSummary`、`YSummaryFields` 和 `YSummaryScope` 控制底部汇总，默认按已加载叶子计算。只汇总数值类型。
- `YFrozenColumnCount` 固定前置数据列。复选、序号和详情操作列启用时一并固定。
- `YFrozenRightColumnCount = 1` 固定最后一列，可和固定前列一起使用。首列和已固定的前列优先保留在主区。右固定区和主区共用行选择、排序、分页及编辑。其余列仍可按比例填满。右固定区宽度不足时，可通过自己的水平滚动条查看被裁切的列。
- 懒加载在 `YuiTreeGridNode` 上标记 `hasUnloadedChildren: true` 并设置 `ChildLoader`。加载器只返回请求节点的直属子节点，允许子节点继续标记为待加载。失败从 `ChildLoadFailed` 接收，可再次展开重试。
- `YShowDetailsColumn` 与 `RowDetailsFactory` 在表格下方提供一个详情区。工厂每次返回新建的未挂载控件，由表格负责释放。详情行离开当前投影或页面时关闭。
- `CellFormatting` 可调整当前单元格的文字和样式。回调可能随重绘重复调用，适合直接格式化已有值。

## 合并单元格

用首格的稳定节点 ID、起始数据列和列数描述横向合并。最后可以继续传入要合并的后续节点 ID。

```csharp
table.SetCellSpans(new[]
{
    // 将 vid:1、vid:2 两行的第 1～2 数据列合并。
    new YuiTreeGridCellSpan("vid:1", 1, 2, "vid:2")
});
```

合并区域显示首格的格式化内容。点击区域内任意位置都定位到首格，方向键和 Tab 会跳过覆盖格。合并区域默认只读。树形模式保留首列展开交互，纵向合并的节点必须有相同父节点。平面模式也可合并首列。

合并只在同一页、同一固定区内生效。排序、筛选或翻页使指定行无法连续显示时，数据按原单元格显示。VS 属性窗口的 **启用单元格合并** 可以临时暂停合并。通过 `GetCellSpan(nodeId, columnIndex)` 查询当前页的有效区域，通过 `ClearCellSpans()` 清除定义。

在 VS 属性窗口同时开启 **允许编辑** 和 **允许编辑合并单元格**，或使用下面的代码。合并首格所在列还要设置为可编辑。

```csharp
table.YAllowEditing = true;
table.YAllowMergedCellEditing = true;
// 参数是从 0 开始的附加列索引。命中合并区域时自动编辑首格。
table.BeginEdit("vid:2", 0);
```

双击合并区域或按 F2 会打开首格的编辑器，校验和提交事件返回首格的节点 ID 和绑定字段。覆盖格保留各自的原始值。校验失败时仍可在同一编辑器纠正输入，按 Esc、滚动离开或翻页会取消尚未提交的编辑。

## 按行 ID 批量刷新

实时更新可以复用初次加载时的 ID。列索引从 0 开始，0 是首列标题，1 是第一条附加列。批量更新返回实际变化的行数。

```csharp
int changedRows = tree.UpdateCells(new[]
{
    new YuiTreeGridCellUpdate("ceid:1/rpt:1001/vid:1", 0, "VID 1"),
    new YuiTreeGridCellUpdate("ceid:1/rpt:1001/vid:1", 2, "在线")
});
```

请在 UI 线程提交。同一批次重复填写同一行和列时，最后一个值生效。ID 或列索引无效时整批拒绝。留在当前视图中的行继续按 ID 匹配选中和合并状态，勾选、展开仍沿用原 ID。数据有独立的业务源时，先更新业务源，再把变化推送给控件。更新涉及排序或列筛选时会重新排列结果。自定义整行筛选可以依赖任意字段，因此每次有实际变化都会重新计算。新增、删除或移动节点时使用快照或相应的节点 API。

## 复制和导出

```csharp
copyButton.Click += (_, _) => tree.CopySelectedRow();
exportButton.Click += (_, _) =>
{
    using var writer = new System.IO.StreamWriter("variables.csv", false,
        new System.Text.UTF8Encoding(true));
    tree.ExportVisibleRowsCsv(writer);
};
```

复制输出列标题和选中行，可直接粘贴到电子表格。CSV 导出按当前排序和筛选输出本地所有页的投影，树形模式只导出已展开而可见的子行。外部分页时导出已加载的那一页。合并格各自导出底层数据值。以 `=`、`+`、`-`、`@` 开头的文本带有单引号前缀，以便电子表格按文本打开。

## 普通表格接入服务器分页

设置 `YDisplayMode = YuiTreeGridDisplayMode.Flat`，关闭表内分页 `YPaginationEnabled`，再添加独立的 `YPager`。使用 `YuiTreeGridPaging` 把页码、页容量、筛选条件和排序字段发给宿主。表头排序字段使用列的绑定字段，需在列上开启 `Sortable`。应用自行校验可排序字段和筛选参数。

```csharp
// 在窗体 UI 线程中配置。grid 和 pager 已放入窗体。
grid.YDisplayMode = YuiTreeGridDisplayMode.Flat;
grid.YPaginationEnabled = false;
var paging = new YuiTreeGridPaging(grid, pager);

paging.PageRequested += async (_, request) =>
{
    try
    {
        // 应用接口读取一页，并提供符合条件的总行数。
        var page = await LoadPageAsync(request.PageNumber, request.PageSize,
            request.Filter, request.SortKey, request.SortDirection);
        var rows = page.Items.Select(item => new YuiTreeGridNode(
            item.Id, null, item.Caption, new object[] { item.State }));
        paging.TryApplyPage(request, rows, page.TotalItems);
    }
    catch (Exception ex)
    {
        paging.TrySetError(request, ex.Message);
    }
};

paging.Reload();
searchBox.TextChanged += (_, _) => paging.SetFilter(searchBox.Text);
```

返回数据时使用该次查询的原始请求对象。若用户已触发新查询，旧响应会被忽略。失败时 `ErrorText` 提供错误原因，并保留上次成功的数据。示例中的 `await` 回到窗体线程，其他后台调用方式需要通过 `BeginInvoke` 把结果交给 UI 线程。