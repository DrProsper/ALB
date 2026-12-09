using ALB.AppModel.Models.ClientModels;
using ALB.DataModel.Enums;

namespace ALB.AppModel.Models.ProjectModels;

public enum ProjectSearchMode
{
    Text,
    Nickname,
    Number,
    Configuration,
    OrganizationCity,
    MixNumber,
    SharkId
}

public sealed record ProjectSearchCriteria
{
    public ProjectSearchMode Mode { get; init; }
    public string? Text { get; init; }
    public string? Organization { get; init; }
    public string? City { get; init; }
    public Guid? OwnerId { get; init; }
    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }
    public ProjectStatus? Status { get; init; }
    public bool IncludeStandardStatuses { get; init; }
    public ProjectEquipmentLevels Equipment { get; init; }

    public bool UsesListFilters => Mode is ProjectSearchMode.Text or ProjectSearchMode.Nickname;
    public bool UsesOwnerFilter => UsesListFilters || Mode == ProjectSearchMode.OrganizationCity;
}

public readonly record struct ProjectEquipmentLevels(int? Level1, int? Level2, int? Level3, int? Level4)
{
    public bool IsEmpty => Level1 is null && Level2 is null && Level3 is null && Level4 is null;
}

public sealed record ProjectEquipmentPath(int? Level1Id, string? Level1Name, int? Level2Id, string? Level2Name,
    int? Level3Id, string? Level3Name, int? Level4Id, string? Level4Name);

public sealed record ProjectSearchOptions(IReadOnlyList<LookupOption> Owners,
    IReadOnlyList<ProjectEquipmentPath> Equipment);
