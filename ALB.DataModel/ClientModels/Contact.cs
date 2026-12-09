namespace ALB.DataModel.ClientModels;

public class Contact : BaseDbObject
{
    public int? ContactIdOld { get; set; }
    public DateTime? LegacyAddedAt { get; set; }

    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public LanguageId PreferredLanguageId { get; set; } = AppOptions.DefaultLanguage;
    // В ALBASE язык печати контакта может отличаться от языка его карточки.
    public LanguageId? PrintLanguageId { get; set; }

    [MaxLength(100)]
    public string? Department { get; set; }
    [MaxLength(255)]
    public string? Email { get; set; }
    [MaxLength(30)]
    public string? Phone { get; set; }
    [MaxLength(30)]
    public string? AlternatePhone { get; set; }
    [MaxLength(30)]
    public string? MobilePhone { get; set; }
    [MaxLength(30)]
    public string? AlternateMobilePhone { get; set; }
    [MaxLength(30)]
    public string? HomePhone { get; set; }
    [MaxLength(30)]
    public string? Fax { get; set; }
    [MaxLength(30)]
    public string? AlternateFax { get; set; }
    public DateOnly? BirthDate { get; set; }
    public string? Notes { get; set; }
    public bool IsBlacklisted { get; set; }
    public bool IsExported { get; set; }
    public bool HasInstalledEquipment { get; set; }
    public string? Skype { get; set; }
    public string? Icq { get; set; }

    public ICollection<ContactTranslation> Translations { get; set; } = new List<ContactTranslation>();
    public ICollection<ContactEquipment> Equipment { get; set; } = new List<ContactEquipment>();
    public ICollection<ContactEvent> Events { get; set; } = new List<ContactEvent>();
}
