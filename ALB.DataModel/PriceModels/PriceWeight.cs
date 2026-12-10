namespace ALB.DataModel.PriceModels;

public sealed class PriceWeight
{
    public int Id { get; set; }
    public int? ProductId { get; set; }
    [MaxLength(PriceFieldLengths.ProductCode)]
    public required string LegacyProductCode { get; set; }
    /// <summary>Вес товара в граммах.</summary>
    public int Weight { get; set; }
}
