namespace ALB.DataModel;

/// <summary>
/// Журнал операций
/// </summary>
public partial class LogRecord
{
    public Guid Logid { get; set; }

    public Guid Userid { get; set; }

    public TableId TableId { get; set; }

    /// <summary>
    /// row_id
    /// </summary>
    public Guid RowId { get; set; }

    /// <summary>
    /// operation_date
    /// </summary>
    public DateTime OperationDate { get; set; }

    public LogOperationType Operation { get; set; } = LogOperationType.None;

    /// <summary>
    /// Описание объекта
    /// </summary>
    public string Description { get; set; } = string.Empty;
}
