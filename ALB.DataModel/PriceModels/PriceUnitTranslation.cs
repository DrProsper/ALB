namespace ALB.DataModel.PriceModels;

public sealed class PriceUnitTranslation
{
    public int UnitId { get; set; }
    public LanguageId LanguageId { get; set; }
    [MaxLength(PriceFieldLengths.UnitName)]
    public string? Name { get; set; }
}
