namespace ALB.DataModel.Data;

internal static class AddressModelConfiguration
{
    private const string RegionRequiresCountryConstraint = "CK_Cities_RegionRequiresCountry";
    private const string RegionRequiresCountrySql = "\"RegionId\" IS NULL OR \"CountryId\" IS NOT NULL";
    private const string StreetRequiresCityConstraint = "CK_Addresses_StreetRequiresCity";
    private const string StreetRequiresCitySql = "\"StreetId\" IS NULL OR \"CityId\" IS NOT NULL";

    internal static void ConfigureAddressModel(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AddressObject>(entity =>
        {
            entity.Property(x => x.PrimaryLanguageId).HasDefaultValue(LanguageId.Russian);
            entity.HasOne<Language>().WithMany().HasForeignKey(x => x.PrimaryLanguageId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AddressObjectName>(entity =>
        {
            entity.HasIndex(x => new { x.AddressObjectId, x.LanguageId }).IsUnique();
            entity.HasOne<Language>().WithMany().HasForeignKey(x => x.LanguageId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Исходные ключи нужны для сверки и сопоставления при переносе. У новых записей они остаются пустыми.
        modelBuilder.Entity<Country>().HasIndex(x => x.CountryIdOld).IsUnique();

        modelBuilder.Entity<Region>(entity =>
        {
            entity.HasIndex(x => x.RegionIdOld).IsUnique();
            entity.HasOne(x => x.Country).WithMany(x => x.Regions).HasForeignKey(x => x.CountryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.ToTable(DatabaseTables.Cities, table => table.HasCheckConstraint(
                RegionRequiresCountryConstraint, RegionRequiresCountrySql));
            entity.HasIndex(x => x.CityIdOld).IsUnique();
            // Один индекс может относиться к нескольким населённым пунктам.
            entity.HasIndex(x => x.Zipcode);
            entity.HasOne(x => x.Country).WithMany().HasForeignKey(x => x.CountryId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Region).WithMany(x => x.Cities).HasForeignKey(x => x.RegionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Street>(entity =>
        {
            entity.HasIndex(x => x.StreetIdOld).IsUnique();
            entity.HasOne(x => x.City).WithMany(x => x.Streets).HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.StreetType).WithMany().HasForeignKey(x => x.StreetTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Миграция AddressClientsContacts дополнительно проверяет согласованность заполненных пар ссылок.
        modelBuilder.Entity<Address>(entity =>
        {
            entity.ToTable(DatabaseTables.Addresses, table => table.HasCheckConstraint(
                StreetRequiresCityConstraint, StreetRequiresCitySql));
            entity.Property(x => x.PrimaryLanguageId).HasDefaultValue(LanguageId.Russian);
            entity.HasOne<Language>().WithMany().HasForeignKey(x => x.PrimaryLanguageId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Country).WithMany().HasForeignKey(x => x.CountryId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Region).WithMany().HasForeignKey(x => x.RegionId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.City).WithMany().HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Street).WithMany().HasForeignKey(x => x.StreetId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AddressText>(entity =>
        {
            entity.ToTable(DatabaseTables.AddressTexts);
            entity.HasKey(x => new { x.AddressId, x.LanguageId });
            entity.HasOne(x => x.Address).WithMany(x => x.Texts).HasForeignKey(x => x.AddressId);
            entity.HasOne<Language>().WithMany().HasForeignKey(x => x.LanguageId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
