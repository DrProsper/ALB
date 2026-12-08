using ALB.CommonLibrary;
using ALB.Library;

namespace ALB.Components.Base;

[CascadingTypeParameter(nameof(TItem))]
public partial class BaseDataGridVirtual<TItem> where TItem : class, new()
{
    [Parameter] public Func<GridStateVirtualize<TItem>, CancellationToken, ListOptions, Task<GridData<TItem>>>? ReadData { get; set; }
    [Parameter] public TItem? SelectedRow { get; set; }
    [Parameter] public Func<TItem, int, string>? RowClassFunc { get; set; }
    [Parameter] public EventCallback<TItem> SelectedRowChanged { get; set; }
    [Parameter] public bool ShowButtons { get; set; } = true;
    [Parameter] public EventCallback AddRow { get; set; }
    [Parameter] public EventCallback EditRow { get; set; }
    [Parameter] public EventCallback DeleteRow { get; set; }
    [Parameter] public bool AddSearchString { get; set; }
    [Parameter] public EventCallback<string> OnSearch { get; set; }
    [Parameter] public SortMode SortMode { get; set; } = SortMode.Single;
    [Parameter] public RenderFragment? ToolBarContent { get; set; }
    [Parameter] public RenderFragment? DataGridColumns { get; set; }
    /// <summary>
    /// Дополнительные кнопки к стандартным Add, Edit, Delete
    /// </summary>
    [Parameter] public RenderFragment? AddButtonsTemplate { get; set; }
    /// <summary>
    /// Фрагмент для заголовка, располагающегося перед кнопками слева.
    /// Если кнопок нет, то вместо кнопок.
    /// </summary>
    [Parameter] public RenderFragment? DataGridLabel { get; set; }
    [Parameter] public string Title { get; set; } = String.Empty;
    [Parameter] public RenderFragment? DataGridAggregates { get; set; }

    /// <summary>
    /// Ширина грида в пикселях. Если не задано, то по ширине контейнера.
    /// По умолчанию 300px
    /// </summary>
    [Parameter] public int Width { get; set; } = 300;
    /// <summary>
    /// Высота грида в пикселях. По умолчанию 300px
    /// </summary>
    [Parameter] public int Height { get; set; } = 300;
    [Parameter] public string SelectedBgColor { get; set; } = "rgba(65, 65, 58, 0.7)";
    [Parameter] public string SelectedTextColor { get; set; } = "rgba(255, 255, 255, 1)";
    [Parameter] public RenderFragment? GridFooter { get; set; }

#nullable disable
    private MudDataGrid<TItem> DtGrid { get; set; }
    private MudMenu ContextMenu { get; set; }
#nullable restore
    private ListOptions ListOptions { get; set; } = new(true);
    private int TotalItems { get; set; }
    private string GridWidth => $"width: {Width}px; height: {Height}px;";
    private string GridHeight => $"{Height}px";


    private async Task SelectedItemChanged(TItem? arg)
    {
        await SelectedRowChanged.InvokeAsync(arg);
    }

    private string RowClassFunction(TItem arg1, int arg2)
    {
        if (RowClassFunc is not null)
        {
            return RowClassFunc(arg1, arg2);
        }

        if (arg1 == SelectedRow)
        {
            return "selected";
        }
        return "";
    }

    /// <summary>
    /// Для внешнего вызова обновления гриды
    /// </summary>
    /// <returns></returns>
    public async Task ReloadServerData()
    {
        if (DtGrid != null)
        {
            await DtGrid.ReloadServerData();
        }
    }

    private async Task<GridData<TItem>> ServerData(GridStateVirtualize<TItem> state, CancellationToken token)
    {
        ListOptions = state.ToListOptions(ListOptions);
        
        if (ReadData == null) return new GridData<TItem>();

        var result = await ReadData(state, token, ListOptions);
        TotalItems = result.TotalItems;
        StateHasChanged();
        return result;
    }

    private async Task ContextMenuClick(DataGridRowClickEventArgs<TItem> arg)
    {
        await SelectedRowChanged.InvokeAsync(arg.Item);
        await ContextMenu.OpenMenuAsync(arg.MouseEventArgs);
    }
}
