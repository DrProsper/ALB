using ALB.AppModel.Models.ClientModels;
using ALB.AppModel.Services;
using ALB.IdentityModel.Services;
using ALB.Resources;
using ALB.Services;
using Microsoft.AspNetCore.Components.Forms;
using System.Text.Encodings.Web;

namespace ALB.Components.Clients;

public partial class ClientDocumentsDialog
{
    private const string OperationErrorLog = "The organization document action failed.";
    private const string OleExtension = ".ole";
    private const string OleLabel = "OLE";

    [Parameter] public Guid ClientId { get; set; }
    [Parameter] public bool ReadOnly { get; set; }
    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = null!;

    private IReadOnlyList<ClientDocumentRow> Rows { get; set; } = [];
    private Guid? Id { get; set; }
    private DateTime? Date { get; set; }
    private string? Notes { get; set; }
    private IBrowserFile? File { get; set; }
    private bool Editing { get; set; }
    private bool CanEdit { get; set; }
    private bool Busy { get; set; }
    private string? Error { get; set; }
    private int FileVersion { get; set; }

    protected override async Task OnInitializedAsync()
    {
        CanEdit = !ReadOnly && DirectoryRights.Allows(await Directory.GetPrincipalAsync(), DirectoryRights.Edit);
        await RunAsync(ReloadAsync);
    }

    private async Task ReloadAsync() => Rows = await Directory.GetDocumentsAsync(ClientId);

    private void StartEdit(ClientDocumentRow? row)
    {
        Error = null;
        Id = row?.Id;
        Date = row?.Date?.ToDateTime(TimeOnly.MinValue);
        Notes = row?.Notes;
        File = null;
        FileVersion++;
        Editing = true;
    }

    private void ChooseFile(InputFileChangeEventArgs args) => File = args.File;
    private void CancelEdit() => Editing = false;
    private void Close() => Dialog.Close();

    private Task SaveAsync() => RunAsync(async () =>
    {
        DirectoryFile? attachment = null;
        if (File is { } file)
        {
            if (file.Size > Directory.DocumentUploadLimit)
                throw new InvalidOperationException(string.Format(DirectoryResources.DocumentTooLarge,
                    Directory.DocumentUploadLimit));

            await using var stream = file.OpenReadStream(Directory.DocumentUploadLimit);
            using var buffer = new MemoryStream((int)file.Size);
            await stream.CopyToAsync(buffer);
            // Скачивание через attachment и универсальный MIME не открывает присланные HTML- и SVG-файлы внутри ALB.
            attachment = new DirectoryFile(file.Name, null, buffer.ToArray());
        }

        await Directory.SaveDocumentAsync(ClientId, Id, Date.HasValue ? DateOnly.FromDateTime(Date.Value) : null, Notes, attachment);
        CancelEdit();
        await ReloadAsync();
    });

    private Task DownloadAsync(ClientDocumentRow row, bool original = false) => RunAsync(async () =>
    {
        var attachment = await Directory.GetDocumentAsync(row.Id, original)
            ?? throw new InvalidOperationException(ErrorMessagesResources.RecordNotFound);
        await DirectoryBrowserFile.DownloadAsync(JSRuntime, attachment with { ContentType = null });
    });

    private async Task RemoveAsync(ClientDocumentRow row)
    {
        var description = string.IsNullOrWhiteSpace(row.FileName) ? row.Notes ?? string.Empty : row.FileName;
        if (!await MessageService.Confirm(string.Format(MessagesResources.Confirm_to_delete__0_, HtmlEncoder.Default.Encode(description)))) return;

        await RunAsync(async () =>
        {
            await Directory.RemoveDocumentAsync(row.Id);
            if (Id == row.Id) CancelEdit();
            await ReloadAsync();
        });
    }

    private async Task RunAsync(Func<Task> action)
    {
        Busy = true;
        Error = null;
        try { await action(); }
        catch (InvalidOperationException exception) { Error = exception.Message; }
        catch (Exception exception)
        {
            Log.LogError(exception, OperationErrorLog);
            Error = ErrorMessagesResources.Error_saving_record;
        }
        finally { Busy = false; }
    }
}
