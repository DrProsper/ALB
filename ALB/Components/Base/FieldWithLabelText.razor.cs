using System.Linq.Expressions;

namespace ALB.Components.Base;

public partial class FieldWithLabelText
{
    [Parameter] public int LabelWidth { get; set; } = 4;
    [Parameter] public string Label { get; set; } = String.Empty;
    [Parameter] public string LabelClass { get; set; } = String.Empty;
    [Parameter] public string LabelStyle { get; set; } = String.Empty;
    [Parameter] public Expression<Func<string>>? For { get; set; }
    [Parameter] public string BodyClass { get; set; } = String.Empty;
    [Parameter] public int BodyWidth { get; set; } = 8;
    [Parameter] public bool NoLabel { get; set; }
    [Parameter] public string Style { get; set; } = String.Empty;
    [Parameter] public string Class { get; set; } = String.Empty;
    [Parameter] public string Text { get; set; } = String.Empty;
    [Parameter] public EventCallback<string> TextChanged { get; set; }
    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public bool Horizontal { get; set; }
    
    /// <summary>
    /// Если не горизонтальная ориентация, то проверим BodyWidth.
    /// Если он не установлен, то ставим 12 (на всю ширину поля)
    /// </summary>
    /// <param name="parameters"></param>
    /// <returns></returns>
    public override Task SetParametersAsync(ParameterView parameters)
    {
        if (!parameters.TryGetValue(nameof(Horizontal), out bool h))
        { return base.SetParametersAsync(parameters); }

        if (h) return base.SetParametersAsync(parameters);

        if (!parameters.TryGetValue(nameof(BodyWidth), out int w))
        { BodyWidth = 12; }

        return base.SetParametersAsync(parameters);
    }

    protected override Task OnParametersSetAsync()
    {
        if (!Horizontal)
        {

            LabelWidth = BodyWidth;
        }

        BodyClass += " field-label";
        return base.OnParametersSetAsync();
    }
}
