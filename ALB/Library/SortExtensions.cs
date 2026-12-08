using ALB.CommonLibrary;

namespace ALB.Library
{
    public static class SortdirectionExtensions
    {
        public static SortDirect ToSortDirect(this SortDirection sortDirection)
        {
            SortDirect sortDirect = sortDirection switch
            {
                SortDirection.None => SortDirect.Default,
                SortDirection.Ascending => SortDirect.Ascending,
                SortDirection.Descending => SortDirect.Descending,
                _ => throw new ArgumentOutOfRangeException(nameof(sortDirection), sortDirection, null)
            };
            return sortDirect;
        }

        public static SortDirection ToSortDirection(this SortDirect sortDirect)
        {
            SortDirection sortDirection = sortDirect switch
            {
                SortDirect.Default => SortDirection.None,
                SortDirect.Ascending => SortDirection.Ascending,
                SortDirect.Descending => SortDirection.Descending,
                _ => throw new ArgumentOutOfRangeException(nameof(sortDirect), sortDirect, null)
            };
            return sortDirection;
        }

    }
}
