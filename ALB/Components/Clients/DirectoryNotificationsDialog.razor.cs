using ALB.AppModel.Models.ClientModels;
using ALB.DataModel.ClientModels;

namespace ALB.Components.Clients;

public partial class DirectoryNotificationsDialog
{
    private IReadOnlyList<DirectoryNotificationRow> Rows = [];
    protected override async Task LoadAsync() => Rows = await Directory.GetNotificationsAsync(LangService.CurrentLanguageId);
    private Task OpenClientAsync(DirectoryNotificationRow row) =>
        row.Kind == DirectorySubscriptionKind.ContactChanged && row.SubjectId is { } contact && contact != row.ClientId
            ? DialogService.ShowAsync<ContactEditor>(new DialogParameters<ContactEditor> { { d => d.ContactId, contact } }, DirectoryDialogBase.EditorOptions)
            : DialogService.ShowAsync<OrganizationEditor>(new DialogParameters<OrganizationEditor> { { d => d.ClientId, row.ClientId } }, DirectoryDialogBase.EditorOptions);
    private Task MarkAsync(DirectoryNotificationRow row) => RunAsync(async () => { await Directory.CloseNotificationAsync(row.Id); await LoadAsync(); });
}
