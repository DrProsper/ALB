using MudBlazor.Utilities;

namespace ALB.Components.Theme;

public abstract class AppTheme
{
    public abstract MudTheme Theme();

    protected static readonly PaletteLight DefaultLightPalette = new()
    {
        AppbarText = "#424242",
        AppbarBackground = "rgba(0,0,30,0.1)",
        BackgroundGray = "#F9FAFC",
        Background = "#EEEEFF",
        TextSecondary = "#425466",
        Dark = "#110E2D",
        DarkLighten = "#1A1643",
        GrayDefault = "#4B5563",
        GrayLight = "#9CA3AF",
        GrayLighter = "#adbdccff",
        DrawerBackground = "rgba(0,0,30,0.1)",
        TableStriped = new MudColor(Colors.Shades.Black).SetAlpha(0.01).ToString(MudColorOutputFormats.RGBA)
    };
    protected static readonly PaletteDark DefaultDarkPalette = new()
    {
        AppbarText = "#92929f",
        AppbarBackground = "rgba(0,0,0,0)",
        BackgroundGray = "#1a1a27",
        Surface = "#1e1e2d",
        Background = "#151521",
        Dark = "#111019",
        DarkLighten = "#1A1643",
        TextPrimary = "#ffffff",
        TextSecondary = "#92929f",
        TextDisabled = "#ffffff33",
        ActionDefault = "#92929f",
        DrawerIcon = "#92929f",
        DrawerText = "#92929f",
        DrawerBackground = "#151521",
        OverlayLight = "#1e1e2d80",
        Divider = "#5c5c6a",
        TableStriped = new MudColor(Colors.Shades.Black).SetAlpha(0.01).ToString(MudColorOutputFormats.RGBA)
    };
    protected static readonly Shadow DefaultShadows = new()
    {
        Elevation = new string[]
        {
            "none",
            "0 2px 4px -1px rgba(6, 24, 44, 0.2)",
            "0px 3px 1px -2px rgba(0,0,0,0.2),0px 2px 2px 0px rgba(0,0,0,0.14),0px 1px 5px 0px rgba(0,0,0,0.12)",
            "0 30px 60px rgba(0,0,0,0.12)",
            "0 6px 12px -2px rgba(50,50,93,0.25),0 3px 7px -3px rgba(0,0,0,0.3)",
            "0 50px 100px -20px rgba(50,50,93,0.25),0 30px 60px -30px rgba(0,0,0,0.3)",
            "0px 3px 5px -1px rgba(0,0,0,0.2),0px 6px 10px 0px rgba(0,0,0,0.14),0px 1px 18px 0px rgba(0,0,0,0.12)",
            "0px 4px 5px -2px rgba(0,0,0,0.2),0px 7px 10px 1px rgba(0,0,0,0.14),0px 2px 16px 1px rgba(0,0,0,0.12)",
            "0px 5px 5px -3px rgba(0,0,0,0.2),0px 8px 10px 1px rgba(0,0,0,0.14),0px 3px 14px 2px rgba(0,0,0,0.12)",
            "0px 5px 6px -3px rgba(0,0,0,0.2),0px 9px 12px 1px rgba(0,0,0,0.14),0px 3px 16px 2px rgba(0,0,0,0.12)",
            "0px 6px 6px -3px rgba(0,0,0,0.2),0px 10px 14px 1px rgba(0,0,0,0.14),0px 4px 18px 3px rgba(0,0,0,0.12)",
            "0px 6px 7px -4px rgba(0,0,0,0.2),0px 11px 15px 1px rgba(0,0,0,0.14),0px 4px 20px 3px rgba(0,0,0,0.12)",
            "0px 7px 8px -4px rgba(0,0,0,0.2),0px 12px 17px 2px rgba(0,0,0,0.14),0px 5px 22px 4px rgba(0,0,0,0.12)",
            "0px 7px 8px -4px rgba(0,0,0,0.2),0px 13px 19px 2px rgba(0,0,0,0.14),0px 5px 24px 4px rgba(0,0,0,0.12)",
            "0px 7px 9px -4px rgba(0,0,0,0.2),0px 14px 21px 2px rgba(0,0,0,0.14),0px 5px 26px 4px rgba(0,0,0,0.12)",
            "0px 8px 9px -5px rgba(0,0,0,0.2),0px 15px 22px 2px rgba(0,0,0,0.14),0px 6px 28px 5px rgba(0,0,0,0.12)",
            "0px 8px 10px -5px rgba(0,0,0,0.2),0px 16px 24px 2px rgba(0,0,0,0.14),0px 6px 30px 5px rgba(0,0,0,0.12)",
            "0px 8px 11px -5px rgba(0,0,0,0.2),0px 17px 26px 2px rgba(0,0,0,0.14),0px 6px 32px 5px rgba(0,0,0,0.12)",
            "0px 9px 11px -5px rgba(0,0,0,0.2),0px 18px 28px 2px rgba(0,0,0,0.14),0px 7px 34px 6px rgba(0,0,0,0.12)",
            "0px 9px 12px -6px rgba(0,0,0,0.2),0px 19px 29px 2px rgba(0,0,0,0.14),0px 7px 36px 6px rgba(0,0,0,0.12)",
            "0px 10px 13px -6px rgba(0,0,0,0.2),0px 20px 31px 3px rgba(0,0,0,0.14),0px 8px 38px 7px rgba(0,0,0,0.12)",
            "0px 10px 13px -6px rgba(0,0,0,0.2),0px 21px 33px 3px rgba(0,0,0,0.14),0px 8px 40px 7px rgba(0,0,0,0.12)",
            "0px 10px 14px -6px rgba(0,0,0,0.2),0px 22px 35px 3px rgba(0,0,0,0.14),0px 8px 42px 7px rgba(0,0,0,0.12)",
            "0 50px 100px -20px rgba(50, 50, 93, 0.25), 0 30px 60px -30px rgba(0, 0, 0, 0.30)",
            "2.8px 2.8px 2.2px rgba(0, 0, 0, 0.02),6.7px 6.7px 5.3px rgba(0, 0, 0, 0.028),12.5px 12.5px 10px rgba(0, 0, 0, 0.035),22.3px 22.3px 17.9px rgba(0, 0, 0, 0.042),41.8px 41.8px 33.4px rgba(0, 0, 0, 0.05),100px 100px 80px rgba(0, 0, 0, 0.07)",
            "0px 0px 20px 0px rgba(0, 0, 0, 0.05)"
        }
    };
    protected static readonly LayoutProperties DefaultLayoutProperties = new()
    {
        DefaultBorderRadius = "6px"
    };
    protected static readonly Typography DefaultTypography = new()
    {
        Default = new DefaultTypography()
        {
            FontFamily = new[] { "Public Sans", "Roboto", "Arial", "sans-serif" },
            LetterSpacing = "normal"
        },
        H1 = new H1Typography()
        {
            FontSize = "4rem",
            FontWeight = "700",
        },
        H3 = new H3Typography()
        {
            FontSize = "3rem",
            FontWeight = "600",
            LineHeight = "1.8",
        },
        H4 = new H4Typography()
        {
            FontSize = "1.8rem",
            FontWeight = "700",
        },
        H5 = new H5Typography()
        {
            FontSize = "1.8rem",
            FontWeight = "700",
            LineHeight = "2",
        },
        H6 = new H6Typography()
        {
            FontSize = "1.125rem",
            FontWeight = "700",
            LineHeight = "2",
        },
        Subtitle1 = new Subtitle1Typography()
        {
            FontSize = "1.1rem",
            FontWeight = "500"
        },
        Subtitle2 = new Subtitle2Typography()
        {
            FontSize = "1rem",
            FontWeight = "600",
            LineHeight = "1.8",
        },
        Body1 = new Body1Typography()
        {
            FontSize = "1rem",
            FontWeight = "400"
        },
        Button = new ButtonTypography()
        {
            TextTransform = "none"
        }
    };

}
