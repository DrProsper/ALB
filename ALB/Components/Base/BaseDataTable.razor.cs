using ALB.CommonLibrary;
using ALB.Library;

namespace ALB.Components.Base;

[CascadingTypeParameter(nameof(TItem))]
public partial class BaseDataTable<TItem> where TItem : class, new()
{
#nullable disable
    private MudTable<TItem> MudTableRef { get; set; }
#nullable restore
    public IEnumerable<TItem?>? Items { get; set; }
    [Parameter] public Func<ListOptions, Task<IEnumerable<TItem>>>? LoadData { get; set; }
    [Parameter] public Func<ListOptions, Task<int>>? CalcItemsCount { get; set; }

    /// <summary>
    /// Заголовок для таблицы. Располагается сверху.<br/>
    /// В конце заголовка будет кнопка <see cref="ButtonClose"/>
    /// </summary>
    [Parameter] public string Title { get; set; } = String.Empty;

    /// <summary>
    /// Выбранная строка с обратным вызовом для @bind-SelectedRow
    /// </summary>
    [Parameter] public TItem? SelectedRow { get; set; }

    [Parameter] public int Elevation { get; set; }

    [Parameter] public EventCallback<TItem> SelectedRowChanged { get; set; }

    [Parameter] public EventCallback<string> SearchStringChanged { get; set; }

    [Parameter] public Func<TItem, int, string>? RowClassFunc { get; set; }

    [Parameter] public RenderFragment? HeaderContent { get; set; }

    [Parameter] public RenderFragment<TItem>? RowTemplate { get; set; }

    #region Buttons
    [Parameter] public bool ShowButtons { get; set; } = true;
    [Parameter] public EventCallback AddRow { get; set; }
    [Parameter] public EventCallback EditRow { get; set; }
    [Parameter] public EventCallback DeleteRow { get; set; }

    /// <summary>   
    /// Дополнительные кнопки к стандартным Add, Edit, Delete
    /// </summary>
    [Parameter] public RenderFragment? ButtonRowAddTemplate { get; set; }

    [Parameter] public bool HideCloseButton { get; set; }

    #endregion

    [Parameter] public string MaxHeight { get; set; } = "300px";

    [Parameter] public string MaxWidth { get; set; } = "800px";

    #region Paging
    /// <summary>
    /// Предназначен для сохранения и восстановления состояния пейджера.
    /// </summary>
    [Parameter] public ListOptions ListOptions { get; set; } = new();

    [Parameter] public string PagerKey { get; set; } = typeof(TItem).Name + AppOptions.PagerSuffix;

    /// <summary>
    /// Показывать пэйджер или нет
    /// По-умолчанию - true
    /// </summary>
    [Parameter] public bool ShowPager { get; set; } = true;
    public int SelectedPage { get; set; } = 1;
    public int PagesCount => (TotalItems + ListOptions.Pager.PageSize - 1) / ListOptions.Pager.PageSize;
    #endregion

    private int TotalItems { get; set; }
    private bool Loading { get; set; } = true;
    private string SelectedBgColor => LayoutSrv.CurrentPalette.PrimaryDarken;
    private string SelectedTextColor => LayoutSrv.CurrentPalette.PrimaryContrastText.Value;
    protected override async Task OnInitializedAsync()
    {
        if (ShowPager && !string.IsNullOrEmpty(PagerKey))
        {
            ListOptions = (await LocalStorage.GetAsync<ListOptions>(PagerKey)).Value;
        }
        await base.OnInitializedAsync();
    }

    /// <summary>
    /// Обновляет данные списка и количество записай для пейджера
    /// </summary>
    /// <returns></returns>
    public async Task Refresh2()
    {
        Loading = true;
        Items = await LoadData?.Invoke(ListOptions)!;
        TotalItems = await CalcItemsCount?.Invoke(ListOptions)!;
        Loading = false;
    }

    /// <summary>
    /// Обновляет только данные списка.
    /// </summary>
    /// <returns></returns>
    public async Task ReloadPage()
    {
        Loading = true;
        Items = await LoadData?.Invoke(ListOptions)!;
        Loading = false;
    }

    // TODO Сделать возможность изменить количество строк
    private async Task PageSizeChanged(int obj)
    {
        ListOptions.Pager.PageSize = obj;
        await SavePagerOptions();
    }

    private async Task SavePagerOptions()
    {
        await LocalStorage.SetAsync(PagerKey, ListOptions);
    }

    private async Task RowClick(TableRowClickEventArgs<TItem> arg)
    {
        if (arg.MouseEventArgs.Detail == 2)
        {
            await EditRow.InvokeAsync();
        }
    }

    private async Task PageChanged(int i)
    {
        ListOptions.Pager.Page = i;
        await SavePagerOptions();
        await ReloadPage();
    }

    private async Task SearchChanged(string text)
    {
        if (ListOptions.SearchColumns != null) ListOptions.SetSearch(ListOptions.SearchColumns, text);
        await SearchStringChanged.InvokeAsync(text);
        await Refresh();
    }

    public Task SetSelectedItem(TItem item)
    {
        MudTableRef.SetSelectedItem(item);
        return Task.CompletedTask;
    }

    private async Task<TableData<TItem>> ServerData(TableState state, CancellationToken token)
    {
        ListOptions = state.ToListOptions(ListOptions);

        var items = await LoadData?.Invoke(ListOptions)!;
        var totalItems = await CalcItemsCount?.Invoke(ListOptions)!;
        return new TableData<TItem> { Items = items, TotalItems = totalItems };
    }

    private async Task SelectedItemChanged(TItem arg)
    {
        SelectedRow = arg;
        await SelectedRowChanged.InvokeAsync(arg);
    }

    /// <summary>
    /// Для внешнего вызова обновления гриды
    /// </summary>
    /// <returns></returns>
    public async Task Refresh()
    {
        await MudTableRef.ReloadServerData();
    }
}
