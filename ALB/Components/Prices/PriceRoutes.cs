namespace ALB.Components.Prices;

internal static class PriceRoutes
{
    public const string List = "/PriceList";
    public const string Suppliers = List + "/Suppliers";
    public const string TaxCodes = List + "/TaxCodes";
    public const string GroupPattern = List + "/Groups/{GroupId:int}";
    public const string ProductPattern = List + "/Products/{ProductId:int}";
    public const string EditPattern = ProductPattern + "/Edit";
    public const string CopyPattern = List + "/Copy/{CopyId:int}";
    public const string NewPattern = GroupPattern + "/New";
    public const string GroupEditPattern = GroupPattern + "/Edit";
    public const string SupplierPattern = Suppliers + "/{SupplierId:int}";
    public const string GroupNewPattern = SupplierPattern + "/NewGroup";
    public const string NewSupplier = Suppliers + "?new=true";
    public const string SupplierParameter = "supplier";
    public static string GroupsForSupplier(int? id) =>
        id.HasValue ? FormattableString.Invariant($"{List}?{SupplierParameter}={id}") : List;
    public static string Group(int id) => FormattableString.Invariant($"{List}/Groups/{id}");
    public static string Product(int id) => FormattableString.Invariant($"{List}/Products/{id}");
    public static string Copy(int id) => FormattableString.Invariant($"{List}/Copy/{id}");
    public static string Supplier(int? id) => id.HasValue ? FormattableString.Invariant($"{Suppliers}/{id}") : Suppliers;
    public static string NewGroup(int supplier) => Supplier(supplier) + "/NewGroup";
    public static string EditGroup(int group) => Group(group) + "/Edit";
}
