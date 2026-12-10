namespace ALB.DataModel.PriceModels;

public sealed class PriceProduct : IHasConcurrencyToken
{
    public uint Xmin { get; set; }
    // prodid связывает карточку с журналом ALBASE, productid и articul служат ключами поиска.
    public int Id { get; set; }
    [MaxLength(PriceFieldLengths.ProductCode)]
    public required string Code { get; set; }
    [MaxLength(PriceFieldLengths.Article)]
    public required string Article { get; set; }
    [MaxLength(PriceFieldLengths.ProductCode)]
    public string? OriginalCode { get; set; }
    public int? SupplierId { get; set; }
    public int? GroupId { get; set; }
    public int? CurrencyId { get; set; }

    public double? BasePrice { get; set; }
    public double? SpecialPrice { get; set; }
    public double? CipPrice { get; set; }
    public double? NetPrice { get; set; }
    public DateOnly? PriceDate { get; set; }
    public double? PreviousBasePrice { get; set; }
    public DateOnly? PreviousPriceDate { get; set; }

    public float? Discount { get; set; }
    public float? IcbDiscount { get; set; }
    public float? ExtraCharge { get; set; }
    public float? MinimumProfit { get; set; }
    public bool? InheritDiscount { get; set; }
    public bool? InheritIcbDiscount { get; set; }
    public bool? InheritExtraCharge { get; set; }
    public bool? PriceOnCall { get; set; }
    public bool? IsClosed { get; set; }
    public bool? IsImport { get; set; }
    public bool? IsBundle { get; set; }
    public bool IsService { get; set; }

    [MaxLength(PriceFieldLengths.ProductLine)]
    public string? ProductLine { get; set; }
    [MaxLength(PriceFieldLengths.ShortDescription)]
    public string? ShortDescription { get; set; }
    public string? LongDescription { get; set; }
    [MaxLength(PriceFieldLengths.ShortDescription)]
    public string? CurrentShortDescription { get; set; }
    public string? CurrentLongDescription { get; set; }
    public bool? UseCurrentDescription { get; set; }
    public string? Details { get; set; }

    public float? DutyPercent { get; set; }
    // Часть старых кодов пошлины отсутствует в справочнике. Сохраняем исходный ID при пустом FK.
    public int? LegacyTaxCodeId { get; set; }
    public int? TaxCodeId { get; set; }
    public int? UnitId { get; set; }
    public int LegacyCountryId { get; set; }
    public Guid? CountryId { get; set; }
    public bool? NeedsCheck { get; set; }
    public bool? IsBlocked { get; set; }

    // Поля u_* хранят старые userid последних редакторов отдельных значений карточки.
    public int? BasePriceEditorId { get; set; }
    public int? SpecialPriceEditorId { get; set; }
    public int? DiscountEditorId { get; set; }
    public int? IcbDiscountEditorId { get; set; }
    public int? ExtraChargeEditorId { get; set; }
    public int? ClosedEditorId { get; set; }
    public int? CurrencyEditorId { get; set; }
    public int? DutyEditorId { get; set; }
    public int? TaxCodeEditorId { get; set; }
    public int? ShortDescriptionEditorId { get; set; }
    public int? CurrentDescriptionEditorId { get; set; }
}
