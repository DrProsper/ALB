using MudBlazor.Utilities;

using System.Text.Json.Serialization;

namespace ALB.Services.Preferences;

public abstract class UserPaletteBase
{
    [JsonIgnore] public abstract Palette Palette { get; set; }

    public string Background { get => Palette.Background.Value; set => Palette.Background = value; }
    public string DrawerBackground { get => Palette.DrawerBackground.Value; set => Palette.DrawerBackground = value; }
    public string BackgroundGrey { get => Palette.BackgroundGray.Value; set => Palette.BackgroundGray = value; }
    public string AppbarBackground { get => Palette.AppbarBackground.Value; set => Palette.AppbarBackground = value; }

    public string Primary { get => Palette.Primary.Value; set => Palette.Primary = value; }
    public string PrimaryContrastText { get => Palette.PrimaryContrastText.Value; set => Palette.PrimaryContrastText = value; }
    public string TextPrimary { get => Palette.TextPrimary.Value; set => Palette.TextPrimary = value; }
    public string Secondary { get => Palette.Secondary.Value; set => Palette.Secondary = value; }
    public string SecondaryContrastText { get => Palette.SecondaryContrastText.Value; set => Palette.SecondaryContrastText = value; }
    public string TextSecondary { get => Palette.TextSecondary.Value; set => Palette.TextSecondary = value; }
    public string Tertiary { get => Palette.Tertiary.Value; set => Palette.Tertiary = value; }
    public string TertiaryContrastText { get => Palette.TertiaryContrastText.Value; set => Palette.TertiaryContrastText = value; }
    public string Info { get => Palette.Info.Value; set => Palette.Info = value; }
    public string InfoContrastText { get => Palette.InfoContrastText.Value; set => Palette.InfoContrastText = value; }

    public string Success { get => Palette.Success.Value; set => Palette.Success = value; }
    public string SuccessContrastText { get => Palette.SuccessContrastText.Value; set => Palette.SuccessContrastText = value; }
    public string Warning { get => Palette.Warning.Value; set => Palette.Warning = value; }
    public string WarningContrastText { get => Palette.WarningContrastText.Value; set => Palette.WarningContrastText = value; }
    public string Surface { get => Palette.Surface.Value; set => Palette.Surface = value; }
    /// <summary>Gets or sets the color for input lines.</summary>
    public string LinesInputs { get => Palette.LinesInputs.Value; set => Palette.LinesInputs = value; }
    public string LinesDefault { get => Palette.LinesDefault.Value; set => Palette.LinesDefault = value; }
    
    public string TableStriped { get => Palette.TableStriped.Value; set => Palette.TableStriped = value; }

    /*
    /// <summary>Gets or sets the error color.</summary>
    public virtual MudColor Error { get; set; } = (MudColor)Colors.Red.Default;

    /// <summary>
    /// Gets or sets the contrast text color for the error color.
    /// </summary>
    public virtual MudColor ErrorContrastText { get; set; } = (MudColor)Colors.Shades.White;

    /// <summary>Gets or sets the dark color.</summary>
    public virtual MudColor Dark { get; set; } = (MudColor)Colors.Grey.Darken3;

    /// <summary>
    /// Gets or sets the contrast text color for the dark color.
    /// </summary>
    public virtual MudColor DarkContrastText { get; set; } = (MudColor)Colors.Shades.White;

    /// <summary>Gets or sets the disabled text color.</summary>
    public virtual MudColor TextDisabled { get; set; } = (MudColor)new MudColor(Colors.Shades.Black).SetAlpha(0.38).ToString(MudColorOutputFormats.RGBA);

    /// <summary>Gets or sets the default action color.</summary>
    public virtual MudColor ActionDefault { get; set; } = (MudColor)new MudColor(Colors.Shades.Black).SetAlpha(0.54).ToString(MudColorOutputFormats.RGBA);

    /// <summary>Gets or sets the disabled action color.</summary>
    public virtual MudColor ActionDisabled { get; set; } = (MudColor)new MudColor(Colors.Shades.Black).SetAlpha(0.26).ToString(MudColorOutputFormats.RGBA);

    /// <summary>Gets or sets the background color for disabled actions.</summary>
    public virtual MudColor ActionDisabledBackground { get; set; } = (MudColor)new MudColor(Colors.Shades.Black).SetAlpha(0.12).ToString(MudColorOutputFormats.RGBA);

    /// <summary>Gets or sets the drawer text color.</summary>
    public virtual MudColor DrawerText { get; set; } = (MudColor)Colors.Grey.Darken3;

    /// <summary>Gets or sets the drawer icon color.</summary>
    public virtual MudColor DrawerIcon { get; set; } = (MudColor)Colors.Grey.Darken2;

    /// <summary>Gets or sets the appbar text color.</summary>
    public virtual MudColor AppbarText { get; set; } = (MudColor)Colors.Shades.White;

    /// <summary>Gets or sets the color for table lines.</summary>
    public virtual MudColor TableLines { get; set; } = (MudColor)new MudColor(Colors.Grey.Lighten2).SetAlpha(1.0).ToString(MudColorOutputFormats.RGBA);

    /// <summary>Gets or sets the color for striped rows in a table.</summary>
    public virtual MudColor TableStriped { get; set; } = (MudColor)new MudColor(Colors.Shades.Black).SetAlpha(0.02).ToString(MudColorOutputFormats.RGBA);

    /// <summary>Gets or sets the color for table rows on hover.</summary>
    public virtual MudColor TableHover { get; set; } = (MudColor)new MudColor(Colors.Shades.Black).SetAlpha(0.04).ToString(MudColorOutputFormats.RGBA);

    /// <summary>Gets or sets the color for dividers.</summary>
    public virtual MudColor Divider { get; set; } = (MudColor)Colors.Grey.Lighten2;

    /// <summary>Gets or sets the light color for dividers.</summary>
    public virtual MudColor DividerLight { get; set; } = (MudColor)new MudColor(Colors.Shades.Black).SetAlpha(0.8).ToString(MudColorOutputFormats.RGBA);

    /// <summary>Gets or sets the default color for chips.</summary>
    public virtual MudColor ChipDefault { get; set; } = (MudColor)new MudColor(Colors.Shades.Black).SetAlpha(0.08).ToString(MudColorOutputFormats.RGBA);

    /// <summary>Gets or sets the default hover color for chips.</summary>
    public virtual MudColor ChipDefaultHover { get; set; } = (MudColor)new MudColor(Colors.Shades.Black).SetAlpha(0.12).ToString(MudColorOutputFormats.RGBA);*/
}
