using MudBlazor.Utilities;

namespace ALB.Components.Theme;

public partial class ThemeColorPicker
{
    [Parameter] public MudColor PickedColor { get; set; } = new("#000000");
    [Parameter] public EventCallback<MudColor> PickedColorChanged { get; set; }
    [Parameter] public string Label { get; set; } = String.Empty;


    private async Task ChangeColor(MudColor arg)
    {
        PickedColor = arg;
        await PickedColorChanged.InvokeAsync(arg);
    }
}
