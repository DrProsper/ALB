using ALB.AppModel.Services.Users;
using ALB.Components.Theme;
using ALB.Services;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Components.Web;

namespace ALB.Components.Layout
{
    public partial class MainLayout : LayoutComponentBase, IDisposable
    {
#nullable disable
        [Inject] private LayoutService LayoutService { get; set; }
        [Inject] public IUserSettingsService UserSettingsService { get; set; }
        [Inject] ProtectedLocalStorage SessionStore { get; set; }
        private MudThemeProvider MudThemeProvider { get; set; }

#nullable restore

        private bool drawerOpen = true;
        private bool themeEditorOpen;

        private async Task ThemeEditorToggle()
        {
            themeEditorOpen = !themeEditorOpen;

            var options = new DialogOptions
            {
                CloseOnEscapeKey = true,
                CloseButton = true,
                FullWidth = true,
                MaxWidth = MaxWidth.ExtraLarge
            };

            var param = new DialogParameters<ThemeEditor>();

            var dialog = await DialogService.ShowAsync<ThemeEditor>(param, options);

            var result = await dialog.Result;
            if (!result!.Canceled) // Сохранили результат
            {
                return;
            }
            StateHasChanged();
        }
        private void DrawerToggle()
        {
            drawerOpen = !drawerOpen;
        }

        protected override async Task OnInitializedAsync()
        {
            await LayoutService.LoadUserPreferences();
            LayoutService.MajorUpdateOccured += LayoutServiceOnMajorUpdateOccured!;

            await UserSettingsService.InitializeAsync();
            UserSettingsService.OnChange += StateHasChanged;
            
            await base.OnInitializedAsync();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender)
            {
                var darkMode = await SessionStore.GetAsync<bool>("DarkMode");
                if (darkMode.Success)
                {
                    LayoutService.SetDarkMode(darkMode.Value);
                }

                if (MudThemeProvider != null)
                {
                    await ApplyUserPreferences();
                    await MudThemeProvider.WatchSystemDarkModeAsync(OnSystemPreferenceChanged);
                }
            }
        }

        private async Task ApplyUserPreferences()
        {
            var defaultDarkMode = await MudThemeProvider.GetSystemDarkModeAsync();
            await LayoutService.ApplyUserPreferences(defaultDarkMode);
            StateHasChanged();
        }

        private async Task OnSystemPreferenceChanged(bool newValue)
        {
            await LayoutService.OnSystemPreferenceChanged(newValue);
        }

        public void Dispose()
        {
            LayoutService.MajorUpdateOccured -= LayoutServiceOnMajorUpdateOccured!;
            UserSettingsService.OnChange -= StateHasChanged;
        }

        private void LayoutServiceOnMajorUpdateOccured(object sender, EventArgs e) => StateHasChanged();
        
        private void UserSettingsChanged(object sender, EventArgs e) => StateHasChanged();

        private void ShowDeletedRowsChanged(bool obj)
        {
            _ = UserSettingsService.UpdateShowDeletedRecords(obj);
        }

        private async Task ToggleDarkMode(MouseEventArgs arg)
        {
             await LayoutService.ToggleDarkMode();
             await SessionStore.SetAsync("DarkMode", LayoutService.IsDarkMode);
        }
    }
}
