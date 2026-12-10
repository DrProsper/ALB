using ALB.DataModel.PriceModels;
using ALB.DataModel.ProjectModels;

namespace ALB.DataModel.Data;

public class AlbDbContext : DbContext
{
    internal const string IdentityUserIdIndex = "IX_Users_IdentityUserId";
    private const string IdentityUserIdNotBlankConstraint = "CK_Users_IdentityUserId_NotBlank";
    private const string IdentityUserIdNotBlankSql = "\"IdentityUserId\" IS NULL OR btrim(\"IdentityUserId\") <> ''";

    public AlbDbContext()
    {
    }

    public AlbDbContext(DbContextOptions<AlbDbContext> options) : base(options)
    {
    }

    // У regexp_replace без четвёртого аргумента PostgreSQL заменяет только первое совпадение.
    private const string RegexReplaceFunction = "regexp_replace";
    [DbFunction(RegexReplaceFunction, IsBuiltIn = true)]
    public static string ReplacePattern(string text, string pattern, string replacement, string flags) =>
        throw new NotSupportedException(nameof(ReplacePattern));

    public virtual DbSet<AppSetting> AppSettings { get; set; } = null!;
    public virtual DbSet<Language> Languages { get; set; } = null!;

    public virtual DbSet<AddressObject> AddressObjects { get; set; } = null!;
    public virtual DbSet<Address> Addresses { get; set; } = null!;
    public virtual DbSet<AddressText> AddressTexts { get; set; } = null!;
    public virtual DbSet<City> Cities { get; set; } = null!;
    public virtual DbSet<Country> Countries { get; set; } = null!;
    public virtual DbSet<AddressObjectName> AddressObjectNames { get; set; } = null!;
    public virtual DbSet<Region> Regions { get; set; } = null!;
    public virtual DbSet<Street> Streets { get; set; } = null!;

    public virtual DbSet<Client> Clients { get; set; } = null!;
    public virtual DbSet<ClientTranslation> ClientTranslations { get; set; } = null!;
    public virtual DbSet<Contact> Contacts { get; set; } = null!;
    public virtual DbSet<ContactTranslation> ContactTranslations { get; set; } = null!;
    public DbSet<DirectoryLookup> DirectoryLookups { get; set; } = null!;
    public DbSet<ClientDocument> ClientDocuments { get; set; } = null!;
    public DbSet<DirectoryEvent> DirectoryEvents { get; set; } = null!;
    public DbSet<ContactEvent> ContactEvents { get; set; } = null!;
    public DbSet<ContactEquipment> ContactEquipment { get; set; } = null!;
    public DbSet<ClientCompetitorCell> ClientCompetitorCells { get; set; } = null!;
    public DbSet<ClientSubscription> ClientSubscriptions { get; set; } = null!;
    public DbSet<DirectoryNotification> DirectoryNotifications { get; set; } = null!;
    public DbSet<ClientReview> ClientReviews { get; set; } = null!;
    public DbSet<ClientReviewAssignment> ClientReviewAssignments { get; set; } = null!;
    public DbSet<DirectoryAuditEntry> DirectoryAuditEntries { get; set; } = null!;
    public DbSet<DirectoryBusinessReference> DirectoryBusinessReferences => Set<DirectoryBusinessReference>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<PriceCurrency> PriceCurrencies => Set<PriceCurrency>();
    public DbSet<PriceSupplier> PriceSuppliers => Set<PriceSupplier>();
    public DbSet<PriceSupplierTranslation> PriceSupplierTranslations => Set<PriceSupplierTranslation>();
    public DbSet<PriceUnit> PriceUnits => Set<PriceUnit>();
    public DbSet<PriceUnitTranslation> PriceUnitTranslations => Set<PriceUnitTranslation>();
    public DbSet<PriceTaxCode> PriceTaxCodes => Set<PriceTaxCode>();
    public DbSet<PriceGroup> PriceGroups => Set<PriceGroup>();
    public DbSet<PriceProduct> PriceProducts => Set<PriceProduct>();
    public DbSet<PriceProductTranslation> PriceProductTranslations => Set<PriceProductTranslation>();
    public DbSet<PriceBundleComponent> PriceBundleComponents => Set<PriceBundleComponent>();
    public DbSet<PriceWeight> PriceWeights => Set<PriceWeight>();
    public DbSet<PriceBrokerAssignment> PriceBrokerAssignments => Set<PriceBrokerAssignment>();
    public DbSet<PriceReviewAlarm> PriceReviewAlarms => Set<PriceReviewAlarm>();
    public DbSet<PriceChange> PriceChanges => Set<PriceChange>();
    public DbSet<CompetitorMatrixCaption> CompetitorMatrixCaptions => Set<CompetitorMatrixCaption>();

    public virtual DbSet<User> Users { get; set; } = null!;
    public virtual DbSet<UserName> UserNames { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.AddConcurencyTokens();
        modelBuilder.SetDefaultValuesTableName();
        modelBuilder.ConfigureAddressModel();
        modelBuilder.ConfigureClientModel();
        modelBuilder.ConfigureDirectoryWorkspace();
        modelBuilder.ConfigureProjects();
        modelBuilder.ConfigurePriceList();

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable(DatabaseTables.Users, table => table.HasCheckConstraint(
                IdentityUserIdNotBlankConstraint, IdentityUserIdNotBlankSql));
            // Снимаем общее значение по умолчанию для строк, чтобы отсутствие связи хранилось как NULL.
            entity.Property(x => x.IdentityUserId).HasDefaultValueSql(null);
            entity.HasIndex(x => x.IdentityUserId).HasDatabaseName(IdentityUserIdIndex).IsUnique();
            entity.HasIndex(x => x.UserIdOld).IsUnique();
        });

        modelBuilder.Entity<Language>().HasData(LanguageSeedData.Create());
    }
}
