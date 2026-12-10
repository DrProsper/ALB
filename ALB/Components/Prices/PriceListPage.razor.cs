using ALB.AppModel.Services.Prices;
using ALB.DataModel.PriceModels;
using ALB.Resources;
using ALB.Services;

namespace ALB.Components.Prices;

public partial class PriceListPage
{
    [Parameter] public int? GroupId { get; set; }
    private readonly CancellationTokenSource Lifetime = new();
    private List<PriceSupplier> Suppliers = [];
    private List<PriceGroup>? Groups;
    private PriceGroup? CurrentGroup => Groups?.Find(g => g.Id == GroupId);
    private int? MakerId, ResellerId, AppliedSupplier;
    private int? SelectedSupplier => MakerId ?? ResellerId;
    private IEnumerable<PriceGroup> VisibleGroups => Groups!.Where(g => SelectedSupplier is null || g.SupplierId == SelectedSupplier);
    private string? Description, AppliedText, Code, Error;
    private bool AllSuppliers, Busy;
    private bool ShowClosed = true;
    private MudTable<PriceRow>? Products;

    protected override async Task OnInitializedAsync()
    {
        try { (Suppliers, Groups) = await Catalog.ReadGroupsAsync(Lifetime.Token); }
        catch (Exception ex) when (!Lifetime.IsCancellationRequested) { Report(ex); }
    }

    protected override void OnParametersSet()
    {
        AppliedText = null;
        if (GroupId.HasValue && Groups is not null && CurrentGroup is null) Error = PriceResources.NotFound;
        if (CurrentGroup?.SupplierId is int id)
        {
            MakerId = Suppliers.Any(s => s.Id == id && s.IsManufacturer == true) ? id : null;
            ResellerId = MakerId is null ? id : null;
        }
    }

    private void SelectSupplier(int? id, bool maker)
    {
        MakerId = maker ? id : null;
        ResellerId = maker ? null : id;
        BackToGroups();
    }

    private void BackToGroups()
    {
        Error = AppliedText = Description = null;
        if (GroupId.HasValue) NavigationManager.NavigateTo(PriceRoutes.List);
    }

    private async Task FindAsync()
    {
        Error = null;
        if (string.IsNullOrWhiteSpace(Code)) return;
        try
        {
            if (await Catalog.FindCodeAsync(Code, Lifetime.Token) is int id) NavigationManager.NavigateTo(PriceRoutes.Product(id));
            else Error = PriceResources.NotFound;
        }
        catch (Exception ex) when (!Lifetime.IsCancellationRequested) { Report(ex); }
    }

    private async Task SearchTextAsync()
    {
        Error = null;
        var previousFilter = (AppliedText, AppliedSupplier);
        AppliedSupplier = AllSuppliers ? null : SelectedSupplier;
        AppliedText = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim();
        if (previousFilter == (AppliedText, AppliedSupplier) && Products is not null) await ReloadAsync();
    }

    private async Task ToggleClosedAsync(bool value) { ShowClosed = value; await ReloadAsync(); }
    private async Task ReloadAsync()
    {
        if (Products is not { } table) return;
        if (table.CurrentPage > 0) table.NavigateTo(MudBlazor.Page.First);
        else await table.ReloadServerData();
    }

    private async Task<TableData<PriceRow>> ReadPageAsync(TableState state, CancellationToken token)
    {
        try
        {
            var result = await Catalog.SearchAsync(AppliedText is null ? GroupId : null, AppliedText is null ? null : AppliedSupplier,
                AppliedText, ShowClosed, state.Page * state.PageSize, state.PageSize, token);
            return new() { Items = result.Items, TotalItems = result.TotalItems };
        }
        catch (Exception ex) when (!token.IsCancellationRequested) { Report(ex); await InvokeAsync(StateHasChanged); return new() { Items = [] }; }
    }

    private async Task ExportAsync()
    {
        if (Busy || GroupId is not int id) return;
        Busy = true;
        try { await DirectoryBrowserFile.DownloadAsync(JSRuntime, await Catalog.ExportGroupAsync(id, Lifetime.Token)); }
        catch (Exception ex) when (!Lifetime.IsCancellationRequested) { Report(ex); }
        finally { Busy = false; }
    }

    private void Report(Exception ex) { Log.LogError(ex, "Price catalog operation failed"); Error = PriceResources.Failed; }
    public void Dispose() { Lifetime.Cancel(); Lifetime.Dispose(); }
}
