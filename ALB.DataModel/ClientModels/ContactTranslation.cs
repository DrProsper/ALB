namespace ALB.DataModel.ClientModels;

public class ContactTranslation
{
    public Guid ContactId { get; set; }
    public Contact Contact { get; set; } = null!;
    public LanguageId LanguageId { get; set; }

    // У исторической записи может быть заполнена только часть имени или только должность.
    [MaxLength(30)]
    public string? Salutation { get; set; }
    [MaxLength(100)]
    public string? FirstName { get; set; }
    [MaxLength(100)]
    public string? MiddleName { get; set; }
    [MaxLength(100)]
    public string? LastName { get; set; }
    public string? JobTitle { get; set; }
}
