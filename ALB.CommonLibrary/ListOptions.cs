namespace ALB.CommonLibrary;

/// <summary>
/// Опции для настройки запросов для формирования различных списков.
/// Наследует <see cref="PagerOptions"/> с настройками страниц и количества выбираемых строк.
/// </summary>
public class ListOptions
{
    public ListOptions()
    {
        Pager = new PagerOptions(false);
    }

    /// <summary>
    /// Конструктор с параметром isVirtual для <see cref="Pager"/>
    /// </summary>
    /// <param name="isVirtual">признак виртуализации списка</param>
    public ListOptions(bool isVirtual)
    {
        Pager = new PagerOptions(isVirtual);
    }

    public PagerOptions Pager { get; set; }
    public string? SortColumn { get; private set; }
    public SortDirect SortDirection { get; private set; } = SortDirect.Ascending;

    public string? SearchString { get; private set; }
    public string[]? SearchColumns { get; private set; }

    public bool HideDeleted { get; set; } = true;

    public bool ShowDetails { get; set; }

    public ListOptions SetSearch(string column, string? searchString)
    {
        SearchColumns = [column];
        SearchString = searchString;
        return this;
    }
    public ListOptions SetSearch(string[] columns, string? searchString)
    {
        SearchColumns = columns;
        SearchString = searchString;
        return this;
    }

    public ListOptions SetSort(string sortColumn, SortDirect sortDirection = SortDirect.Ascending)
    {
        SortColumn = sortColumn;
        SortDirection = sortDirection;
        return this;
    }

    public ListOptions WithDeleted(bool deletedFlag)
    {
        HideDeleted = !deletedFlag;
        return this;
    }
}
