using ALB.AppModel.Services.Addresses;
using ALB.AppModel.Services.Application;
using ALB.AppModel.Services.Clients;
using ALB.AppModel.Services.Diagnostics;
using ALB.AppModel.Services.Projects;
using ALB.AppModel.Services.Prices;
using ALB.AppModel.Services.Storage;
using ALB.AppModel.Services.Users;
using ALB.DataModel.Data;
using ALB.DataModel.Services;
using ALB.IdentityModel.Data;
using ALB.IdentityModel.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using LocalStorageContext = ALB.AppModel.Data.LocalStorageContext;

namespace ALB.AppModel;

public static class Config
{
    private static IConfigurationManager? config;

    /// <summary>
    /// Gets the List of services that are ready for DI registration.
    /// </summary>
    private static IList<ServiceOption> ServiceMap => new List<ServiceOption>()
    {

        /*
         { new (typeof( ICountryEditModel ), typeof( CountryEditModel )) },
        { typeof( ICsoEdit ), typeof( CsoEdit ) },
        { typeof( IClientEdit ), typeof( ClientEdit ) },
        { typeof( IContactEdit ), typeof( ContactEdit ) },
        { typeof( IOfferEdit ), typeof( OfferEdit ) },
        { typeof( IProjectEdit ), typeof( ProjectEdit ) },
        { typeof( IServHistEdit ), typeof( ServHistEdit) },
        { typeof( IServEdit ), typeof( ServEdit) },
        */

        // DB services
        //{ new (typeof( IAppSettingsService ), typeof( AppSettingsService )) },
        { new (typeof( IAddressService ), typeof( AddressService )) },
        { new (typeof( IAddressAppService ), typeof( AddressAppService )) },
        { new (typeof( IUsersService ), typeof( UsersService)) },
        { new (typeof( IUsersRolesService ), typeof( UsersRolesService)) },
        //{ new  (typeof( IClientsService ), typeof( ClientsService )) }
        //{ typeof( IAlbaseParametersService ), typeof( AlbaseParametersService ) },
        /*
        { typeof( ICompaniesService ), typeof( CompaniesService ) },
        { typeof( IContactsService ), typeof( ContactsService ) },
        { typeof( IContractsService ), typeof( ContractsService ) },
        { typeof( ICurrencyService ), typeof( CurrencyService ) },
        { typeof( IEquipmentTypesService ), typeof( EquipmentTypesService ) },
        { typeof( IExcelWorkerService ), typeof( ExcelWorkerService ) },
        { typeof( ILoggingService ), typeof( LoggingService ) },
        { typeof( IOffersService) , typeof( OffersService ) },
        { typeof( IPriceListService ), typeof( PriceListService ) },
        { typeof( IProjectsService ), typeof( ProjectsService ) },
        { typeof( IServHistService ), typeof( ServHistService) },
        { typeof( ISuppliersService ), typeof( SuppliersService ) },        
        */
        
    };

    /// <summary>
    /// Загружаем все подключения к БД и все сервисы в одном месте
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public static void AddAlbServices(this IServiceCollection services, 
        IConfigurationManager? configuration)
    {
        config = configuration ?? throw new ArgumentNullException(nameof(configuration));

        services.ConfigureAlbDatabase()
            .ConfigureStorageDatabase()
            .AlbServicesCollection()
            .ConfigureIdentityDatabase()
            .AddScoped<IAuthUser, AuthUser>()
            .AddScoped<ClientDirectoryService>()
            .AddScoped<ProjectService>()
            .AddScoped<PriceCatalog>()
            .AddScoped<PriceHistoryReader>()
            .AddScoped<IUserSettingsService,UserSettingsService>()
            .AddSingleton<IErrorService, ErrorService>() // при первом вызове
            .AddSingleton<ILangService, LangService>() // Языковая поддержка
            .AddScoped<ILocalStorage, LocalStorageService>()
            .AddScoped<IMainService, MainService>()
        ;
    }

    /// <summary>
    /// Подключение к юазе walbase
    /// </summary>
    /// <param name="services"></param>
    /// <exception cref="ArgumentNullException"></exception>
    /// <returns></returns>
    private static IServiceCollection ConfigureAlbDatabase(this IServiceCollection services)
    {
        if (config is null) throw new ArgumentNullException(nameof(config));

        var npgsqlBbuilder = new NpgsqlConnectionStringBuilder(
            config.GetConnectionString("DefaultConnection"))
        {
            ApplicationName = "WebAlbase",
            Username = config["MainDb:Username"],
            Password = config["MainDb:Password"]
        };
        var connection = npgsqlBbuilder.ConnectionString;

        services.AddDbContextFactory<AlbDbContext>(options =>
        {
            options.UseNpgsql(connection);
            //options.EnableSensitiveDataLogging(true);
            options.EnableDetailedErrors(true);
            options.ConfigureWarnings(wc => wc.Ignore(RelationalEventId.BoolWithDefaultWarning));
        });

        services.AddDbContext<AlbDbContext>(options =>
        {
            options.UseNpgsql(connection);
            //options.EnableSensitiveDataLogging(true);
            options.EnableDetailedErrors(true);
            options.ConfigureWarnings(wc => wc.Ignore(RelationalEventId.BoolWithDefaultWarning));
        }, optionsLifetime: ServiceLifetime.Singleton);

        // Подключение к старой базе для переноса данных в новую базу
        /*
        var npgsqlBbuilder2 = new NpgsqlConnectionStringBuilder(_config.GetConnectionString("OldDbConnection"))
        {
            ApplicationName = "OldAlbase",
            Username = _config["User"],
            Password = _config["Password"]
        };
        var connection2 = npgsqlBbuilder2.ConnectionString;

        services.AddDbContextFactory<AlbaseContext>(options =>
        {
            options.UseNpgsql(connection2);
            //options.EnableSensitiveDataLogging(true);
            options.EnableDetailedErrors(true);
            options.ConfigureWarnings(wc => wc.Ignore(RelationalEventId.BoolWithDefaultWarning));
        });

        services.AddDbContext<AlbaseContext>(options =>
        {
            options.UseNpgsql(connection2);
            //options.EnableSensitiveDataLogging(true);
            options.EnableDetailedErrors(true);
            options.ConfigureWarnings(wc => wc.Ignore(RelationalEventId.BoolWithDefaultWarning));
        }, optionsLifetime: ServiceLifetime.Singleton);
        */
        return services;
    }

