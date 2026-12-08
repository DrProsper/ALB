using System.ComponentModel.DataAnnotations;
using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel;

public class AppSetting
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; } = Guid.NewGuid();

    public AppSettingType SettingType { get; set; } = AppSettingType.Main;

    [NotEmpty]
    [MaxStringLengh(50)]
    public string Name { get; set; } = string.Empty;

    [NotEmpty]
    [MaxStringLengh(100)]
    public string FullName { get; set; } = string.Empty;

    [MaxStringLengh(255)]
    public string Value { get; set; } = string.Empty;

    [MaxStringLengh(255)]
    public string DefaultValue { get; set; } = string.Empty;

}

public enum AppSettingType
{
    Main,
    Address,
    Project
}
