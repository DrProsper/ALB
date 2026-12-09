namespace ALB.DataModel.ClientModels;

public class Client : BaseDbObject
{
    public int? ClientIdOld { get; set; }

    public Guid? ParentId { get; set; }
    public Client? Parent { get; set; }

    public Guid? ProfileId { get; set; }
    public DirectoryLookup? Profile { get; set; }
    public Guid? MinistryId { get; set; }
    public DirectoryLookup? Ministry { get; set; }
    public Guid? ApplicationGroupId { get; set; }
    public DirectoryLookup? ApplicationGroup { get; set; }
    // Маркеры старого дерева групп («.», «..») могут соответствовать нескольким узлам.
    public string? LegacyApplicationGroupCode { get; set; }

    public Guid? AddressId { get; set; }
    public Address? Address { get; set; }
    // При совпадении для юридических реквизитов используется текущий фактический адрес.
    public bool UsePrimaryAddressAsLegal { get; set; } = true;
    public LanguageId PreferredLanguageId { get; set; } = AppOptions.DefaultLanguage;

    [MaxLength(4)]
    public string? Code { get; set; }
    [MaxLength(10)]
    public string? RegistrationNumber { get; set; }
    [MaxLength(12)]
    public string? VatNumber { get; set; }
    [MaxLength(10)]
    public string? TaxNumber { get; set; }
    [MaxLength(4)]
    public string? CountryPhoneCode { get; set; }
    [MaxLength(6)]
    public string? AreaPhoneCode { get; set; }
    [MaxLength(30)]
    public string? Phone { get; set; }
    [MaxLength(30)]
    public string? AlternatePhone { get; set; }
    [MaxLength(30)]
    public string? Fax { get; set; }
    [MaxLength(30)]
    public string? AlternateFax { get; set; }
    [MaxLength(255)]
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? Notes { get; set; }

    public bool IsVip { get; set; }
    public bool IsBlacklisted { get; set; }
    public bool IsSupplier { get; set; }
    public bool IsDealer { get; set; }
    public bool IsCompetitor { get; set; }
    // В ALBASE flag_compet отмечает наличие конкурирующего оборудования, is_competitor обозначает саму организацию.
    public bool HasCompetitorEquipment { get; set; }
    public bool IsBlocked { get; set; }
    public bool IsIso17025 { get; set; }
    public bool IsSanctionsChecked { get; set; }

    public ICollection<ClientTranslation> Translations { get; set; } = new List<ClientTranslation>();
    public ICollection<Contact> Contacts { get; set; } = new List<Contact>();
}
