namespace ALB.DataModel.PriceModels;

public sealed class PriceProductTranslation
{
    public int ProductId { get; set; }
    public LanguageId LanguageId { get; set; }
    [MaxLength(PriceFieldLengths.ShortDescription)]
    public string? ShortDescription { get; set; }
    public string? LongDescription { get; set; }
    public int? ShortDescriptionEditorId { get; set; }
}
