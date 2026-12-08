namespace ALB.DataModel.Data;

public class AlbDbContext : DbContext
{
    public AlbDbContext()
    {

    }

    public AlbDbContext(DbContextOptions<AlbDbContext> options) : base(options)
    {

    }

    public virtual DbSet<AppSetting> AppSettings { get; set; } = null!;
    public virtual DbSet<Language> Languages { get; set; } = null!;

    #region Address tables
    public virtual DbSet<AddressObject> AddressObjects { get; set; } = null!;
    public virtual DbSet<Address> Addresses { get; set; } = null!;
    public virtual DbSet<City> Cities { get; set; } = null!;
    public virtual DbSet<Country> Countries { get; set; } = null!;
    public virtual DbSet<AddressObjectName> AddressObjectNames { get; set; } = null!;
    public virtual DbSet<Region> Regions { get; set; } = null!;
    public virtual DbSet<Street> Streets { get; set; } = null!;
    #endregion

    #region Clients
    //public virtual DbSet<Client> Clients { get; set; } = null!;
    //public virtual DbSet<ClientName> ClientNames { get; set; } = null!;
    //public virtual DbSet<ClientMinistry> ClientMinistries { get; set; } = null!;

    #endregion

    public virtual DbSet<User> Users { get; set; } = null!;
    public virtual DbSet<UserName> UserNames { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Добавление свойства Xmin для всех сущностей, реализующих IHasConcurrencyToken
        modelBuilder.AddConcurencyTokens();

        modelBuilder.SetDefaultValuesTableName();

        modelBuilder.Entity<Language>().HasData(
            new Language { LanguageId = LanguageId.Russian, ShortName = "RUS", Name = "Русский", NameEnglish = "Russian", Culture = "ru-RU", IsDefaultCulture = false, IsDefaultLanguage = true },
            new Language { LanguageId = LanguageId.English, ShortName = "ENG", Name = "English", NameEnglish = "English", Culture = "en-EN", IsDefaultCulture = false, IsDefaultLanguage = true },
            new Language { LanguageId = LanguageId.Ukrain, ShortName = "UKR", Name = "Українська", NameEnglish = "Ukrain", Culture = "uk-UK", IsDefaultCulture = false, IsDefaultLanguage = true });

        #region Address model

        /*modelBuilder.Entity<AddressObject>(e =>
        {
            e.ToTable("AddressObjects").HasKey(e => e.Id);
            e.Property(b => b.Id).HasDefaultValueSql("gen_random_uuid()");
            e.Property(b => b.CreateTime).HasDefaultValueSql("now()");
            e.Property(b => b.ModifyTime).HasDefaultValueSql("now()");
            e.HasOne(a => a.Author).WithMany()
                .HasForeignKey(f => f.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(w => w.Owner).WithMany()
                .HasForeignKey(f => f.OwnerId)
                .OnDelete(DeleteBehavior.Restrict); ;
        });

        modelBuilder.Entity<AddressObjectName>(e =>
        {
            e.ToTable("AddressObjectNames").HasKey(e => e.Id);
            e.Property(b => b.Id).HasDefaultValueSql("gen_random_uuid()");
            e.HasOne(c => c.AddressObject).WithMany(d => d.Names)
                .HasForeignKey(d => d.AddressObjectId);
        });*/

        /* Изыскания различных стратегий наследования
        modelBuilder.Entity<AddressObject>().UseTpcMappingStrategy();
        modelBuilder.Entity<AddressObject>().ToTable("AddressObjects").HasKey(e => e.Id);
        modelBuilder.Entity<AddressObject>().Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");

        modelBuilder.Entity<AddressObject>() //.ToTable("AddressObjects")
        .HasDiscriminator<string>("object_type")
        .HasValue<AddressObject>("AddressObject")
        .HasValue<Country>("Country")
        .HasValue<Region>("Region")
        .HasValue<City>("City")
        .HasValue<Street>("Street");
        */

        //modelBuilder.Entity<AddressObject>().UseTpcMappingStrategy();

        /*modelBuilder.Entity<Country>(e =>
        {
            e.ToTable("Countries", tableBuilder =>
                    tableBuilder.Property(a => a.Id))
                .HasBaseType<AddressObject>();
            e.Property(p => p.Id).HasDefaultValueSql("gen_random_uuid()");
        });

        modelBuilder.Entity<Region>(e =>
        {
            e.ToTable("Regions", tableBuilder =>
                tableBuilder.Property(a => a.Id)).HasBaseType<AddressObject>();
            e.Property(p => p.Id).HasDefaultValueSql("gen_random_uuid()");
        });

        modelBuilder.Entity<City>(e =>
        {
            e.ToTable("Cities", tableBuilder =>
                tableBuilder.Property(a => a.Id)).HasBaseType<AddressObject>();
            e.Property(p => p.Id).HasDefaultValueSql("gen_random_uuid()");
        });*/

        /*modelBuilder.Entity<CityType>(e =>
        {
            e.ToTable("CityTypes", tableBuilder =>
                tableBuilder.Property(a => a.Id)).HasBaseType<AddressObject>();
            e.Property(p => p.Id).HasDefaultValueSql("gen_random_uuid()");
        });*/

        /*modelBuilder.Entity<Street>(e =>
        {
            e.ToTable("Streets", tableBuilder =>
                tableBuilder.Property(a => a.Id)).HasBaseType<AddressObject>();
            e.Property(p => p.Id).HasDefaultValueSql("gen_random_uuid()");
        });*/

        /*modelBuilder.Entity<StreetType>(e =>
        {
            e.ToTable("StreetTypes", tableBuilder =>
                tableBuilder.Property(a => a.Id)).HasBaseType<AddressObject>();
            e.Property(p => p.Id).HasDefaultValueSql("gen_random_uuid()");
        });*/

        #endregion

    }
}
