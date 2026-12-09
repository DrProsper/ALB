namespace ALB.DataModel.ProjectModels;

public sealed class Project : BaseDbObject
{
    // У черновика нет исходного ключа ALBASE. GUID остаётся ключом всех связей ALB.
    public int? LegacyId { get; set; }
    public Guid? ClientId { get; set; }
    public Guid? ContactId { get; set; }
    public Guid? ParentId { get; set; }

    public string? Title { get; set; }
    public string? Notes { get; set; }
    public string? Prefix { get; set; }
    public int? ProjectNumber { get; set; }
    public DateOnly? ProjectDate { get; set; }
    public DateOnly? ProbableDate { get; set; }
    public DateOnly? LegacyModifyDate { get; set; }
    public ProjectStatus? Status { get; set; }
    public string? Instruments { get; set; }
    public List<ProjectEquipmentConfiguration> EquipmentConfigurations { get; set; } = [];

    // Сохраняем исходные ключи, в том числе ссылки на отсутствующие строки справочников.
    public int? LegacyClientId { get; set; }
    public int? LegacyContactId { get; set; }
    public long? LegacyAuthorId { get; set; }
    public long? LegacyOwnerId { get; set; }
    public long? LegacyParentId { get; set; }
    public int? LegacyParentProjectId { get; set; }
    public int? LegacyCurrencyId { get; set; }
    public int? LegacyFactId { get; set; }

    public double? TotalDdp { get; set; }
    public double? TotalCip { get; set; }
    public double? TotalNet { get; set; }
    public double? ContractSum { get; set; }
    public float? Rate { get; set; }
    public string? Unite { get; set; }
    public bool? DdpCip { get; set; }
    public bool? Tender { get; set; }
    public short? Probability { get; set; }
    public string? AtGroup { get; set; }
    public short? MoneySource { get; set; }
    public string? Segment { get; set; }
    public string? ContactStatus { get; set; }
    public bool? ExportedShark { get; set; }
    public string? Notes1 { get; set; }
    public string? Notes2 { get; set; }
    public string? SolutionLevel { get; set; }
    public bool? Budget { get; set; }
    public string? MarketCode { get; set; }
    public string? CustomerType { get; set; }
    public bool? InShark { get; set; }
    public string? SharkId { get; set; }
    public string? ProjectInitiator { get; set; }
    public string? ProjectSource { get; set; }
    public string? AppCode { get; set; }
}
