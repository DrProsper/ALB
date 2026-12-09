using ALB.AppModel.Models.AddressModels;
using ALB.CommonLibrary;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.Components.Address;

public partial class StreetEditor
{
    private const string SaveErrorLog = "The street could not be saved.";

    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = null!;
    [Parameter] public Guid CityId { get; set; }
    [Parameter] public Guid? StreetId { get; set; }

    private StreetDraft? Input { get; set; }
    private IReadOnlyList<ListItem<Guid>> Types { get; set; } = [];
    private bool Busy { get; set; }
    private string? Error { get; set; }

    protected override async Task OnInitializedAsync()
    {
        Input = await AddressAppService.LoadStreetAsync(CityId, StreetId);
        if (Input is null)
        {
            Error = ErrorMessagesResources.RecordNotFound;
            return;
        }

        Types = await AddressAppService.GetStreetTypesAsync();
    }

    private async Task SaveAsync()
    {
        if (Input is null || Busy) return;
        Busy = true;
        Error = null;
        try
        {
            var id = await AddressAppService.SaveStreetAsync(Input);
            Dialog.Close(DialogResult.Ok(id));
        }
        catch (DbUpdateConcurrencyException)
        {
            Error = DirectoryResources.RecordChanged;
        }
        catch (InvalidOperationException exception)
        {
            Error = exception.Message;
        }
        catch (Exception exception)
        {
            Log.LogError(exception, SaveErrorLog);
            Error = ErrorMessagesResources.Error_saving_record;
        }
        finally
        {
            Busy = false;
        }
    }

    private void Cancel() => Dialog.Cancel();
}
