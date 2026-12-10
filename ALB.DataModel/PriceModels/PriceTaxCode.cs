namespace ALB.DataModel.PriceModels;

public sealed class PriceTaxCode
{
    public int Id { get; set; }
    [MaxLength(PriceFieldLengths.TaxText)]
    public string? Description { get; set; }
    [MaxLength(PriceFieldLengths.TaxCode)]
    public string? Code { get; set; }
    public float? DutyPercent { get; set; }
    [MaxLength(PriceFieldLengths.TaxText)]
    public string? AdditionalActions { get; set; }
    public bool IsCritical { get; set; }
}
