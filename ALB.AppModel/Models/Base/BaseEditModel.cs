using ALB.AppModel.Models.Errors;
using ALB.AppModel.Services.Application;
using ALB.DataModel;
using ALB.DataModel.Base;
using ALB.DataModel.Data;
using ALB.DataModel.Enums;

using System.ComponentModel;
using ALB.CommonLibrary.Extensions;
using static System.String;

namespace ALB.AppModel.Models.Base;

public abstract class BaseEditModel<T>(IMainService service,
    Func<AlbDbContext, Guid, bool, Task<T?>> getStorageObject)
    where T : BaseDbObject, INotifyPropertyChanged,
    ICreatable<T>, new()
{
    protected AlbDbContext Db { get; } = service.AlbDbContextFactory().CreateDbContext();
    private Func<AlbDbContext, Guid, bool, Task<T?>> GetStorageObject { get; init; } = getStorageObject;
    public bool IsNewRecord { get; private set; }

    public T Data { get; set; } = new();

    public AppError Error { get; private set; } = new();

    public bool IsDirty { get; set; }

    public string Title { get; set; } = Empty;
    public string PageTitle { get; set; } = AppOptions.PageTitleName;
    public string Author { get; set; } = Empty;
    public string Owner { get; set; } = Empty;
    public DateOnly? CreateDate { get; set; } = new();
    public DateOnly? ModifyDate { get; set; } = new();
    public bool LockedForSave { get; set; }

    public async Task LoadDataAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            Data = T.Create();
            IsNewRecord = true;
        }
        else
        {
            T? data = await GetStorageObject.Invoke(Db, id, true);

            if (data is null)
            {
                Error = new AppError(AppErrorNumber.ObjectNotFound);
                return;
            }
            Data = data;
            await Db.UndoChangesAsync(Data);
        }
    }

    public async Task LoadStorageDataAsync(T? storageRecord)
    {
        if (storageRecord != null)
        {
            if (Equals(storageRecord.Id, Guid.Empty)) // Нет в базе, даже не ищем
            {
                IsNewRecord = true;
            }
            else
            {
                Db.Update(storageRecord);
            }
            Data = storageRecord;
            await Task.CompletedTask;
            /*
            T? existingData = await GetStorageObject.Invoke(Db, storageRecord.Id, true);
            if (existingData is null) // Нет в базе - какая-то ошибка!
            {
                Data = storageRecord;
            }
            else
            {
                Db.Entry(existingData).CurrentValues.SetValues(storageRecord);
                Data = existingData;
            }
        }
        */
        }
    }

    public async Task<bool> SaveChangesAsync()
    {
        await using var transaction = await Db.Database.BeginTransactionAsync();
        try
        {
            await SaveDataAsync();
            await Db.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            return false;
        }
    }

    protected abstract Task SaveDataAsync();

    public async Task UndoChangesAsync()
    {
        await Db.UndoChangesAsync(Data);
    }
}
