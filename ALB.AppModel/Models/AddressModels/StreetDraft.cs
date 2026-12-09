using ALB.DataModel;
using ALB.DataModel.Localization;

namespace ALB.AppModel.Models.AddressModels;

public sealed class AddressNameDraft(LanguageId languageId, string name = "")
{
    public LanguageId LanguageId { get; } = languageId;
    public string Name { get; set; } = name;
}

public sealed class StreetDraft
{
    public Guid Id { get; init; }
    public Guid CityId { get; init; }
    public uint Version { get; init; }
    public string CityName { get; init; } = string.Empty;
    public LanguageId PrimaryLanguageId { get; set; } = AppOptions.DefaultLanguage;
    public Guid? StreetTypeId { get; set; }
    public bool CreateStreetType { get; set; }
    public IReadOnlyList<AddressNameDraft> Names { get; init; } = [];
    public IReadOnlyList<AddressNameDraft> NewTypeNames { get; init; } = [];
}

public sealed class StreetListRow
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Type { get; init; }
    public bool IsDeleted { get; init; }
}
