using ALB.AppModel.Models.ClientModels;

namespace ALB.Components.Clients;

public partial class ClientReviewsDialog
{
    private IReadOnlyList<ClientReviewRow> Rows = [];
    private ClientReviewRow? Selected;
    private string Result = string.Empty;
    private bool Checked;
    protected override async Task LoadAsync() => Rows = await Directory.GetReviewsAsync(LangService.CurrentLanguageId);
    private void Select(ClientReviewRow row) { Selected = row; Result = string.Empty; Checked = false; }
    private Task ShowDocumentsAsync(ClientReviewRow row) => DialogService.ShowAsync<ClientDocumentsDialog>(
        new DialogParameters<ClientDocumentsDialog> { { d => d.ClientId, row.ClientId } }, DirectoryDialogBase.EditorOptions);
    private Task SaveAsync() => RunAsync(async () =>
    {
        if (Selected is null) return;
        await Directory.CompleteReviewAsync(Selected.Id, Result, Checked);
        Selected = null;
        await LoadAsync();
    });
}
