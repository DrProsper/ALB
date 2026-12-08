using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ALB.IdentityModel.Data;

public class MyIdentityDbContext(DbContextOptions<MyIdentityDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(e =>
        {
            e.ToTable("AspNetUsers").HasKey(u => u.Id);
            e.HasMany(c => c.Roles).WithOne()
                .HasForeignKey(d => d.UserId);
        });
    }
}

