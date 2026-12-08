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
        var l = db.Languages.ToDictionary(x => x.LanguageId);
        Languages.List = l;

        var defauLanguage = db.Languages.FirstOrDefault(x => x.IsDefaultLanguage);
        if (defauLanguage is not null)
        {
            Languages.Default = defauLanguage;

            //TODO Добывить считывание языка и культуры у пользователя
            CurrentLanguage = defauLanguage;
        }
        else
        {
            throw new Exception(ErrorMessagesResources.DefaultLanguageNotSet);
        }
    }

    /// <summary>
    /// Текущий язык в рамках сессии пользователя
    /// Устанавливается при авторизации из <see cref="User"/>
    /// </summary>
    public Language CurrentLanguage { get; private set; } = new();

    public LanguageId CurrentLanguageId => CurrentLanguage.LanguageId;
}
