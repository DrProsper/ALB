using ALB.Components.Base;
using ALB.Resources;

namespace ALB.Components.Buttons;

public class ButtonFind : BaseButton
{
    protected override Task OnParametersSetAsync()
    {
        Class ??= "b-ok";
        Icon ??= Icons.Material.Filled.Search;

        ToolTips = MainResources.Find;
        Text = MainResources.Find;
        Variant = Variant.Text;

        return base.OnParametersSetAsync();
    }
}
