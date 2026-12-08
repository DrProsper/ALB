using ALB.DataModel.Data;
using ALB.DataModel.Users;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using LocalStorageContext = ALB.AppModel.Data.LocalStorageContext;

namespace ALB.AppModel.Services;

public struct LocalStorageResult<TValue>
{
    /// <summary>Gets and sets whether the operation succeeded.</summary>
    public bool Success { get; set; }

    /// <summary>Gets and sets the result value of the operation.</summary>
    public TValue Value { get; set; }
}

/// <summary>
/// Сервис предназначен для чтения и записи информации в локальное хранилище пользователя.
/// Пользователь всегда берется от CurrentUser.Id.
/// Чтение обеспечивает кеширование по словарю.
/// В базе данных создана таблица <see cref="UserStorage"/>
/// </summary>
public class LocalStorageService(IDbContextFactory<LocalStorageContext> contextFactory, IAuthUser currentUser)
    : ILocalStorage
{
    private Dictionary<string, string> CachedValues { get; set; } = new();
    private IAuthUser CurrentUser { get; set; } = currentUser;

    public async Task<TValue> GetAsync<TValue>() where TValue : new()
    {
        var result = await GetAsync<TValue>(typeof(TValue).Name);
        return result.Value;
    }

    public async Task<LocalStorageResult<TValue>> GetAsync<TValue>(string key, bool useCache = true) where TValue : new()
    {
        var result = new LocalStorageResult<TValue>();
        if (CachedValues.TryGetValue(key, out var value))
        {
            result.Value = JsonSerializer.Deserialize<TValue>(value) ?? new TValue();
            result.Success = true;
            return result;
        }

        await using var db = await contextFactory.CreateDbContextAsync();
        var rec = await db.UserStorages.FindAsync(CurrentUser.User.UserId, key);

        if (rec?.Value is null)
        {
            result.Value = new TValue();
            return result;
        }

        result.Value = JsonSerializer.Deserialize<TValue>(rec.Value) ?? new TValue();
        CachedValues.Remove(key);
        CachedValues[key] = rec.Value;
        result.Success = true;

        return result;
    }

    public async Task SetAsync<TValue>(TValue value) => await SetAsync(typeof(TValue).Name, value);

    public async Task SetAsync<TValue>(string key, TValue value)
    {
        await using var db = await contextFactory.CreateDbContextAsync();

        UserStorage? rec = await db.UserStorages.FindAsync(CurrentUser.User.UserId, key);

        if (rec is null)
        {
            rec = new UserStorage
            {
                UserId = CurrentUser.User.UserId,
                Key = key
            };
            db.UserStorages.Add(rec);
        }

        rec.Value = JsonSerializer.Serialize(value);

        CachedValues[key] = rec.Value;

        await db.SaveChangesAsync();

    }

    public async Task DeleteAsync(string key)
    {
        await using var db = await contextFactory.CreateDbContextAsync();

        await db.UserStorages.Where(x => (x.UserId == CurrentUser.User.UserId) && (x.Key == key))
            .ExecuteDeleteAsync();

        // Не забудим про кэш
        CachedValues.Remove(key);
    }
}
