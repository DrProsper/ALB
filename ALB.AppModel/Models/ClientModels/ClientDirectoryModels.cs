using ALB.DataModel.ClientModels;
using ALB.DataModel.Localization;

namespace ALB.AppModel.Models.ClientModels;

public sealed record ClientFilter
{
    public LanguageId Language { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? Postcode { get; set; }
    public string? Phone { get; set; }
    public string? Fax { get; set; }
    public string? Vat { get; set; }
    public string? Tax { get; set; }
    public Guid? ProfileId { get; set; }
    public Guid? MinistryId { get; set; }
    public string? EquipmentCategory { get; set; }
    public string? EquipmentSubcategory { get; set; }
    public Guid? EquipmentId { get; set; }
    public string? ResultFilter { get; set; }
    public bool ShowDeleted { get; set; }
}

public sealed record ContactFilter
{
    public Guid? ClientId { get; set; }
    public LanguageId Language { get; set; }
    public string? Name { get; set; }
    public string? JobTitle { get; set; }
    public string? Phone { get; set; }
    public string? Department { get; set; }
    public bool OnlyWithEmail { get; set; }
    public bool ExcludeRu { get; set; }
    public Guid? ProfileId { get; set; }
    public DateOnly? CreatedAfter { get; set; }
    public bool ShowDeleted { get; set; }
}

public sealed class ClientRow
{
    public Guid Id { get; init; }
    public Guid? ParentId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string? Fax { get; init; }
    public string? Code { get; init; }
    public bool IsDeleted { get; init; }
    public bool IsBlacklisted { get; init; }
    public bool IsSanctionsChecked { get; init; }
}

public sealed class ContactRow
{
    public Guid Id { get; init; }
    public Guid ClientId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string ClientName { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string? Salutation { get; init; }
    public string? LastName { get; init; }
    public string? FirstName { get; init; }
    public string? MiddleName { get; init; }
    public string? JobTitle { get; init; }
    public string? Department { get; init; }
    public string? Phone { get; init; }
    public string? AlternatePhone { get; init; }
    public string? MobilePhone { get; init; }
    public string? Email { get; init; }
    public string? Fax { get; init; }
    public string? ClientFax { get; init; }
    public bool IsBlacklisted { get; init; }
    public bool IsExported { get; init; }
    public bool HasEquipment { get; init; }
    public bool HasEvents { get; init; }
    public bool IsDeleted { get; init; }
}

public sealed record ClientContactSelection(Guid ClientId, Guid? ContactId);
public sealed record LookupOption(Guid Id, string Name, string? Category = null, string? Subcategory = null);
public sealed record TextField(string Label, Func<string?> Get, Action<string?> Set, int? MaxLength = null, bool ReadOnly = false);
public sealed record DocumentStatus(int Count, bool Undated, bool Outdated);
public sealed record ClientEditorData(Client Client, string? ParentName, DocumentStatus Documents, string? ServiceWarning);
public sealed record MatrixValue(short Tab, short Row, short Column, int? Quantity, string? Text)
{
    public static MatrixValue From(ClientCompetitorCell c) => new(c.Tab,c.Row,c.Column,c.Quantity,c.Text);
}
public sealed record ContactEditorData(Contact Contact, string? ClientName);
public sealed record ClientDocumentRow(Guid Id, DateOnly? Date, string FileName, string? Notes, bool HasContent);
public sealed record DirectoryFile(string Name, string? ContentType, byte[] Content);
public sealed record DirectoryEventRow(Guid Id, string Name, string Group, Guid? ResponsibleId, bool IsComplete,
    DateOnly? CompletedOn, int Participants = 0);
public sealed record ContactEventRow(Guid EventId, string Name, bool Complete, bool Printed);
public sealed record ParticipantRow(Guid ContactId, Guid ClientId, string ClientName, string Name, string? Salutation,
    string? FirstName, string? MiddleName, string? LastName, string? JobTitle, string? Email, string? Phone, string? Fax, string? Address,
    LanguageId Language, bool Complete, bool Printed, bool Exported);
public sealed record EquipmentRow(Guid Id, Guid EquipmentId, string Name, int? Quantity, bool Competitor);
public sealed class ContactLinksDraft
{
    public required IReadOnlyList<ContactEventRow> OriginalEvents { get; init; }
    public required IReadOnlyList<EquipmentRow> OriginalEquipment { get; init; }
    public List<ContactEventRow> Events { get; } = [];
    public List<EquipmentRow> Equipment { get; } = [];
    public bool Changed => !Events.SequenceEqual(OriginalEvents) || !Equipment.SequenceEqual(OriginalEquipment);
}
public sealed record SubscriptionRow(Guid Id, Guid RecipientId, string Recipient, DirectorySubscriptionKind Kind);
public sealed record ClientReviewRow(Guid Id, Guid ClientId, string ClientName, DateTime RequestedAt, int Recipients);
public sealed record DirectoryNotificationRow(Guid Id, Guid ClientId, string ClientName, DirectorySubscriptionKind? Kind, DateTime RaisedAt, Guid? SubjectId);
