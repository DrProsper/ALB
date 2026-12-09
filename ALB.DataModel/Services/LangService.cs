using Microsoft.Extensions.Configuration;

namespace ALB.DataModel.Services;

public class LangService : ILangService
{
    private readonly IConfiguration configuration;
    private readonly IDbContextFactory<AlbDbContext> dbFactory;

    public LangService(IConfiguration configuration, IDbContextFactory<AlbDbContext> dbFactory)
    {
        this.configuration = configuration;
        this.dbFactory = dbFactory;
        LoadLanguages();
    }


    private void LoadLanguages()
    {
        using var db = dbFactory.CreateDbContext();
        var languages = db.Languages.AsNoTracking().ToDictionary(language => language.LanguageId);

        // Если в таблице Languages несколько отметок по умолчанию, приоритет задаёт AppOptions.
        var defaultLanguage = languages.Values
            .Where(language => language.IsDefaultLanguage)
            .OrderBy(language => language.LanguageId != AppOptions.DefaultLanguage)
            .ThenBy(language => language.LanguageId)
            .FirstOrDefault()
            ?? languages.GetValueOrDefault(AppOptions.DefaultLanguage)
            ?? throw new InvalidOperationException(ErrorMessagesResources.DefaultLanguageNotSet);

        Languages.List = languages;
        Languages.Default = defaultLanguage;
        CurrentLanguage = defaultLanguage;
    }

    /// <summary>
    /// Язык справочников, выбранный при загрузке конфигурации языков.
    /// </summary>
    public Language CurrentLanguage { get; private set; } = new();

    public LanguageId CurrentLanguageId => CurrentLanguage.LanguageId;
}
