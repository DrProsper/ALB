namespace ALB.CommonLibrary;

/// <summary>
/// Содержит параметры для выборок строк из запросов,
/// либо по связке <see cref="Page"/> и <see cref="PageSize"/> для страничных списков,
/// либо по связке <see cref="StartIndex"/> и <see cref="RowsCount"/> для виртуальных списков.
/// </summary>
public record PagerOptions(bool IsVirtual)
{
    private static readonly int DefaultPageSize = 10;

    /// <summary>
    /// Номер запрашиваемой страницы. Начинается с нуля.
    /// </summary>
    public int Page
    {
        get;
        set
        {
            if (field.Equals(value)) return;
            field = Math.Max(0, value);
        }
    } = 0;

    /// <summary>
    /// Максимальное количество строк на странице.
    /// </summary>
    public int PageSize { get; set; } = DefaultPageSize;

    /// <summary>
    /// Начальная позиция для запроса части списка.
    /// Используется для виртуализации списков.
    /// </summary>
    public int StartIndex { get; set; }

    /// <summary>
    /// Количество запрашиваемых строк.
    /// Используется для виртуализации списков.
    /// </summary>
    public int RowsCount { get; set; }
    public bool IsVirtual { get; init; } = IsVirtual;
}
