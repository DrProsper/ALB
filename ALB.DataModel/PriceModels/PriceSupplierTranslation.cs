namespace ALB.DataModel.PriceModels;

public sealed class PriceSupplierTranslation
{
    public int SupplierId { get; set; }
    public LanguageId LanguageId { get; set; }
    [MaxLength(PriceFieldLengths.SupplierText)]
    public string? Name { get; set; }
    [MaxLength(PriceFieldLengths.SupplierText)]
    public string? Address { get; set; }
}
