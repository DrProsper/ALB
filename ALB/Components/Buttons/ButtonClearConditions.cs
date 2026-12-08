using ALB.Components.Base;
using ALB.Resources;

namespace ALB.Components.Buttons;

public partial class ButtonClearConditions : BaseButton
{
    protected override Task OnInitializedAsync()
    {
        Class ??= "b-cancel";
        Icon ??= Icons.Material.Filled.Clear;

        ToolTips = MainResources.Clear_conditions;
        Text = MainResources.Clear_conditions;

        return base.OnInitializedAsync();
    }
}
