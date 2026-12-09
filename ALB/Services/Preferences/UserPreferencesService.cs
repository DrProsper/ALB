using ALB.AppModel.Services.Storage;

using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

using static MudBlazor.Colors;

namespace ALB.Services.Preferences;

public class UserPreferencesService(ILocalStorage localStorage) : IUserPreferencesService
{
    private const string Key = nameof(UserPreferences);
    private const string KeyTheme = nameof(UserTheme);
    public async Task<UserPreferences> LoadUserPreferences()
    {
        var result = await localStorage.GetAsync<UserPreferences>(Key);
        return result.Value;
    }

    public async Task SaveUserPreferences(UserPreferences userPreferences)
    {
        await localStorage.SetAsync(Key, userPreferences);
    }

    /// <summary>
    /// Загрузить и преобразовать в MudTheme
    /// </summary>
    public async Task<MudTheme> LoadUserTheme()
    {
        var result = await localStorage.GetAsync<UserTheme>(KeyTheme, false);
        return result.Value.GetMudTheme();
    }

    public async Task SaveUserTheme(MudTheme theme)
    {
        if (theme is not null)
        {
            UserTheme uTheme = await new UserTheme().CreateAsync(theme);
            await localStorage.SetAsync(KeyTheme, uTheme);
        }
    }

}


