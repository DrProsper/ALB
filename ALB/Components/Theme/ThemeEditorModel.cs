using MudBlazor.Utilities;
using PropertyChanged;

namespace ALB.Components.Theme
{
    [AddINotifyPropertyChangedInterface]
    public partial class ThemeEditorModel
    {
        public MudTheme Theme { get; set; } = new AppThemeDefault().Theme();

        public Palette Pl { get => Theme.PaletteLight; set => Theme.PaletteLight = value; }
        public Palette Pd { get => Theme.PaletteDark; set => Theme.PaletteDark = value; }

        public int DefaultBorderRadius
        {
            get => ParsePxToInt(Theme.LayoutProperties.DefaultBorderRadius);
            set => Theme.LayoutProperties.DefaultBorderRadius = $"{value}px";
        }
        public int AppbarHeight
        {
            get => ParsePxToInt(Theme.LayoutProperties.AppbarHeight);
            set => Theme.LayoutProperties.AppbarHeight = $"{value}px";
        }
        public int DrawerWidthLeft
        {
            get => ParsePxToInt(Theme.LayoutProperties.DrawerWidthLeft);
            set => Theme.LayoutProperties.DrawerWidthLeft = $"{value}px";
        }

        /// <summary>
        /// Palette light
        /// </summary>
        
        public MudColor Black { get => Pd.Black.Value; set => Pd.Black = value; }
        public MudColor White { get => Pd.White.Value; set => Pd.White = value; }
        public MudColor Background { get => Pl.Background.Value; set => Pl.Background = value; }
        public MudColor DrawerBackground { get => Pl.DrawerBackground.Value; set => Pl.DrawerBackground = value; }
        public MudColor BackgroundGrey { get => Pl.BackgroundGray.Value; set => Pl.BackgroundGray = value; }
        public MudColor AppbarBackground { get => Pl.AppbarBackground.Value; set => Pl.AppbarBackground = value; }
        public MudColor Primary { get => Pl.Primary.Value; set => Pl.Primary = value; }
        public MudColor PrimaryContrastText { get => Pl.PrimaryContrastText.Value; set => Pl.PrimaryContrastText = value; }
        public MudColor TextPrimary { get => Pl.TextPrimary.Value; set => Pl.TextPrimary = value; }
        public MudColor Secondary { get => Pl.Secondary.Value; set => Pl.Secondary = value; }
        public MudColor SecondaryContrastText { get => Pl.SecondaryContrastText.Value; set => Pl.SecondaryContrastText = value; }
        public MudColor TextSecondary { get => Pl.TextSecondary.Value; set => Pl.TextSecondary = value; }
        public MudColor Tertiary { get => Pl.Tertiary.Value; set => Pl.Tertiary = value; }
        public MudColor TertiaryContrastText { get => Pl.TertiaryContrastText.Value; set => Pl.TertiaryContrastText = value; }
        public MudColor Info { get => Pl.Info.Value; set => Pl.Info = value; }
        public MudColor InfoContrastText { get => Pl.InfoContrastText.Value; set => Pl.InfoContrastText = value; }
        public MudColor Success { get => Pl.Success.Value; set => Pl.Success = value; }
        public MudColor SuccessContrastText { get => Pl.SuccessContrastText.Value; set => Pl.SuccessContrastText = value; }

        public MudColor Warning { get => Pl.Warning.Value; set => Pl.Warning = value; }
        public MudColor WarningContrastText { get => Pl.WarningContrastText.Value; set => Pl.WarningContrastText = value; }
        public MudColor Error { get => Pl.Error.Value; set => Pl.Error = value; }
        public MudColor ErrorContrastText { get => Pl.ErrorContrastText.Value; set => Pl.ErrorContrastText = value; }

        public MudColor Surface { get => Pl.Surface.Value; set => Pl.Surface = value; }
        public MudColor LinesInputs { get => Pl.LinesInputs.Value; set => Pl.LinesInputs = value; }
        public MudColor LinesDefault { get => Pl.LinesDefault.Value; set => Pl.LinesDefault = value; }
        public MudColor TableStriped { get => Pl.TableStriped.Value; set => Pl.TableStriped = value; }


        /// <summary>
        /// Palette dark
        /// </summary>
        public MudColor BlackDark { get => Pd.Black.Value; set => Pd.Black = value; }
        public MudColor WhiteDark { get => Pd.White.Value; set => Pd.White = value; }
        public MudColor BackgroundDark { get => Pd.Background.Value; set => Pd.Background = value; }
        public MudColor DrawerBackgroundDark { get => Pd.DrawerBackground.Value; set => Pd.DrawerBackground = value; }
        public MudColor BackgroundGreyDark { get => Pd.BackgroundGray.Value; set => Pd.BackgroundGray = value; }
        public MudColor AppbarBackgroundDark { get => Pd.AppbarBackground.Value; set => Pd.AppbarBackground = value; }
        public MudColor PrimaryDark { get => Pd.Primary.Value; set => Pd.Primary = value; }
        public MudColor PrimaryContrastTextDark { get => Pd.PrimaryContrastText.Value; set => Pd.PrimaryContrastText = value; }
        public MudColor TextPrimaryDark { get => Pd.TextPrimary.Value; set => Pd.TextPrimary = value; }
        public MudColor SecondaryDark { get => Pd.Secondary.Value; set => Pd.Secondary = value; }
        public MudColor SecondaryContrastTextDark { get => Pd.SecondaryContrastText.Value; set => Pd.SecondaryContrastText = value; }
        public MudColor TextSecondaryDark { get => Pd.TextSecondary.Value; set => Pd.TextSecondary = value; }

        public MudColor TertiaryDark { get => Pd.Tertiary.Value; set => Pd.Tertiary = value; }
        public MudColor TertiaryContrastTextDark { get => Pd.TertiaryContrastText.Value; set => Pd.TertiaryContrastText = value; }
        public MudColor InfoDark { get => Pd.Info.Value; set => Pd.Info = value; }
        public MudColor InfoContrastTextDark { get => Pd.InfoContrastText.Value; set => Pd.InfoContrastText = value; }
        public MudColor SuccessDark { get => Pd.Success.Value; set => Pd.Success = value; }
        public MudColor SuccessContrastTextDark { get => Pd.SuccessContrastText.Value; set => Pd.SuccessContrastText = value; }
        public MudColor WarningDark { get => Pd.Warning.Value; set => Pd.Warning = value; }
        public MudColor WarningContrastTextDark { get => Pd.WarningContrastText.Value; set => Pd.WarningContrastText = value; }
        public MudColor ErrorDark { get => Pd.Error.Value; set => Pd.Error = value; }
        public MudColor ErrorContrastTextDark { get => Pd.ErrorContrastText.Value; set => Pd.ErrorContrastText = value; }

        public MudColor SurfaceDark { get => Pd.Surface.Value; set => Pd.Surface = value; }
        public MudColor LinesInputsDark { get => Pd.LinesInputs.Value; set => Pd.LinesInputs = value; }
        public MudColor LinesDefaultDark { get => Pd.LinesDefault.Value; set => Pd.LinesDefault = value; }

        public MudColor TableStripedDark { get => Pd.TableStriped.Value; set => Pd.TableStriped = value; }

        private int ParsePxToInt(string value)
        {
            return int.TryParse(value.Replace("px", ""), out var velueAsInt)
                ? velueAsInt : 0;
        }
    }
}
