namespace ALB.AppModel.Models.ProjectModels;

public sealed record ProjectPermissions(bool CanView, bool CanCreate);

public sealed record ProjectListRow(Guid? DraftId, int? LegacyId, string? Number, string? Description,
    string? Organization, DateOnly? Date);

public sealed record ProjectParticipants(string? Organization, string? Contact);

public sealed record ProjectDraftCard(Guid Id, string Title, string? Notes, ProjectParticipants Participants,
    string Owner, DateTime CreatedAt, uint Version, bool CanEdit);

public sealed record LegacyProjectCard(string Number, string? Description, ProjectParticipants Participants,
    string? Owner, DateOnly? Date);
