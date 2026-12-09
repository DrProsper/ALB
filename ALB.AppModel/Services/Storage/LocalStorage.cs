using ALB.AppModel.Services.Users;
using ALB.DataModel.Data;
using ALB.DataModel.Users;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using LocalStorageContext = ALB.AppModel.Data.LocalStorageContext;

namespace ALB.AppModel.Services.Storage;

public struct LocalStorageResult<TValue>
{
    /// <summary>Gets and sets whether the operation succeeded.</summary>
    public bool Success { get; set; }

    /// <summary>Gets and sets the result value of the operation.</summary>
    public TValue Value { get; set; }
}

/// <summary>
/// Сервис предназначен для чтения и записи информации в локальное хранилище пользователя.
/// Настройки хранятся по прикладному UserId, который сохраняется при смене логина.
/// В базе данных создана таблица <see cref="UserStorage"/>
/// </summary>
public class LocalStorageService(IDbContextFactory<LocalStorageContext> contextFactory, IAuthUser currentUser)
    : ILocalStorage
{
    private readonly Dictionary<(Guid UserId, string Key), string> cachedValues = new();

    public async Task<TValue> GetAsync<TValue>() where TValue : new()
    {
        var result = await GetAsync<TValue>(typeof(TValue).Name);
        return result.Value;
    }

    public async Task<LocalStorageResult<TValue>> GetAsync<TValue>(string key, bool useCache = true) where TValue : new()
    {
        var userId = (await currentUser.GetUserAsync())?.UserId ?? Guid.Empty;
        var cacheKey = (userId, key);
        if ((useCache || userId == Guid.Empty) && cachedValues.TryGetValue(cacheKey, out var value))
        {
            return new LocalStorageResult<TValue>
            {
                Value = JsonSerializer.Deserialize<TValue>(value) ?? new TValue(),
                Success = true
            };
        }

        // У сеанса без профиля могут быть временные настройки. Общей записи с пустым Id в базе нет.
        var result = new LocalStorageResult<TValue> { Value = new TValue() };
        if (userId == Guid.Empty) return result;

        await using var db = await contextFactory.CreateDbContextAsync();
        var rec = await db.UserStorages.FindAsync(userId, key);

        if (rec?.Value is null)
        {
            cachedValues.Remove(cacheKey);
            return result;
        }

        result.Value = JsonSerializer.Deserialize<TValue>(rec.Value) ?? new TValue();
        cachedValues[cacheKey] = rec.Value;
        result.Success = true;

        return result;
    }

    public async Task SetAsync<TValue>(TValue value) => await SetAsync(typeof(TValue).Name, value);

    public async Task SetAsync<TValue>(string key, TValue value)
    {
        var userId = (await currentUser.GetUserAsync())?.UserId ?? Guid.Empty;
        var json = JsonSerializer.Serialize(value);
        var cacheKey = (userId, key);
        if (userId == Guid.Empty)
        {
            cachedValues[cacheKey] = json;
            return;
        }

        await using var db = await contextFactory.CreateDbContextAsync();

        UserStorage? rec = await db.UserStorages.FindAsync(userId, key);

        if (rec is null)
        {
            rec = new UserStorage
            {
                UserId = userId,
                Key = key
            };
            db.UserStorages.Add(rec);
        }

        rec.Value = json;
        await db.SaveChangesAsync();
        cachedValues[cacheKey] = json;
    }

    public async Task DeleteAsync(string key)
    {
        var userId = (await currentUser.GetUserAsync())?.UserId ?? Guid.Empty;
        if (userId != Guid.Empty)
        {
            await using var db = await contextFactory.CreateDbContextAsync();
            await db.UserStorages.Where(x => x.UserId == userId && x.Key == key)
                .ExecuteDeleteAsync();
        }

        cachedValues.Remove((userId, key));
    }
}
