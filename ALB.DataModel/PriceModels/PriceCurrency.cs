namespace ALB.DataModel.PriceModels;

public sealed class PriceCurrency
{
    public int Id { get; set; }
    [MaxLength(PriceFieldLengths.CurrencyAbbreviation)]
    public required string Abbreviation { get; set; }
    [MaxLength(PriceFieldLengths.CurrencyName)]
    public required string Name { get; set; }
    [MaxLength(PriceFieldLengths.CurrencySymbol)]
    public required string Symbol { get; set; }
}
