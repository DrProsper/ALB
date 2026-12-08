using System.ComponentModel.DataAnnotations;
using ALB.CommonLibrary.Attributes;

namespace ALB.IdentityModel.Data
{
    public class RoleInputModel
    {
        [Required]
        public string? Id { get; set; }

        [NotEmpty]
        [MaxStringLengh(100)]
        public string? RoleName { get; set; } = String.Empty;
    }
}
