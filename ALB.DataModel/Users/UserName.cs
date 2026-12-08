using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.Users;

[AddINotifyPropertyChangedInterface]
[Table("UserNames")]
public class UserName : HumanName
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid UserNameId { get; set; }

    [NotEmpty]
    public Guid UserId { get; set; } = Guid.Empty;

    [Display(Name = "Language", ResourceType = typeof(MainResources))]
    [NotEmpty, JsonIgnore, DeleteBehavior(DeleteBehavior.Restrict)]
    public Language Language { get; set; } = Languages.Default;
    public LanguageId LanguageId { get; set; } = LanguageId.English;

}
