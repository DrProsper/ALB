using ALB.CommonLibrary;

namespace ALB.Library;

public static class GridStateExtensions
{
    /// <summary>
    /// Заполняет <see cref="ListOptions.Pager"/>,
    /// <see cref="ListOptions.SortColumn"/> и
    /// <see cref="ListOptions.SortDirection"/>.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="state"></param>
    /// <param name="listOptions"></param>
    /// <returns><see cref="ListOptions"/></returns>
    public static ListOptions ToListOptions<T>(this GridStateVirtualize<T> state, ListOptions listOptions)
    {
        listOptions.Pager.StartIndex = state.StartIndex;
        listOptions.Pager.RowsCount = state.Count;
        listOptions = state.SortDefinitions.SetSortoptions(listOptions);
        return listOptions;
    }

    /// <summary>
    /// Заполняет <see cref="ListOptions.Pager"/>,
    /// <see cref="ListOptions.SortColumn"/> и
    /// <see cref="ListOptions.SortDirection"/>.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="state"></param>
    /// <param name="listOptions"></param>
    /// <returns><see cref="ListOptions"/></returns>
    public static ListOptions ToListOptions<T>(this GridState<T> state, ListOptions listOptions)
    {
        listOptions.Pager.Page = state.Page;
        listOptions.Pager.PageSize = state.PageSize;
        listOptions = state.SortDefinitions.SetSortoptions(listOptions);
        return listOptions;
    }
    /// <summary>
    /// Заполняет <see cref="ListOptions.Pager"/>,
    /// <see cref="ListOptions.SortColumn"/> и
    /// <see cref="ListOptions.SortDirection"/>.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="state"></param>
    /// <param name="listOptions"></param>
    /// <returns><see cref="ListOptions"/></returns>
    public static ListOptions ToListOptions(this TableState state, ListOptions listOptions)
    {
        listOptions.Pager.Page = state.Page;
        listOptions.Pager.PageSize = state.PageSize;

        if (state.SortLabel != null)
            listOptions.SetSort(state.SortLabel, state.SortDirection.ToSortDirect());
        
        return listOptions;
    }
    

    public static ListOptions SetSortoptions<T>(this IEnumerable<SortDefinition<T>> sortDefinitions,
        ListOptions listOptions)
    {
        var sortDefinition = sortDefinitions.FirstOrDefault();
        if (sortDefinition != null)
        {
            listOptions.SetSort(sortDefinition.SortBy, 
                sortDefinition.Descending ? SortDirect.Descending : SortDirect.Ascending);
        }
        return listOptions;
    }
}