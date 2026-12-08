using ALB.Components.Base;
using ALB.Resources;

namespace ALB.Components.Buttons;

public partial class ButtonSave : BaseButton
{
    protected override Task OnInitializedAsync()
    {
        Class ??= "b-ok";
        Icon ??= Icons.Material.Filled.Save;

        ToolTips = MainResources.Save_changes;
        Text = MainResources.Save;

        return base.OnInitializedAsync();
    }
}
