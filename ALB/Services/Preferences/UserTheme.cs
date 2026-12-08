using System.Text.Json.Serialization;

namespace ALB.Services.Preferences;

public class UserTheme
{
    [JsonIgnore] public MudTheme MudTheme;

    /// <summary>Gets or sets the palette for the light theme.</summary>
    public UserPaletteLight PaletteLight { get; set; } = new();

    /// <summary>Gets or sets the palette for the dark theme.</summary>
    public UserPaletteDark PaletteDark { get; set; } = new();

    /// <summary>Gets or sets the shadow settings.</summary>
    public Shadow Shadows { get; set; } = new ();

    /// <summary>Gets or sets the typography settings.</summary>
    public Typography Typography { get; set; } = new ();

    /// <summary>Gets or sets the layout properties.</summary>
    //public LayoutProperties LayoutProperties => mudTheme.LayoutProperties;   //{ get; set; } = new ();

    /// <summary>Gets or sets the z-index values.</summary>
    //public ZIndex ZIndex { get; set; } = new ();

    /// <summary>Gets or sets the pseudo CSS styles.</summary>
    //public PseudoCss PseudoCss { get; set; } = new ();

    public UserTheme()
    {
        MudTheme = new();
    }

    /// <summary>
    /// Initializes a new UserTheme instance.
    /// </summary>
    /// <param name="theme"><see cref="T:MudBlazor.MudTheme" /> to convert into UserTheme</param>
    public async Task<UserTheme> CreateAsync(MudTheme theme)
    {
        MudTheme = theme;

        PaletteLight.Palette = theme.PaletteLight;
        PaletteDark.Palette = theme.PaletteDark;
        return await Task.FromResult(this);
    }

    /// <summary>
    /// Преобразуем загруженную пользовательскую тему в MudTheme
    /// </summary>
    /// <returns>MudTheme</returns>
    public MudTheme GetMudTheme()
    {
        MudTheme theme = MudTheme;

        theme.PaletteLight = (PaletteLight)PaletteLight.Palette;
        theme.PaletteDark = (PaletteDark)PaletteDark.Palette;
        return theme;
    }
}