    /// <summary>
    /// Подключение к юазе walbase
    /// </summary>
    /// <param name="services"></param>
    /// <exception cref="ArgumentNullException"></exception>
    /// <returns></returns>
    private static IServiceCollection ConfigureIdentityDatabase(this IServiceCollection services)
    {
        if (config is null) throw new ArgumentNullException(nameof(config));

        var identityBaseConnection = config.GetConnectionString("IdentityConnection") ?? throw new InvalidOperationException("Connection string 'IdentityConnection' not found.");
        var identityUsername = config["IdentityDb:Username"] ?? throw new InvalidOperationException("IdentityDb:Username not found in secrets.");
        var identityPassword = config["IdentityDb:Password"] ?? throw new InvalidOperationException("IdentityDb:Password not found in secrets.");
        
        var npgsqlBbuilder = new NpgsqlConnectionStringBuilder(identityBaseConnection)
        {
            ApplicationName = "AlbIdentity",
            Username = identityUsername,
            Password = identityPassword
        };
        var connection = npgsqlBbuilder.ConnectionString;
        
        services.AddDbContextFactory<MyIdentityDbContext>(options =>
        {
            options.UseNpgsql(connection);
            //options.EnableSensitiveDataLogging(true);
            options.EnableDetailedErrors(true);
            options.ConfigureWarnings(wc => wc.Ignore(RelationalEventId.BoolWithDefaultWarning));
        });
        
        services.AddDbContext<IdentityDbContext>(options =>
        {
            options.UseNpgsql(connection);
            options.EnableDetailedErrors(true);
            options.ConfigureWarnings(wc => wc.Ignore(RelationalEventId.BoolWithDefaultWarning));
        });
        return services;
    }

    /// <summary>
    /// Конфигурируем подключение к БД с локальным хранилищем данных пользователей
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    private static IServiceCollection ConfigureStorageDatabase(this IServiceCollection services)
    {
        if (config is null) throw new ArgumentNullException(nameof(config));

        // Контекст для локального хранилища LocalStorageConnection
        var sqlStorageBuilder = new NpgsqlConnectionStringBuilder(config.GetConnectionString("LocalStorageConnection"))
        {
            ApplicationName = "LocalStorageDb",
            Username = config["LocalStorageDb:Username"],
            Password = config["LocalStorageDb:Password"]
        };
        var storageConnection = sqlStorageBuilder.ConnectionString;

        services.AddDbContextFactory<LocalStorageContext>(options =>
        {
            options.UseNpgsql(storageConnection);
            options.EnableDetailedErrors(true);
            options.ConfigureWarnings(wc => wc.Ignore(RelationalEventId.BoolWithDefaultWarning));
        });

        services.AddDbContext<LocalStorageContext>(options =>
        {
            options.UseNpgsql(storageConnection);
            options.EnableDetailedErrors(true);
            options.ConfigureWarnings(wc => wc.Ignore(RelationalEventId.BoolWithDefaultWarning));
        }, optionsLifetime: ServiceLifetime.Singleton);
        return services;
    }

    /// <summary>
    /// Регистрируем все сервисы приложения как Scoped
    /// </summary>
    /// <param name="serviceCollection"></param>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    /// <returns></returns>
    private static IServiceCollection AlbServicesCollection(this IServiceCollection serviceCollection)
    {
        if (config is null) throw new ArgumentNullException(nameof(config));

        foreach (var mapping in ServiceMap)
        {
            switch (mapping.ServiceScope)
            {
                case ServiceImplementType.Transient:
                    serviceCollection.AddTransient(mapping.InterfaceServiceType, mapping.ServiceType);
                    break;
                case ServiceImplementType.Scoped:
                    serviceCollection.AddScoped(mapping.InterfaceServiceType, mapping.ServiceType);
                    break;
                case ServiceImplementType.Singleton:
                    serviceCollection.AddSingleton(mapping.InterfaceServiceType, mapping.ServiceType);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

        }

        return serviceCollection;
    }

    private record ServiceOption(Type InterfaceServiceType, Type ServiceType,
        ServiceImplementType ServiceScope = ServiceImplementType.Scoped)
    {
        public readonly Type InterfaceServiceType = InterfaceServiceType;
        public readonly Type ServiceType = ServiceType;
        public readonly ServiceImplementType ServiceScope = ServiceScope;
    }

    private enum ServiceImplementType
    {
        Transient,
        Scoped,
        Singleton
    }
}
