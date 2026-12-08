using System.Globalization;

namespace ALB.DataModel.Localization;

public static class Cultures
{
    /// <summary>
    /// Словарь с названием культуры
    /// </summary>
    private static IList<string> _cultures = [];

    /// <summary>
    /// Признак, что культуры установлены (считаны из конфигурации)
    /// </summary>
    public static bool IsLoaded { get; private set; }

    public static string Default { get; set; } = string.Empty;
    public static IList<string> List() => _cultures;

    public static void Fill(List<CultureInfo> cultures, string defaultCulture)
    {
        if (IsLoaded) return;
        
        foreach (var сulture in cultures)
        {
            _cultures.Add(сulture.Name);
        }
        Default = defaultCulture;
        IsLoaded = true;
    }
    public static string Name(string language) => _cultures.FirstOrDefault(x => x == language) ?? string.Empty;
    public static string Language(string culture) => _cultures.FirstOrDefault(x => x == culture) ?? string.Empty;

    public static string CurrentCulture() => Thread.CurrentThread.CurrentUICulture.Name;

    public static string CurrentLanguage() => Language(CurrentCulture());
}
