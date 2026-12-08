namespace ALB.AppModel.Services;

public interface ILocalStorage
{
    Task<LocalStorageResult<TValue>> GetAsync<TValue>(string key, bool useCache = true) where TValue : new();

    Task<TValue> GetAsync<TValue>() where TValue : new();

    Task SetAsync<TValue>(TValue value);
    Task SetAsync<TValue>(string key, TValue value);
    Task DeleteAsync(string key);
}
