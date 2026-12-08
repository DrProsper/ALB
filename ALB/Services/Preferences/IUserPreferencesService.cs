namespace ALB.Services.Preferences;

public interface IUserPreferencesService
{
    /// <summary>
    /// Loads UserPreferences in local storage
    /// </summary>
    /// <returns>UserPreferences object. Null when no settings were found.</returns>
    public Task<UserPreferences> LoadUserPreferences();
    /// <summary>
    /// Saves UserPreferences in local storage
    /// </summary>
    /// <param name="userPreferences">The userPreferences to save in the local storage</param>
    public Task SaveUserPreferences(UserPreferences userPreferences);

    /// <summary>
    /// Loads UserTheme in local storage
    /// </summary>
    /// <returns>MudTheme object. Null when no settings were found.</returns>
    public Task<MudTheme> LoadUserTheme();

    /// <summary>
    /// Saves UserTheme in local storage
    /// </summary>
    /// <param name="theme">The userTheme to save in the local storage</param>
    public Task SaveUserTheme(MudTheme theme);
}
