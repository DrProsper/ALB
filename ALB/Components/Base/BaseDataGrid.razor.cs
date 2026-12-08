using ALB.CommonLibrary;

namespace ALB.Components.Base;

[CascadingTypeParameter(nameof(TItem))]
public partial class BaseDataGrid<TItem> where TItem : class, new()
{
    //[Parameter] public IEnumerable<TItem> Items { get; set; } = new List<TItem>();
    [Parameter] public Func<GridState<TItem>, CancellationToken, Task<GridData<TItem>>>? ReloadData { get; set; }
    //Func<ListOptions, Task<IEnumerable<TItem>>>? ReadData { get; set; }
    //[Parameter] public Func<ListOptions, Task<int>>? CalcItemsCount { get; set; }

    /// <summary>
    /// Выбранная строка с обратным вызовом для @bind-SelectedRow
    /// </summary>
    [Parameter] public TItem? SelectedRow { get; set; }
    [Parameter] public required Func<TItem, int, string> RowClassFunc { get; set; }
    [Parameter] public EventCallback<TItem> SelectedRowChanged { get; set; }

    [Parameter] public bool ShowButtons { get; set; } = true;
    [Parameter] public EventCallback AddRow { get; set; }
    [Parameter] public EventCallback EditRow { get; set; }
    [Parameter] public EventCallback DeleteRow { get; set; }
    
    [Parameter] public bool Sortable { get; set; } = true;
    [Parameter] public bool FixedHeader { get; set; }
    [Parameter] public string FixedHeaderDataGridMaxHeight { get; set; } = "800px";
    [Parameter] public string FixedHeaderDataGridHeight { get; set; } = "800px";

    [Parameter] public RenderFragment? ToolBarContent { get; set; }
    [Parameter] public RenderFragment? DataGridColumns { get; set; }
    [Parameter] public RenderFragment<TItem>? DetailsTemplate { get; set; }

    [Parameter]
    public bool ShowDetails
    {
        get => showDetails;
        set
        {
            showDetails = value;
            //ListOptions.ShowDetails = value;
            //            StateHasChanged();
        }
    }

    private bool showDetails;

    /// <summary>
    /// Дополнительные кнопки к стандартным Add, Edit, Delete
    /// </summary>
    [Parameter] public RenderFragment? ButtonRowAddTemplate { get; set; }

    /// <summary>
    /// Фрагмент для заголовка, располагающегося перед кнопками слева.
    /// Если кнопок нет, то вместо кнопок.
    /// </summary>
    [Parameter] public RenderFragment? DataGridLabel { get; set; }

    /// <summary>
    /// Заголовок для гриды. Располагается сверху.<br/>
    /// Если <see cref="DetailsTemplate" /> заполнен,
    /// то попкажется заголовок и переключатель <see cref="ShowDetails"/><br/>
    /// В конце заголовка будет кнопка <see cref="ButtonClose"/>
    /// </summary>
    [Parameter] public string Title { get; set; } = String.Empty;

    [Parameter] public int TotalItems { get; set; }
    [Parameter] public RenderFragment? DataGridAggregates { get; set; }

    [Parameter] public bool DetailRowStartsVisible { get; set; } = true;

    //[Parameter] public bool VirtualData { get; set; }
    //   [Parameter] public DataGridPagerPosition PagerPosition { get; set; } = DataGridPagerPosition.Top;

    /// <summary>
    /// Предназначен для сохранения и восстановления состояния пейджера.
    /// </summary>
    public ListOptions ListOptions { get; set; } = new();

    [Parameter] public string PagerKey { get; set; } = typeof(TItem).Name + AppOptions.PagerSuffix;

    private MudDataGrid<TItem>? DtGrid { get; set; }


    //   private IFluentColumn HeaderColumn1 { get; set; } = ColumnSize.Is7;

    //   private IFluentColumn HeaderColumn2 { get; set; } = ColumnSize.Is4;

