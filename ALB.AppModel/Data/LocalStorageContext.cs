using ALB.DataModel.Data;
using ALB.DataModel.Users;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Data;

public class LocalStorageContext : DbContext
{
    public LocalStorageContext() { }

    public LocalStorageContext(DbContextOptions<LocalStorageContext> options)
        : base(options) { }

    public virtual DbSet<UserStorage> UserStorages { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.SetDefaultValuesTableName();

        //OnModelCreatingPartial(modelBuilder);
    }

    //partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
