using ALB.DataModel.ProjectModels;

namespace ALB.DataModel.Data;

internal static class ProjectModelConfiguration
{
    private const string SingleCharacter = "character(1)";
    private const string TwoCharacters = "character(2)";
    private const string ThreeCharacters = "character(3)";
    private const string JsonColumnType = "jsonb";

    public static void ConfigureProjects(this ModelBuilder builder)
    {
        builder.Entity<Project>(entity =>
        {
            entity.ToTable(DatabaseTables.Projects, "public");
            entity.HasIndex(p => p.LegacyId).IsUnique();
            entity.Property(p => p.Prefix).HasColumnType(TwoCharacters);
            entity.Property(p => p.Unite).HasColumnType(SingleCharacter);
            entity.Property(p => p.SolutionLevel).HasColumnType(TwoCharacters);
            entity.Property(p => p.CustomerType).HasColumnType(ThreeCharacters);
            // Условия по уровням должны совпадать в одной конфигурации, как в предложении ALBASE.
            entity.ComplexCollection(p => p.EquipmentConfigurations, configurations =>
                configurations.ToJson().HasColumnType(JsonColumnType));
            entity.HasOne<Client>().WithMany().HasForeignKey(p => p.ClientId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Contact>().WithMany().HasForeignKey(p => p.ContactId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Project>().WithMany().HasForeignKey(p => p.ParentId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
