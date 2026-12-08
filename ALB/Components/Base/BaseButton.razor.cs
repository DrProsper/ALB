namespace ALB.Components.Base;

partial class BaseButton : ComponentBase
{
    [Parameter] public string ToolTips { get; set; } = string.Empty;

    [Parameter] public string Text { get; set; } = string.Empty;

    [Parameter] public EventCallback Clicked { get; set; }

    [Parameter] public Size Size { get; set; } = Size.Medium;

    [Parameter] public string? Icon { get; set; }

    [Parameter] public Size IconSize { get; set; } = Size.Medium;

    [Parameter] public bool Disabled { get; set; }

    [Parameter] public string? Class { get; set; }

    [Parameter] public ButtonType ButtonType { get; set; } = ButtonType.Button;
    [Parameter] public Variant Variant { get; set; } = Variant.Filled;
    [Parameter] public Color Color { get; set; } = Color.Primary;

    private async Task OnClick()
    {
        await Clicked.InvokeAsync();
    }
}
