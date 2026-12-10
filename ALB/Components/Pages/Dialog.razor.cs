namespace ALB.Components.Pages;

public partial class Dialog
{
    [CascadingParameter] IMudDialogInstance? MudDialog { get; set; }

    void Submit() => MudDialog?.Close(DialogResult.Ok(true));
    void Cancel() => MudDialog?.Cancel();
}
