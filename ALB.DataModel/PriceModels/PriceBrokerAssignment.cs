namespace ALB.DataModel.PriceModels;

public sealed class PriceBrokerAssignment
{
    public int Id { get; set; }
    // NULL соответствует общему брокеру ALBASE (supplierid=0).
    public int? SupplierId { get; set; }
    public int LegacyUserId { get; set; }
    public Guid? UserId { get; set; }
}
