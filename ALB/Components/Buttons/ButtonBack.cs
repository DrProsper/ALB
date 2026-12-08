using ALB.Components.Base;
using ALB.Resources;

namespace ALB.Components.Buttons;

public partial class ButtonBack : BaseButton
{
    protected override Task OnInitializedAsync()
    {
        Class ??= "b-close";
        Icon ??= Icons.Material.Filled.BackHand;

        ToolTips = MainResources.Close;
        Text = MainResources.Close;

        return base.OnInitializedAsync();
    }
}
