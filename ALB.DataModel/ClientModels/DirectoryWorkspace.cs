namespace ALB.DataModel.ClientModels;

public enum DirectoryLookupKind
{
    Profile = 1,
    Ministry,
    ApplicationGroup,
    Equipment,
    SubscriptionType
}

public enum DirectorySubscriptionKind
{
    NewProject = 1,
    OfferFixed,
    RequestConfirmed,
    ServiceAdded,
    ServiceChanged,
    CompetitorEquipmentChanged,
    ClientRenamed,
    ContactChanged
}

public enum DirectoryAuditAction
{
    Add = 1,
    Edit,
    Delete,
    Restore,
    Export,
    Print
}

public sealed class DirectoryLookup
{
    public Guid Id { get; set; }
    public DirectoryLookupKind Kind { get; set; }
    public int? LegacyId { get; set; }
    public string? Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? NameEnglish { get; set; }
    public string? NameUkrainian { get; set; }
    public string? Category { get; set; }
    public string? Subcategory { get; set; }
    public bool IsRetired { get; set; }
}

public sealed class ClientDocument : BaseDbObject
{
    public int? LegacyId { get; set; }
    public Guid ClientId { get; set; }
    public DateOnly? DocumentDate { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? ContentType { get; set; }
    public byte[]? Content { get; set; }
    public string? Notes { get; set; }
}

public sealed class DirectoryEvent : BaseDbObject
{
    public int? LegacyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public Guid? ResponsibleId { get; set; }
    public bool IsComplete { get; set; }
    public DateOnly? CompletedOn { get; set; }
}

public sealed class ContactEvent
{
    public Guid EventId { get; set; }
    public DirectoryEvent Event { get; set; } = null!;
    public Guid ContactId { get; set; }
    public Contact Contact { get; set; } = null!;
    public bool IsComplete { get; set; }
    public bool IsPrinted { get; set; }
}

public sealed class ContactEquipment
{
    public Guid Id { get; set; }
    public int? LegacyId { get; set; }
    public Guid ContactId { get; set; }
    public Guid EquipmentId { get; set; }
    public DirectoryLookup Equipment { get; set; } = null!;
    public int? Quantity { get; set; }
    public bool IsCompetitor { get; set; }
}

public sealed class ClientCompetitorCell
{
    public Guid Id { get; set; }
    public int? LegacyId { get; set; }
    public Guid ClientId { get; set; }
    public short Tab { get; set; }
    public short Row { get; set; }
    public short Column { get; set; }
    public int? Quantity { get; set; }
    public string? Text { get; set; }
}

public sealed class ClientSubscription
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid RecipientId { get; set; }
    public DirectorySubscriptionKind Kind { get; set; }
}

public sealed class DirectoryNotification
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    // У одной организации бывает несколько одновременно изменённых контактов или проектов.
    public Guid SubjectId { get; set; }
    public Guid RecipientId { get; set; }
    public DirectorySubscriptionKind Kind { get; set; }
    public DateTime RaisedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
}

public sealed class ClientReview
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid RequestedById { get; set; }
    public DateTime RequestedAt { get; set; }
    public Guid? CompletedById { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? Result { get; set; }
}

public sealed class ClientReviewAssignment
{
    public Guid Id { get; set; }
    public Guid ReviewId { get; set; }
    public Guid RecipientId { get; set; }
    public DateTime AssignedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
}

public sealed class DirectoryAuditEntry
{
    public Guid Id { get; set; }
    public Guid ActorId { get; set; }
    public Guid EntityId { get; set; }
    public TableId Table { get; set; }
    public DirectoryAuditAction Action { get; set; }
    public DateTime At { get; set; }
    public string? Details { get; set; }
}

public enum DirectoryReferenceKind { Project = 1, Contract, Installation, ServiceCall, HistoricalInstallation, LastDdpOffer }

// Справочник открывает связанные записи до перевода их собственных модулей на ALB.
public sealed class DirectoryBusinessReference
{
    public DirectoryReferenceKind Kind { get; set; }
    public int LegacyId { get; set; }
    public Guid? ClientId { get; set; }
    public Guid? ContactId { get; set; }
    public Guid? OwnerId { get; set; }
    public DateOnly? Date { get; set; }
    public string Number { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsWarning { get; set; }
}

public sealed class ProjectDraft : BaseDbObject
{
    public Guid ClientId { get; set; }
    public Guid? ContactId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public sealed class CompetitorMatrixCaption
{
    public int Axis { get; set; }
    public int Position { get; set; }
    public string Caption { get; set; } = string.Empty;
}
