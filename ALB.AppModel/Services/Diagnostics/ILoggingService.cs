using ALB.DataModel;
using ALB.DataModel.Data;
using ALB.DataModel.Enums;

namespace ALB.AppModel.Services.Diagnostics;

public interface ILoggingService
{
    Task AddAsync(LogRecord objLogRecord);
    Task AddAsync(TableId tableId, LogOperationType operationType, Guid rowId, string? description);

    /// <summary>
    /// Метод продублирован для поставки dbContext, чтобы работало внутри транзакции.
    /// </summary>
    /// <param name="dbContext"></param>
    /// <param name="objLogRecord"></param>
    /// <returns></returns>
    Task AddAsync(AlbDbContext dbContext, LogRecord objLogRecord);
}
