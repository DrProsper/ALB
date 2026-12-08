
using MudBlazor.Utilities;

namespace ALB.Components.Theme;

public class AppThemeDefault : AppTheme
{
    public override MudTheme Theme() => new()
    {
        PaletteLight = new PaletteLight
        {
            Black = new MudColor("#272c34"),
            White = Colors.Shades.White,
            Primary = Colors.Blue.Darken1,
            Secondary = Colors.Green.Lighten1,
            Background = Colors.Indigo.Lighten5,
            BackgroundGray = Colors.Indigo.Darken1,
            AppbarBackground = Colors.Indigo.Darken4,
            Error = Colors.Red.Accent1,
            ErrorContrastText = Colors.Red.Accent4,
            ErrorDarken = Colors.Red.Darken2,
            ErrorLighten = Colors.Red.Lighten1
        },
        PaletteDark = new PaletteDark
        {
            Primary = Colors.Green.Accent4,
            Secondary = Colors.Yellow.Darken4,
            Background = new MudColor("#112111"),
            Error = Colors.Red.Lighten3,
            ErrorContrastText = Colors.Red.Lighten1,
            ErrorDarken = Colors.Red.Darken2,
            ErrorLighten = Colors.Red.Darken2
        },
        Shadows = DefaultShadows,
        Typography = DefaultTypography,
        LayoutProperties = DefaultLayoutProperties,
        ZIndex = new ZIndex()
    };


}
