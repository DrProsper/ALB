using ALB.DataModel.Enums;

namespace ALB.Services.Preferences;

public class UserPreferences()
{
    /// <summary>
    /// The current dark light mode is used
    /// </summary>
    public DarkLightMode DarkLightTheme { get; set; } = DarkLightMode.System;

    /// <returns> Return true is DarkLightTheme is Dark, otherwise false.</returns>
    public bool IsDarkMode => DarkLightTheme switch
    {
        DarkLightMode.Dark => true,
        DarkLightMode.Light => false,
        DarkLightMode.System => false,
        _ => false
    };
}
