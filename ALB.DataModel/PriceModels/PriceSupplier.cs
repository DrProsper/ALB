namespace ALB.DataModel.PriceModels;

public sealed class PriceSupplier : IHasConcurrencyToken
{
    public uint Xmin { get; set; }
    public int Id { get; set; }
    [MaxLength(PriceFieldLengths.SupplierCode)]
    public string? Code { get; set; }
    [MaxLength(PriceFieldLengths.SupplierText)]
    public string? Name { get; set; }
    [MaxLength(PriceFieldLengths.SupplierText)]
    public string? Address { get; set; }
    [MaxLength(PriceFieldLengths.ContactDetails)]
    public string? Phones { get; set; }
    [MaxLength(PriceFieldLengths.ContactDetails)]
    public string? Faxes { get; set; }
    [MaxLength(PriceFieldLengths.ContactDetails)]
    public string? Email { get; set; }
    [MaxLength(PriceFieldLengths.ContactDetails)]
    public string? Contact { get; set; }
    [MaxLength(PriceFieldLengths.ContactEmail)]
    public string? ContactEmail { get; set; }
    public float? MaximumDiscount { get; set; }
    [MaxLength(PriceFieldLengths.SupplierText)]
    public string? SupplyTerms { get; set; }
    [MaxLength(PriceFieldLengths.SupplyDays)]
    public string? SupplyDays { get; set; }
    [MaxLength(PriceFieldLengths.SupplierText)]
    public string? PaymentTerms { get; set; }
    public float? Taxes { get; set; }
    public float PriceCoefficient { get; set; }
    public DateOnly? PriceDate { get; set; }
    public bool? IsManufacturer { get; set; }
    public int? LegacyCurrencyId { get; set; }
    public int? CurrencyId { get; set; }
    [MaxLength(PriceFieldLengths.Website)]
    public string? Website { get; set; }
    public string? Notes { get; set; }
}
