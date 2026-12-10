using ALB.AppModel.Models.ClientModels;

namespace ALB.Components.Clients;

public partial class ClientContactPicker
{
    [Parameter] public bool AllowOrganizationOnly { get; set; }
    [Parameter] public Guid? InitialClientId { get; set; }
    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = null!;

    private Guid? SelectedClientId { get; set; }
    private bool ShowContacts { get; set; }

    protected override void OnInitialized()
    {
        SelectedClientId = InitialClientId;
        ShowContacts = InitialClientId.HasValue;
    }

    private void SelectOrganization(Guid clientId)
    {
        SelectedClientId = clientId;
        ShowContacts = true;
    }

    private void Accept(ClientContactSelection selection) => Dialog.Close(DialogResult.Ok(selection));
}
