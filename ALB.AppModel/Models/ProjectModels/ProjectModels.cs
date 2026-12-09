using ALB.DataModel.Enums;

namespace ALB.AppModel.Models.ProjectModels;

public sealed record ProjectPermissions(bool CanView, bool CanCreate, bool CanViewOthers = false);

public sealed record ProjectListRow(Guid? DraftId, int? LegacyId, string? Number, string? Description,
    string? Organization, DateOnly? Date)
{
    public string? Nickname { get; init; }
    public string? Owner { get; init; }
    public ProjectStatus? Status { get; init; }
}

public sealed record ProjectHistoryRow(Guid Id, int? LegacyId, string Label, string? Description,
    DateOnly? Date, DateTime? DraftCreatedAt);

public sealed record ProjectParticipants(string? Organization, string? Contact);

public sealed record ProjectDraftCard(Guid Id, string Title, string? Notes, ProjectParticipants Participants,
    string Owner, DateTime CreatedAt, uint Version, bool CanEdit);

public sealed record LegacyProjectCard(string Number, string? Description, ProjectParticipants Participants,
    string? Owner, DateOnly? Date);
