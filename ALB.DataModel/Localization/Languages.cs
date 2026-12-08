using ALB.CommonLibrary;

namespace ALB.DataModel.Localization;

public static class Languages
{
    /// <summary>
    /// Список языков из базы данных
    /// </summary>
    public static IDictionary<LanguageId, Language> List { get; set; } = new Dictionary<LanguageId, Language>();

    public static Language Default { get; set; } = new();

    public static LanguageId Id(LanguageNameType nameType, string name)
    {
        var str = nameType switch
        {
            LanguageNameType.Name => List.FirstOrDefault(x => x.Value.Name == name).Key,
            LanguageNameType.NameEnglish => List.FirstOrDefault(x => x.Value.NameEnglish == name).Key,
            LanguageNameType.ShortName => List.FirstOrDefault(x => x.Value.ShortName == name).Key,
            _ => throw new ArgumentOutOfRangeException(nameof(nameType), nameType, null)
        };
        return str;
    }

    public static IList<ListItem<string>> ListItemsString() =>
        List.Select(x => new ListItem<string>(x.ToString(), x.ToString())).ToList();

    public static IList<ListItem<int>> ListItemsInt() =>
        List.Select(x => new ListItem<int>((int)x.Key, x.Value.Name)).ToList();

    public static string Name(LanguageId Id) => List.ContainsKey(Id) ? List[Id].Name : String.Empty;
    public static string NameEnglish(LanguageId Id) =>
        List.ContainsKey(Id) ? List[Id].NameEnglish : String.Empty;
    public static string ShortName(LanguageId language) =>
        List.ContainsKey(language) ? List[language].ShortName : String.Empty;

    public static string CurrentLanguage() => Cultures.Language(Cultures.CurrentCulture());
    public static LanguageId CurrentLanguageId() => Id(LanguageNameType.NameEnglish, Cultures.Language(Cultures.CurrentCulture()));
}
