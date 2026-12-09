using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.AddressModels;

/// <summary>
/// Класс для локализации различны наименований стран, городов и т.д.
/// </summary>
[Table(DatabaseTables.AddressObjectNames)]
[AddINotifyPropertyChangedInterface]
public partial class AddressObjectName
{
    public const int NameMaxLength = 150;

    public Guid Id { get; set; }

    [NotEmpty, JsonIgnore]
    public AddressObject AddressObject { get; set; } = null!;
    public Guid AddressObjectId { get; set; }

    [Display(Name = nameof(MainResources.Language), ResourceType = typeof(MainResources))]
    [NotEmpty, JsonIgnore, DeleteBehavior(DeleteBehavior.Restrict)]
    [NotMapped]
    public Language Language { get; set; } = Languages.Default;

    public LanguageId LanguageId { get; set; } = Languages.Default.LanguageId;

    [NotEmpty, MaxStringLengh(NameMaxLength)]
    public string Name { get; set; } = string.Empty;
}
