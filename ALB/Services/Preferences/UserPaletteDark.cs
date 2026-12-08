using System.Text.Json.Serialization;

namespace ALB.Services.Preferences;

public class UserPaletteDark : UserPaletteBase
{
    [JsonIgnore] public override Palette Palette { get; set; } = new PaletteDark();
}
