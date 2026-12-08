using ALB.Components.Base;
using ALB.Resources;

namespace ALB.Components.Buttons;

public partial class ButtonCancel : BaseButton
{
    protected override Task OnInitializedAsync()
    {
        Class ??= "b-cancel";
        Icon ??= Icons.Material.Filled.Cancel;

        ToolTips = MainResources.Cancel_changes;
        Text = MainResources.Cancel;

        return base.OnInitializedAsync();
    }
}
