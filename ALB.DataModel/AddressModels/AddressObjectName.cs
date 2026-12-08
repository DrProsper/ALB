using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.AddressModels;

/// <summary>
/// Класс для локализации различны наименований стран, городов и т.д.
/// </summary>
[Table("AddressObjectNames")]
[AddINotifyPropertyChangedInterface]
public partial class AddressObjectName
{
    public Guid Id { get; set; }

    [NotEmpty, JsonIgnore]
    public AddressObject AddressObject { get; set; } = null!;
    public Guid AddressObjectId { get; set; }

    [Display(Name = "Language", ResourceType = typeof(MainResources))]
    [NotEmpty, JsonIgnore, DeleteBehavior(DeleteBehavior.Restrict)]
    [NotMapped]
    public Language Language { get; set; } = Languages.Default;

    public LanguageId LanguageId { get; set; } = Languages.Default.LanguageId;

    [NotEmpty, MaxStringLengh(150)]
    public string Name { get; set; } = string.Empty;
}
