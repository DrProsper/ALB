using ALB.Components.Theme;
using ALB.DataModel.Enums;
using ALB.Services.Preferences;

using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace ALB.Services;

public class LayoutService(IUserPreferencesService userPreferencesService)
{
    public UserPreferences UserPreferences { get; set; } = new();
    private bool SystemPreferences { get; set; }

    public DarkLightMode DarkModeToggle = DarkLightMode.System;

    public bool IsDarkMode { get; private set; }

    public MudTheme CurrentTheme { get; set; } = new AppThemeDefault().Theme();

    public Palette CurrentPalette => IsDarkMode ? CurrentTheme.PaletteDark : CurrentTheme.PaletteLight;

    public void SetDarkMode(bool value)
    {
        IsDarkMode = value;
    }

    public async Task LoadUserPreferences()
    {
        UserPreferences = await userPreferencesService.LoadUserPreferences();
        CurrentTheme = await userPreferencesService.LoadUserTheme();
    }

    public async Task ApplyUserPreferences(bool isDarkModeDefaultTheme = false)
    {
        SystemPreferences = isDarkModeDefaultTheme;

        IsDarkMode = UserPreferences.DarkLightTheme switch
        {
            DarkLightMode.Dark => true,
            DarkLightMode.Light => false,
            DarkLightMode.System => isDarkModeDefaultTheme,
            _ => IsDarkMode
        };
        OnMajorUpdateOccured();
    }

    public async Task OnSystemPreferenceChanged(bool newValue)
    {
        SystemPreferences = newValue;
        if (DarkModeToggle == DarkLightMode.System)
        {
            IsDarkMode = newValue;
            OnMajorUpdateOccured();
        }
    }

    public event EventHandler? MajorUpdateOccured;

    private void OnMajorUpdateOccured() => MajorUpdateOccured?.Invoke(this, EventArgs.Empty);

    public async Task ToggleDarkMode()
    {
        switch (DarkModeToggle)
        {
            case DarkLightMode.System:
                DarkModeToggle = DarkLightMode.Light;
                IsDarkMode = false;
                break;
            case DarkLightMode.Light:
                DarkModeToggle = DarkLightMode.Dark;
                IsDarkMode = true;
                break;
            case DarkLightMode.Dark:
                DarkModeToggle = DarkLightMode.System;
                IsDarkMode = SystemPreferences;
                break;
        }

        UserPreferences.DarkLightTheme = DarkModeToggle;
        await userPreferencesService.SaveUserPreferences(UserPreferences);

        OnMajorUpdateOccured();
    }

    public async Task ApplyChanges() => OnMajorUpdateOccured();

    public async Task SaveThemeChanges()
    {
        await userPreferencesService.SaveUserTheme(CurrentTheme);
        OnMajorUpdateOccured();
    }

    public void SetCurrentTheme(MudTheme theme)
    {
        CurrentTheme = theme;
        OnMajorUpdateOccured();
    }

}
