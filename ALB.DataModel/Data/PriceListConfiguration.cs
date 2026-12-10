using ALB.DataModel.PriceModels;

namespace ALB.DataModel.Data;

internal static class PriceListConfiguration
{
    public static void ConfigurePriceList(this ModelBuilder builder)
    {
        builder.Entity<PriceCurrency>().ToTable(DatabaseTables.PriceCurrencies);
        builder.Entity<PriceSupplier>(entity =>
        {
            entity.ToTable(DatabaseTables.PriceSuppliers);
            entity.HasOne<PriceCurrency>().WithMany().HasForeignKey(x => x.CurrencyId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<PriceSupplierTranslation>(entity =>
        {
            entity.ToTable(DatabaseTables.PriceSupplierTranslations);
            entity.HasKey(x => new { x.SupplierId, x.LanguageId });
            entity.HasOne<PriceSupplier>().WithMany().HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Language>().WithMany().HasForeignKey(x => x.LanguageId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<PriceUnit>().ToTable(DatabaseTables.PriceUnits);
        builder.Entity<PriceUnitTranslation>(entity =>
        {
            entity.ToTable(DatabaseTables.PriceUnitTranslations);
            entity.HasKey(x => new { x.UnitId, x.LanguageId });
            entity.HasOne<PriceUnit>().WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Language>().WithMany().HasForeignKey(x => x.LanguageId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<PriceTaxCode>(entity =>
        {
            entity.ToTable(DatabaseTables.PriceTaxCodes);
            entity.HasIndex(x => x.Code);
        });
        builder.Entity<PriceGroup>(entity =>
        {
            entity.ToTable(DatabaseTables.PriceGroups);
            entity.HasOne<PriceSupplier>().WithMany().HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<PriceGroup>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.SupplierId, x.Name });
        });
        builder.Entity<PriceProduct>(entity =>
        {
            entity.ToTable(DatabaseTables.PriceProducts);
            entity.HasIndex(x => x.Code).IsUnique();
            entity.HasIndex(x => x.Article).IsUnique();
            entity.HasOne<PriceGroup>().WithMany().HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<PriceSupplier>().WithMany().HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<PriceCurrency>().WithMany().HasForeignKey(x => x.CurrencyId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<PriceTaxCode>().WithMany().HasForeignKey(x => x.TaxCodeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<PriceUnit>().WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Country>().WithMany().HasForeignKey(x => x.CountryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.SupplierId, x.NeedsCheck });
            entity.Property(x => x.ProductLine).IsFixedLength();
        });
        builder.Entity<PriceProductTranslation>(entity =>
        {
            entity.ToTable(DatabaseTables.PriceProductTranslations);
            entity.HasKey(x => new { x.ProductId, x.LanguageId });
            entity.HasOne<PriceProduct>().WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Language>().WithMany().HasForeignKey(x => x.LanguageId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<PriceBundleComponent>(entity =>
        {
            entity.ToTable(DatabaseTables.PriceBundleComponents);
            entity.HasOne<PriceProduct>().WithMany().HasForeignKey(x => x.BundleProductId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<PriceProduct>().WithMany().HasForeignKey(x => x.ChildProductId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<PriceWeight>(entity =>
        {
            entity.ToTable(DatabaseTables.PriceWeights);
            entity.HasOne<PriceProduct>().WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<PriceBrokerAssignment>(entity =>
        {
            entity.ToTable(DatabaseTables.PriceBrokerAssignments);
            entity.HasOne<PriceSupplier>().WithMany().HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<PriceReviewAlarm>(entity =>
        {
            entity.HasOne<PriceProduct>().WithMany().HasForeignKey(x => x.ProductId);
            entity.HasOne<User>().WithMany().HasForeignKey(x => x.RecipientId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<PriceChange>(entity =>
        {
            entity.HasOne<PriceProduct>().WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<PriceGroup>().WithMany().HasForeignKey(x => x.GroupId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<PriceSupplier>().WithMany().HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<User>().WithMany().HasForeignKey(x => x.ActorId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
