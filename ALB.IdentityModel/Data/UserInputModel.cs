using ALB.CommonLibrary.Attributes;
using ALB.Resources;
using System.ComponentModel.DataAnnotations;

namespace ALB.IdentityModel.Data
{
    public sealed class UserInputModel
    {
        [Required]
        public string? Id { get; set; } = string.Empty;

        [Required]
        [Display(Name = "UserName", ResourceType = typeof(MainResources))]
        [MaxStringLengh(100)]
        public string? UserName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email", ResourceType = typeof(MainResources))]
        public string? Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // Additional optional fields for future use
        [Phone]
        public string? PhoneNumber { get; set; }

        // Selected roles for the user editor
        public List<string> Roles { get; set; } = new();
    }
}
