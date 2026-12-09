using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ALB.DataModel.Data;

internal static class ClientModelConfiguration
{
    private const string ParentIsDifferentConstraint = "CK_Clients_ParentIsDifferent";
    private const string ParentIsDifferentSql = "\"ParentId\" <> \"Id\"";

    internal static void ConfigureClientModel(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable(DatabaseTables.Clients, table => table.HasCheckConstraint(
                ParentIsDifferentConstraint, ParentIsDifferentSql));
            ConfigureAuditDefaults(entity);
            entity.HasIndex(x => x.ClientIdOld).IsUnique();
            entity.HasOne(x => x.Parent).WithMany().HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
            // Собственный фактический адрес позволяет независимо редактировать карточку организации.
            entity.HasOne(x => x.Address).WithOne().HasForeignKey<Client>(x => x.AddressId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Language>().WithMany().HasForeignKey(x => x.PreferredLanguageId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ClientTranslation>(entity =>
        {
            entity.ToTable(DatabaseTables.ClientTranslations);
            entity.HasKey(x => new { x.ClientId, x.LanguageId });
            entity.HasOne(x => x.Client).WithMany(x => x.Translations).HasForeignKey(x => x.ClientId);
            entity.HasOne<Language>().WithMany().HasForeignKey(x => x.LanguageId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Contact>(entity =>
        {
            entity.ToTable(DatabaseTables.Contacts);
            ConfigureAuditDefaults(entity);
            entity.HasIndex(x => x.ContactIdOld).IsUnique();
            entity.HasOne(x => x.Client).WithMany(x => x.Contacts).HasForeignKey(x => x.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Language>().WithMany().HasForeignKey(x => x.PreferredLanguageId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Language>().WithMany().HasForeignKey(x => x.PrintLanguageId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ContactTranslation>(entity =>
        {
            entity.ToTable(DatabaseTables.ContactTranslations);
            entity.HasKey(x => new { x.ContactId, x.LanguageId });
            entity.HasOne(x => x.Contact).WithMany(x => x.Translations).HasForeignKey(x => x.ContactId);
            entity.HasOne<Language>().WithMany().HasForeignKey(x => x.LanguageId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    // Значения аудита и ключ по умолчанию нужны также при импорте средствами PostgreSQL.
    private static void ConfigureAuditDefaults<TEntity>(EntityTypeBuilder<TEntity> entity)
        where TEntity : BaseDbObject
    {
        entity.Property(x => x.Id).HasDefaultValueSql(PostgreSqlDefaults.NewUuid);
        entity.Property(x => x.CreateTime).HasDefaultValueSql(PostgreSqlDefaults.Now);
        entity.Property(x => x.ModifyTime).HasDefaultValueSql(PostgreSqlDefaults.Now);
    }
}
