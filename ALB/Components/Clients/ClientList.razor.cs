using ALB.AppModel.Models.ClientModels;
using ALB.CommonLibrary;
using ALB.DataModel.ClientModels;
using ALB.IdentityModel.Services;
using ALB.Resources;
using ALB.Services;
using System.Security.Claims;

namespace ALB.Components.Clients;

public partial class ClientList : IDisposable
{
    private const string BlacklistedRowCssClass = "alb-client-blacklisted";
    private const string SanctionsReviewUnmarkedRowCssClass = "alb-client-sanctions-unmarked";

    [Parameter] public bool AllowOrganizationOnly { get; set; }
    [Parameter] public EventCallback<Guid> OnShowContacts { get; set; }

    private ClientFilter ClientInput { get; } = new();
    private ClientFilter AppliedClients { get; set; } = new();
    private IReadOnlyList<LookupOption> Profiles { get; set; } = [];
    private IReadOnlyList<LookupOption> Ministries { get; set; } = [];
    private IReadOnlyList<LookupOption> Equipment { get; set; } = [];
    private ClientRow? Organization { get; set; }
    private ClientRow? Parent { get; set; }
    private bool CanReview { get; set; }
    private int ClientVersion { get; set; }
    private DirectoryScrollBuffer<ClientRow>? ClientRows { get; set; }

    private IReadOnlyList<TextField> ClientFields =>
    [
        new(AddressResources.ZipCode, () => ClientInput.Postcode, value => ClientInput.Postcode = value),
        new(MainResources.Fax, () => ClientInput.Fax, value => ClientInput.Fax = value),
        new(DirectoryResources.VatNumber, () => ClientInput.Vat, value => ClientInput.Vat = value),
        new(DirectoryResources.TaxNumber, () => ClientInput.Tax, value => ClientInput.Tax = value),
        new(DirectoryResources.FilterResults, () => ClientInput.ResultFilter, value => ClientInput.ResultFilter = value)
    ];

    private IEnumerable<string> EquipmentCategories =>
        Equipment.Where(item => !string.IsNullOrEmpty(item.Category)).Select(item => item.Category!).Distinct().Order();
    private IEnumerable<string> EquipmentSubcategories => Equipment
        .Where(item => item.Category == ClientInput.EquipmentCategory && !string.IsNullOrEmpty(item.Subcategory))
        .Select(item => item.Subcategory!).Distinct().Order();
    private IReadOnlyList<LookupOption> FilteredEquipment => Equipment
        .Where(item => item.Category == ClientInput.EquipmentCategory &&
                    (ClientInput.EquipmentSubcategory is null || item.Subcategory == ClientInput.EquipmentSubcategory)).ToArray();

    protected override async Task InitializeAsync(ClaimsPrincipal principal)
    {
        CanReview = DirectoryRights.Allows(principal, DirectoryRights.Review);
        var language = LangService.CurrentLanguageId;
        ClientInput.Language = language;
        AppliedClients = ClientInput with { ShowDeleted = ShowDeleted };
        Profiles = await Directory.GetLookupsAsync(DirectoryLookupKind.Profile, language);
        Ministries = await Directory.GetLookupsAsync(DirectoryLookupKind.Ministry, language);
        Equipment = await Directory.GetLookupsAsync(DirectoryLookupKind.Equipment, language);
        RefreshClients();
    }

    protected override void OnParametersSet()
    {
        if (!Ready || AppliedClients.ShowDeleted == ShowDeleted) return;
        AppliedClients = AppliedClients with { ShowDeleted = ShowDeleted };
        RefreshClients();
    }

    private Task<GridData<ClientRow>> ReadClientsAsync(GridStateVirtualize<ClientRow> _, CancellationToken token, ListOptions options) =>
        Ready && ClientRows is { } rows ? rows.ReadAsync(options, token) : Task.FromResult(new GridData<ClientRow> { Items = [] });

    protected override void ApplySearch()
    {
        AppliedClients = ClientInput with { ShowDeleted = ShowDeleted };
        RefreshClients();
    }

    private void SelectOrganization(ClientRow? row) => Organization = row;

    private string ClientRowClass(ClientRow row, int _)
    {
        // Как в Access, чёрный список имеет приоритет над отметкой санкционной проверки.
        var statusClass = row.IsBlacklisted ? BlacklistedRowCssClass
            : !row.IsSanctionsChecked ? SanctionsReviewUnmarkedRowCssClass
            : string.Empty;

        return row.Id == Organization?.Id ? $"{SelectedRowCssClass} {statusClass}" : statusClass;
    }

    private Task ShowOrganizationContactsAsync()
    {
        if (Organization is not { } row) return Task.CompletedTask;
        if (OnShowContacts.HasDelegate) return OnShowContacts.InvokeAsync(row.Id);

        NavigationManager.NavigateTo(ContactsFind.ForClient(row.Id));
        return Task.CompletedTask;
    }

    private void ChangeEquipmentCategory(string? value)
    {
        ClientInput.EquipmentCategory = value;
        ClientInput.EquipmentSubcategory = null;
        ClientInput.EquipmentId = null;
    }

    private void ChangeEquipmentSubcategory(string? value)
    {
        ClientInput.EquipmentSubcategory = value;
        ClientInput.EquipmentId = null;
    }

    private Task OpenOrganizationAsync(Guid? id) => RunAsync(async () =>
    {
        var parameters = new DialogParameters<OrganizationEditor> { { editor => editor.ClientId, id } };
        var dialog = await DialogService.ShowAsync<OrganizationEditor>(parameters, DirectoryDialogBase.EditorOptions);
        if (await dialog.Result is { Canceled: false }) RefreshClients();
    });

    private Task ChooseOrganizationAsync() => Organization is { IsDeleted: false } row
        ? ChooseAsync(new ClientContactSelection(row.Id, null)) : Task.CompletedTask;

    private Task ChangeClientStateAsync() => RunAsync(async () =>
    {
        if (Organization is not { } row || !await ConfirmStateAsync(row.Name, row.IsDeleted)) return;
        await Directory.SetClientDeletedAsync(row.Id, !row.IsDeleted);
        if (Parent?.Id == row.Id) Parent = null;
        RefreshClients();
    });

    private void CopyParent() => Parent = Organization;

    private Task SetAsChildAsync() => RunAsync(async () =>
    {
        if (Organization is not { } row || Parent is not { } parent) return;
        await Directory.SetParentAsync(row.Id, parent.Id);
        RefreshClients();
    });

    private Task ExportClientsAsync() => RunAsync(async () => await DirectoryBrowserFile.DownloadAsync(JSRuntime,
        await Directory.ExportClientsAsync(AppliedClients)));

    private Task OpenReviewsAsync() => DialogService.ShowAsync<ClientReviewsDialog>(new DialogParameters(), DirectoryDialogBase.EditorOptions);

    private void RefreshClients()
    {
        Organization = null;
        // Новый поиск начинает прокрутку с первой строки и использует свой набор диапазонов.
        ClientRows?.Dispose();
        var filter = AppliedClients;
        ClientRows = new((options, token, total) => Directory.SearchClientsAsync(filter, options, token, total), Log);
        ClientVersion++;
    }

    public void Dispose() => ClientRows?.Dispose();
}
