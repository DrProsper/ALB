using ALB.AppModel.Models.AddressModels;
using ALB.AppModel.Models.ClientModels;
using ALB.Components.Address;
using ALB.DataModel.ClientModels;
using ALB.DataModel.Localization;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.Components.Clients;

public partial class OrganizationEditor
{
    private const string SaveErrorLog = "The organization could not be saved.";

    [Parameter] public Guid? ClientId { get; set; }
    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = null!;

    private Client? Input { get; set; }
    private LookupOption? Parent { get; set; }
    private IReadOnlyList<LookupOption> Profiles { get; set; } = [];
    private IReadOnlyList<LookupOption> Ministries { get; set; } = [];
    private IReadOnlyList<LookupOption> Applications { get; set; } = [];
    private DocumentStatus Documents { get; set; } = new(0, false, false);
    private string? Original { get; set; }
    private bool ReadOnly { get; set; } = true;
    private bool MayChangeChecked { get; set; }
    private string? ServiceWarning { get; set; }
    private bool Protected => Input?.IsBlocked == true && !MayChangeChecked;
    private bool Busy { get; set; }
    private string? Error { get; set; }

    protected override async Task OnInitializedAsync()
    {
        var principal = await Directory.GetPrincipalAsync();
        ReadOnly = !DirectoryRights.Allows(principal, DirectoryRights.Edit);
        MayChangeChecked = DirectoryRights.Allows(principal, DirectoryRights.Checked);
        var language = LangService.CurrentLanguageId;
        var model = await Directory.LoadClientAsync(ClientId, language);
        if (model is null)
        {
            Error = ErrorMessagesResources.RecordNotFound;
            return;
        }

        Input = model.Client;
        Documents = model.Documents;
        ServiceWarning = model.ServiceWarning;
        if (Input.ParentId is { } parentId) Parent = new LookupOption(parentId, model.ParentName ?? string.Empty);
        Profiles = await Directory.GetLookupsAsync(DirectoryLookupKind.Profile, language);
        Ministries = await Directory.GetLookupsAsync(DirectoryLookupKind.Ministry, language);
        Applications = await Directory.GetLookupsAsync(DirectoryLookupKind.ApplicationGroup, language);
        Original = DirectoryDraftState.Capture(Input);
    }

    private IReadOnlyList<TextField> ClientFields(Client c) =>
    [
        new(DirectoryResources.ClientCode, () => c.Code, v => c.Code = v, 4),
        new(DirectoryResources.RegistrationNumber, () => c.RegistrationNumber, v => c.RegistrationNumber = v, 10, Protected),
        new(DirectoryResources.VatNumber, () => c.VatNumber, v => c.VatNumber = v, 12, Protected),
        new(DirectoryResources.TaxNumber, () => c.TaxNumber, v => c.TaxNumber = v, 10, Protected),
        new(DirectoryResources.CountryPhoneCode, () => c.CountryPhoneCode, v => c.CountryPhoneCode = v, 4),
        new(DirectoryResources.AreaPhoneCode, () => c.AreaPhoneCode, v => c.AreaPhoneCode = v, 6),
        new(MainResources.Phone, () => c.Phone, v => c.Phone = v, 30),
        new(DirectoryResources.AlternatePhone, () => c.AlternatePhone, v => c.AlternatePhone = v, 30),
        new(MainResources.Fax, () => c.Fax, v => c.Fax = v, 30),
        new(DirectoryResources.AlternateFax, () => c.AlternateFax, v => c.AlternateFax = v, 30),
        new(MainResources.Email, () => c.Email, v => c.Email = v, 255),
        new(DirectoryResources.Website, () => c.Website, v => c.Website = v),
        new(MainResources.Notes, () => c.Notes, v => c.Notes = v)
    ];

    private static string Label(string field, LanguageId language) => string.Join(" / ", field, Languages.Name(language));

    private void ChangeParent(LookupOption? selected)
    {
        Parent = selected;
        Input!.ParentId = selected?.Id;
    }

