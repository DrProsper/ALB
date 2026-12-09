namespace ALB.DataModel.Localization;

internal static class LanguageSeedData
{
    public const string RussianCulture = "ru-RU";

    private const string RussianCode = "RUS";
    private const string RussianName = "Русский";
    private const string RussianNameInEnglish = "Russian";

    private const string EnglishCode = "ENG";
    private const string EnglishName = "English";
    private const string EnglishCulture = "en-EN";

    private const string UkrainianCode = "UKR";
    private const string UkrainianName = "Українська";
    private const string UkrainianNameInEnglish = "Ukrain";
    private const string UkrainianCulture = "uk-UK";

    // Начальные значения в справочнике должны совпадать при любой культуре запуска EF.
    public static Language[] Create() =>
    [
        new Language
        {
            LanguageId = LanguageId.Russian,
            ShortName = RussianCode,
            Name = RussianName,
            NameEnglish = RussianNameInEnglish,
            Culture = RussianCulture,
            IsDefaultLanguage = true
        },
        new Language
        {
            LanguageId = LanguageId.English,
            ShortName = EnglishCode,
            Name = EnglishName,
            NameEnglish = EnglishName,
            Culture = EnglishCulture,
            IsDefaultLanguage = true
        },
        new Language
        {
            LanguageId = LanguageId.Ukrain,
            ShortName = UkrainianCode,
            Name = UkrainianName,
            NameEnglish = UkrainianNameInEnglish,
            Culture = UkrainianCulture,
            IsDefaultLanguage = true
        }
    ];
}
