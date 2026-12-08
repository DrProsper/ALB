using Microsoft.AspNetCore.Identity;

namespace ALB.IdentityModel.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public bool IsDeleted {get; set;}
    public ICollection<IdentityUserRole<string>> Roles { get; set; } = new HashSet<IdentityUserRole<string>>();
}
