using System.ComponentModel.DataAnnotations;
using ALB.CommonLibrary.Attributes;

namespace ALB.DataModel.Localization;

/// <summary>
/// Таблица языков, используемых в системе.
/// Применяется для таблиц - переводов.
/// </summary>
[Table(DatabaseTables.Languages)]
public class Language
{
    /// <summary>
    /// Код языка
    /// </summary>
    [Key]
    public LanguageId LanguageId { get; set; } = LanguageId.None;

    /// <summary>
    /// Название языка на этом языке
    /// </summary>
    [NotEmpty, MaxStringLengh(50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Название языка на английском языке
    /// </summary>
    [NotEmpty, MaxStringLengh(50)]
    public string NameEnglish { get; set; } = String.Empty;

    [NotEmpty, MaxStringLengh(3)]
    public string ShortName { get; set; } = String.Empty;

    [NotEmpty, MaxStringLengh(5)]
    public string Culture { get; set; } = String.Empty;

    /// <summary>
    /// Устанавливает язык для ввода наименований и прочих выборов
    /// по-умолчанию для пользователя.
    /// Например, при создании <see cref="Client"/>, выбирает вкладку с наименованием и адресом на этом языке.
    /// </summary>
    public bool IsDefaultLanguage { get; set; }

    /// <summary>
    /// Устанавливает язык интерфейса по-умолчанию для пользователя
    /// </summary>
    public bool IsDefaultCulture { get; set; } = false;
}
