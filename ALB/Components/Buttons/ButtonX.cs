using ALB.Components.Base;
using ALB.Resources;

namespace ALB.Components.Buttons;

public partial class ButtonX : BaseButton
{
    protected override Task OnInitializedAsync()
    {
        Class ??= "b-close";
        Icon ??= Icons.Material.Filled.Clear;

        ToolTips = MainResources.Clear;
        Text = MainResources.Clear;

        return base.OnInitializedAsync();
    }
}
