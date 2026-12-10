namespace ALB.DataModel.PriceModels;

public sealed class PriceGroup : IHasConcurrencyToken
{
    public uint Xmin { get; set; }
    public int Id { get; set; }
    public int? SupplierId { get; set; }
    [MaxLength(PriceFieldLengths.GroupName)]
    public string? Name { get; set; }
    [MaxLength(PriceFieldLengths.ProductLine)]
    public string? ProductLine { get; set; }
    public float? Discount { get; set; }
    public float? MinimumProfit { get; set; }
    public int LegacyParentId { get; set; }
    public int? ParentId { get; set; }
    public double? Vat { get; set; }
    public bool? IsConsumable { get; set; }
    public float? IcbDiscount { get; set; }
    public float? ExtraCharge { get; set; }
    public bool? IsBundleGroup { get; set; }
    public bool? SpecialRules { get; set; }
}
