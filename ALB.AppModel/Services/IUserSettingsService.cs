using ALB.DataModel.Users;

namespace ALB.AppModel.Services;

public interface IUserSettingsService
{
    UserSettings Settings { get; }

    event Action OnChange;
    Task InitializeAsync();
    Task<UserSettings> LoadUserSettings();
    Task SaveUserSettings(UserSettings userSettings);

    Task UpdateShowDeletedRecords(bool value);
}