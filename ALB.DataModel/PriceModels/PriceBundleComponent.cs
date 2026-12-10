namespace ALB.DataModel.PriceModels;

public sealed class PriceBundleComponent
{
    public int Id { get; set; }
    public int BundleProductId { get; set; }
    public int? ChildProductId { get; set; }
    [MaxLength(PriceFieldLengths.ProductCode)]
    public required string LegacyChildCode { get; set; }
}
