using System.Text.Json.Serialization;

namespace ALB.Services.Preferences;

public class UserPaletteLight : UserPaletteBase
{
    [JsonIgnore] public override Palette Palette { get; set; } = new PaletteLight();
}