    private async Task PickAddressAsync()
    {
        if (Input?.Address is not { } address) return;
        var parameters = new DialogParameters<AddressPickerDialog> { { editor => editor.Original, address } };
        var dialog = await DialogService.ShowAsync<AddressPickerDialog>(parameters);
        if (await dialog.Result is not { Canceled: false, Data: AddressSelection result }) return;

        address.CountryId = result.Address.CountryId;
        address.RegionId = result.Address.RegionId;
        address.CityId = result.Address.CityId;
        address.StreetId = result.Address.StreetId;
        address.House = result.Address.House;
        address.ZipCode = result.Address.ZipCode;
        address.AddInfo = result.Address.AddInfo;
        Input.CountryPhoneCode = result.CountryPhoneCode ?? Input.CountryPhoneCode;
        Input.AreaPhoneCode = result.AreaPhoneCode ?? Input.AreaPhoneCode;
    }

    private async Task GenerateAsync(bool legal)
    {
        if (Input?.Address is not { } address) return;
        Error = null;
        try
        {
            if (legal)
            {
                var parameters = new DialogParameters<AddressPickerDialog> { { editor => editor.Original, address } };
                var dialog = await DialogService.ShowAsync<AddressPickerDialog>(parameters);
                if (await dialog.Result is not { Canceled: false, Data: AddressSelection result }) return;
                address = result.Address;
            }

            var generated = await AddressAppService.BuildAddressTextsAsync(address);
            foreach (var row in generated)
                SetAddressText(legal, row.LanguageId, row.Text);
        }
        catch (InvalidOperationException exception)
        {
            Error = exception.Message;
        }
    }

    private async Task CopyAddressAsync(bool legal, LanguageId from, LanguageId to)
    {
        var value = legal ? Input!.Translations.First(t => t.LanguageId == from).LegalAddress
            : Input!.Address!.Texts.First(t => t.LanguageId == from).Text;
        var destination = legal ? Input!.Translations.First(t => t.LanguageId == to).LegalAddress
            : Input!.Address!.Texts.First(t => t.LanguageId == to).Text;
        if (!string.IsNullOrEmpty(destination) && !await MessageService.Confirm(DirectoryResources.ReplaceAddressText)) return;
        SetAddressText(legal, to, value ?? string.Empty);
    }

    private void SetAddressText(bool legal, LanguageId language, string value)
    {
        if (legal) Input!.Translations.First(t => t.LanguageId == language).LegalAddress = value;
        else Input!.Address!.Texts.First(t => t.LanguageId == language).Text = value;
    }

    private async Task OpenDocumentsAsync()
    {
        var parameters = new DialogParameters<ClientDocumentsDialog> { { editor => editor.ClientId, Input!.Id }, { editor => editor.ReadOnly, ReadOnly } };
        var dialog = await DialogService.ShowAsync<ClientDocumentsDialog>(parameters);
        await dialog.Result;
        var refreshed = await Directory.LoadClientAsync(Input!.Id, LangService.CurrentLanguageId);
        if (refreshed is not null) Documents = refreshed.Documents;
    }

    private async Task RequestReviewAsync()
    {
        try
        {
            await Directory.RequestReviewAsync(Input!.Id);
            Snackbar.Add(DirectoryResources.ReviewRequested, Severity.Success);
        }
        catch (InvalidOperationException exception)
        {
            Error = exception.Message;
        }
    }

    private async Task SaveAsync()
    {
        if (Input is null || Busy || ReadOnly) return;
        Busy = true;
        Error = null;
        try
        {
            Dialog.Close(DialogResult.Ok(await Directory.SaveClientAsync(Input)));
        }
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
        if (!ReadOnly && Input is not null && Original != DirectoryDraftState.Capture(Input)
            && !await MessageService.Confirm(DirectoryResources.CancelEditor)) return;
        Dialog.Cancel();
    }
}
