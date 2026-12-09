using ALB.AppModel.Models.ClientModels;
using ALB.DataModel.ClientModels;
using ALB.DataModel.Localization;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.Components.Clients;

public partial class ContactEditor
{
    private const string SaveErrorLog = "The contact could not be saved.";

    [Parameter] public Guid? ContactId { get; set; }
    [Parameter] public Guid? ClientId { get; set; }
    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = null!;

    private Contact? Input { get; set; }
    private ContactLinksDraft? Links { get; set; }
    private LookupOption? Organization { get; set; }
    private string? Original { get; set; }
    private string? Error { get; set; }
    private bool ReadOnly { get; set; } = true;
    private bool Busy { get; set; }

    private DateTime? BirthDate
    {
        get => Input?.BirthDate?.ToDateTime(TimeOnly.MinValue);
        set => Input!.BirthDate = value.HasValue ? DateOnly.FromDateTime(value.Value) : null;
    }

    protected override async Task OnInitializedAsync()
    {
        ReadOnly = !DirectoryRights.Allows(await Directory.GetPrincipalAsync(), DirectoryRights.Edit);
        var model = await Directory.LoadContactAsync(ContactId, ClientId, LangService.CurrentLanguageId);
        if (model is null)
        {
            Error = ErrorMessagesResources.RecordNotFound;
            return;
        }

        Input = model.Contact;
        Links = new ContactLinksDraft
        {
            OriginalEvents = ContactId.HasValue ? await Directory.GetContactEventsAsync(Input.Id) : [],
            OriginalEquipment = ContactId.HasValue ? await Directory.GetContactEquipmentAsync(Input.Id) : []
        };
        Links.Events.AddRange(Links.OriginalEvents);
        Links.Equipment.AddRange(Links.OriginalEquipment);
        if (Input.ClientId != Guid.Empty)
            Organization = new LookupOption(Input.ClientId, model.ClientName ?? string.Empty);
        Original = DirectoryDraftState.Capture(Input);
    }

    private static IReadOnlyList<TextField> NameFields(ContactTranslation row) =>
    [
        new(DirectoryResources.LastName, () => row.LastName, v => row.LastName = v, 100),
        new(DirectoryResources.FirstName, () => row.FirstName, v => row.FirstName = v, 100),
        new(DirectoryResources.MiddleName, () => row.MiddleName, v => row.MiddleName = v, 100),
        new(DirectoryResources.JobTitle, () => row.JobTitle, v => row.JobTitle = v)
    ];

    private static IReadOnlyList<TextField> ContactFields(Contact row) =>
    [
        new(MainResources.Department, () => row.Department, v => row.Department = v, 100),
        new(MainResources.Email, () => row.Email, v => row.Email = v, 255),
        new(MainResources.Phone, () => row.Phone, v => row.Phone = v, 30),
        new(DirectoryResources.AlternatePhone, () => row.AlternatePhone, v => row.AlternatePhone = v, 30),
        new(DirectoryResources.MobilePhone, () => row.MobilePhone, v => row.MobilePhone = v, 30),
        new(DirectoryResources.AlternateMobilePhone, () => row.AlternateMobilePhone, v => row.AlternateMobilePhone = v, 30),
        new(DirectoryResources.HomePhone, () => row.HomePhone, v => row.HomePhone = v, 30),
        new(MainResources.Fax, () => row.Fax, v => row.Fax = v, 30),
        new(DirectoryResources.AlternateFax, () => row.AlternateFax, v => row.AlternateFax = v, 30),
        new(nameof(Contact.Skype), () => row.Skype, v => row.Skype = v),
        new(nameof(Contact.Icq), () => row.Icq, v => row.Icq = v),
        new(MainResources.Notes, () => row.Notes, v => row.Notes = v)
    ];

    private void ChangeOrganization(LookupOption? value)
    {
        Organization = value;
        Input!.ClientId = value?.Id ?? Guid.Empty;
    }

    private async Task<IEnumerable<string>> FindSalutationsAsync(LanguageId language, string? text, CancellationToken token) =>
        await Directory.GetSalutationsAsync(language, text, token);

    private async Task SaveAsync()
    {
        if (Input is null || Busy || ReadOnly) return;
        Busy = true;
        Error = null;
        try { Dialog.Close(DialogResult.Ok(await Directory.SaveContactAsync(Input, Links))); }
        catch (DbUpdateConcurrencyException) { Error = DirectoryResources.RecordChanged; }
        catch (InvalidOperationException exception) { Error = exception.Message; }
        catch (Exception exception)
        {
            Log.LogError(exception, SaveErrorLog);
            Error = ErrorMessagesResources.Error_saving_record;
        }
        finally { Busy = false; }
    }

    private async Task CancelAsync()
    {
        if (!ReadOnly && Input is not null && (Links?.Changed == true || Original != DirectoryDraftState.Capture(Input))
            && !await MessageService.Confirm(DirectoryResources.CancelEditor)) return;
        Dialog.Cancel();
    }
}
