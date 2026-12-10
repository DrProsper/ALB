namespace ALB.Components.Buttons;

public partial class ButtonSelect
{
    protected override Task OnInitializedAsync()
    {
        Class ??= "b-ok";
        Icon ??= Icons.Material.Filled.Save;

        return base.OnInitializedAsync();
    }
}
