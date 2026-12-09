using ALB.CommonLibrary;
using ALB.Library;
using ALB.Resources;

namespace ALB.Components.Base;

[CascadingTypeParameter(nameof(TItem))]
public partial class BaseDataGridVirtual<TItem> where TItem : class, new()
{
    private const float DefaultRowHeight = 50;
    private const int UniformRowHeight = 44;
    private const int DefaultOverscanCount = 3;
    [Parameter] public Func<ListOptions, CancellationToken, Task<ListData<TItem>>>? ReadData { get; set; }
    [Parameter] public TItem? SelectedRow { get; set; }
    [Parameter] public Func<TItem, int, string>? RowClassFunc { get; set; }
    [Parameter] public EventCallback<TItem> SelectedRowChanged { get; set; }
    [Parameter] public bool ShowButtons { get; set; } = true;
    [Parameter] public EventCallback AddRow { get; set; }
    [Parameter] public EventCallback EditRow { get; set; }
    [Parameter] public EventCallback DeleteRow { get; set; }
    [Parameter] public string DeleteText { get; set; } = MainResources.Delete;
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
    [Parameter] public bool FullWidth { get; set; }
    [Parameter] public bool UniformRows { get; set; }
    [Parameter] public int OverscanCount { get; set; } = DefaultOverscanCount;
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
    private int TotalItems { get; set; }
    private string GridWidth => FullWidth ? "width: 100%; min-width: 0;" : $"width: {Width}px; height: {Height}px;";
    private string GridHeight => $"{Height}px";
    private string? GridRowStyle => UniformRows ? $"--alb-virtual-row-height: {UniformRowHeight}px;" : null;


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
        if (ReadData is null || token.IsCancellationRequested) return new GridData<TItem>();

        // Пока предыдущая порция отменяется, новый запрос может уже получить другой диапазон.
        var options = state.ToListOptions(new ListOptions(true));

        ListData<TItem> result;
        try
        {
            result = await ReadData(options, token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // Смена фильтра отменяет предыдущую выборку. Virtualize игнорирует данные отменённого запроса.
            return new GridData<TItem>();
        }

        if (!token.IsCancellationRequested && TotalItems != result.TotalItems)
        {
            TotalItems = result.TotalItems;
            StateHasChanged();
        }
        return new GridData<TItem> { Items = result.Items, TotalItems = result.TotalItems };
    }

    private async Task ContextMenuClick(DataGridRowClickEventArgs<TItem> arg)
    {
        await SelectedRowChanged.InvokeAsync(arg.Item);
        await ContextMenu.OpenMenuAsync(arg.MouseEventArgs);
    }
}
