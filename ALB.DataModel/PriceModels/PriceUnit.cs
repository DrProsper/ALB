namespace ALB.DataModel.PriceModels;

public sealed class PriceUnit
{
    public int Id { get; set; }
    [MaxLength(PriceFieldLengths.UnitName)]
    public string? Name { get; set; }
}
