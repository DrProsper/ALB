namespace ALB.Components.Base;

public partial class FieldLabelText
{
    [Parameter] public int LabelWidth { get; set; }
    [Parameter] public string? Text { get; set; }
    [Parameter] public Size Size { get; set; }
    [Parameter] public string ClassNames { get; set; } = String.Empty;
    [Parameter] public string StyleNames { get; set; } = String.Empty;
    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string ForId { get; set; } = String.Empty;
}
