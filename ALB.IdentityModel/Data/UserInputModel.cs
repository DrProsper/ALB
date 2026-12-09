using ALB.Resources;
using System.ComponentModel.DataAnnotations;

namespace ALB.IdentityModel.Data
{
    public sealed class UserInputModel
    {
        public string? Id { get; set; }

        [Required(ErrorMessageResourceType = typeof(ErrorMessagesResources),
            ErrorMessageResourceName = nameof(ErrorMessagesResources.Required))]
        [Display(Name = nameof(MainResources.UserName), ResourceType = typeof(MainResources))]
        [StringLength(256)]
        public string? UserName { get; set; } = string.Empty;

        [Required(ErrorMessageResourceType = typeof(ErrorMessagesResources),
            ErrorMessageResourceName = nameof(ErrorMessagesResources.Required))]
        [EmailAddress(ErrorMessageResourceType = typeof(ErrorMessagesResources),
            ErrorMessageResourceName = nameof(ErrorMessagesResources.InvalidEmailAddress))]
        [Display(Name = nameof(MainResources.Email), ResourceType = typeof(MainResources))]
        [StringLength(256)]
        public string? Email { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = nameof(MainResources.Password), ResourceType = typeof(MainResources))]
        public string Password { get; set; } = string.Empty;

        // Additional optional fields for future use
        [Phone]
        public string? PhoneNumber { get; set; }

        // Selected roles for the user editor
        public List<string> Roles { get; set; } = new();
    }
}
