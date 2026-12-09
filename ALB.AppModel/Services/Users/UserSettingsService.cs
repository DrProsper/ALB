using ALB.AppModel.Services.Storage;
using ALB.DataModel.Data;
using ALB.DataModel.Users;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Users
{
    public class UserSettingsService(IDbContextFactory<AlbDbContext> dbFactory, ILocalStorage localStorage) : IUserSettingsService
    {
        private const string Key = nameof(UserSettings);
        private const string SettingName = nameof(UserSettings.ShowDeletedRecords);
        
        private UserSettings settings = new();

        public async Task<UserSettings> LoadUserSettings()
        {
            var result = await localStorage.GetAsync<UserSettings>(Key+":"+SettingName);
            return result.Value;
        }

        public async Task SaveUserSettings(UserSettings userSettings)
        {
            await localStorage.SetAsync(Key + ":" + SettingName, userSettings);
        }

        public UserSettings Settings => settings;

        // Событие для обновления UI в компонентах
        public event Action OnChange;

        // Инициализация при входе
        public async Task InitializeAsync()
        {
            settings = await LoadUserSettings();
        }

        // Сохранение с обновлением UI
        public async Task UpdateShowDeletedRecords(bool value)
        {
            settings.ShowDeletedRecords = value;
            await SaveUserSettings(settings);
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
