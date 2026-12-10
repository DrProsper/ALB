namespace ALB.Components.Prices;

internal static class PriceRoutes
{
    public const string List = "/PriceList";
    public const string GroupPattern = List + "/Groups/{GroupId:int}";
    public const string ProductPattern = List + "/Products/{ProductId:int}";
    public const string EditPattern = ProductPattern + "/Edit";
    public const string CopyPattern = List + "/Copy/{CopyId:int}";
    public const string NewPattern = GroupPattern + "/New";
    public const string GroupEditPattern = GroupPattern + "/Edit";
    public const string GroupNewPattern = List + "/Suppliers/{SupplierId:int}/NewGroup";
    public static string Group(int id) => FormattableString.Invariant($"{List}/Groups/{id}");
    public static string Product(int id) => FormattableString.Invariant($"{List}/Products/{id}");
    public static string Copy(int id) => FormattableString.Invariant($"{List}/Copy/{id}");
    public static string NewGroup(int supplier) => FormattableString.Invariant($"{List}/Suppliers/{supplier}/NewGroup");
}