    protected override Task OnInitializedAsync()
    {
        //_ = Refresh();
        return base.OnInitializedAsync();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            if (!string.IsNullOrEmpty(PagerKey))
            {
                ListOptions = (await LocalStorage.GetAsync<ListOptions>(PagerKey)).Value;
                
                if (ListOptions.SortColumn != null)
                {
                    //await DtGrid!.SetSortAsync(ListOptions.SortColumn, ListOptions.SortDirection.ToSortDirection());
                }

                /*
                if (DtGrid != null)
                {
                    DtGrid.RowsPerPage = ListOptions.PageSize;
                    DtGrid.CurrentPage = ListOptions.Page;
                }
                */

                //await DtGrid.PageChanged.InvokeAsync(new DataGridPageChangedEventArgs(
                //    ListOptions.PageIndex,ListOptions.PageSize));
            }

            if (DetailsTemplate is null)
            {
                //HeaderColumn1 = ColumnSize.Is11;
            }
            //GridPagerOptions.TotalItemsPosition = PagerElementPosition.End;
            //GridPagerOptions.PaginationPosition = PagerElementPosition.Start;
        }

        await base.OnAfterRenderAsync(firstRender);
    }

    /*

    private void OnSortData(DataGridSortChangedEventArgs obj)
    {
        ListOptions.SortColumn = obj.FieldName;
        ListOptions.SortDirection = obj.SortDirection.ToSortDirect();
        SelectedRow = default;
        if (DtGrid != null)
        {
            DtGrid.SelectedRow = default(TItem)!;
        }
    }

    #region Row methods

    private void SelectedRowOnChange(TItem obj)
    {
        SelectedRow = obj;
        SelectedRowChanged.InvokeAsync(obj);
    }

    private async Task RowDoubleClicked(DataGridRowMouseEventArgs<TItem> obj)
    {
        if (SelectedRow != null)
        {
            await EditRowClicked();
        }
    }

    private void RowStyling(TItem arg1, DataGridRowStyling arg2)
    {
        OnRowStyling?.Invoke(arg1, arg2);
    }

    private void SelectedRowStyling(TItem arg1, DataGridRowStyling arg2)
    {
        OnRowStyling?.Invoke(arg1, arg2);
    }

    private RenderFragment? DetailRowTemplate(TItem? value)
    {
        return value != null ? DetailsTemplate?.Invoke(value) : null;
    }

    #endregion Row methods

    private async Task PageSizeChanged(int obj)
    {
        ListOptions.PageSize = obj;
        await SavePagerOptions();
    }

    private async Task PageChanged(DataGridPageChangedEventArgs obj)
    {
        ListOptions.PageIndex = obj.Page;
        ListOptions.PageSize = obj.PageSize;
        await SavePagerOptions();
    }

    public async Task SavePagerOptions()
    {
        await LocalStorage.SetAsync(PagerKey, ListOptions);
    }

    private bool DetailRowTrigger(DetailRowTriggerEventArgs<TItem?> item)
    {
        item.Single = ListOptions.ShowDetails;
        return ListOptions.ShowDetails;
    }*/


    private async Task AddRowClicked()
    {
        if (ShowButtons)
        {
            await AddRow.InvokeAsync();
        }
    }

    private async Task EditRowClicked()
    {
        if (ShowButtons)
        {
            if (SelectedRow is not null)
            {
                await EditRow.InvokeAsync();
            }
        }
    }

    private async Task DeleteRowClicked()
    {
        if (ShowButtons)
        {
            await DeleteRow.InvokeAsync();
        }
    }

    /// <summary>
    /// Обновляет данные списка и количество записай для пейджера
    /// </summary>
    /// <returns></returns>
    /*public async Task Refresh()
    {
        //ListOptions.PageSize = DtGrid!.RowsPerPage;
        //ListOptions.PageIndex = DtGrid!.CurrentPage;

        //TotalItems = await CalcItemsCount?.Invoke(ListOptions)!;
        Items = await ServerData?.Invoke(ListOptions)!;

        StateHasChanged();
    }*/

    private void CurrentPageChanged(int arg)
    {
        ListOptions.Pager.Page = arg;
    }

    string RowClassFunc2(TItem arg1, int arg2)
    {
        if (arg1 == SelectedRow)
        {
            return "data-grid-selected";
        }

        return "";
    }

    /*
    private string RowStyleFunc(TItem arg1, int arg2)
    {
        if (arg1 == SelectedRow)
        {
            return "background-color: rgba(165, 198, 58, 0.3);";
        }

        return "";
    }*/
}
