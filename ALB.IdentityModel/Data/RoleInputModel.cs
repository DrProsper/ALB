using ALB.Resources;
using System.ComponentModel.DataAnnotations;

namespace ALB.IdentityModel.Data;

public class RoleInputModel
{
    public string? Id { get; set; }

    [Required(ErrorMessageResourceType = typeof(ErrorMessagesResources),
        ErrorMessageResourceName = nameof(ErrorMessagesResources.Required))]
    [StringLength(100)]
    [Display(Name = nameof(MainResources.RoleName), ResourceType = typeof(MainResources))]
    public string? RoleName { get; set; }
}
