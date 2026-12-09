using ALB.AppModel.Services.Users;
using ALB.CommonLibrary.Extensions;
using ALB.DataModel;
using ALB.DataModel.Data;
using ALB.DataModel.Enums;

using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Diagnostics;
public class LoggingService(IDbContextFactory<AlbDbContext> dbContextFactory, IAuthUser currentUser)
    : ILoggingService
{
    public async Task AddAsync(LogRecord objLogRecord)
    {
        await AddUseridAndDate(objLogRecord);

        if (objLogRecord.Description.Length > 200) objLogRecord.Description = objLogRecord.Description[..200];

        await using var db = await dbContextFactory.CreateDbContextAsync();
        try
        {
            //await db.OperationLogs.AddAsync(objLogRecord);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }

    public async Task AddAsync(TableId tableId, LogOperationType operationType, Guid rowId, string? description)
    {
        LogRecord objLogRecord = new LogRecord
        {
            TableId = tableId,
            RowId = rowId,
            Operation = operationType,
            Description = description ?? String.Empty
        };

        await this.AddAsync(objLogRecord);
    }

    /// <summary>
    /// Метод продублирован для поставки dbContext, чтобы работало внутри транзакции.
    /// </summary>
    /// <param name="dbContext"></param>
    /// <param name="objLogRecord"></param>
    /// <returns></returns>
    public async Task AddAsync(AlbDbContext dbContext, LogRecord objLogRecord)
    {
        await AddUseridAndDate(objLogRecord);
        if (objLogRecord.Description.Length > 200) objLogRecord.Description = objLogRecord.Description[..200];

        try
        {
            //await dbContext.OperationLogs.AddAsync(objLogRecord);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }

    private async Task AddUseridAndDate(LogRecord obj)
    {
        if (obj.Userid == Guid.Empty)
            obj.Userid = (await currentUser.GetUserAsync())?.UserId ?? Guid.Empty;
        if (obj.OperationDate == DateTime.MinValue) obj.OperationDate = DateTime.Now.TruncateToSeconds();
    }

}
