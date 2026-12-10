using ALB.AppModel.Services.Prices;
using ALB.DataModel.PriceModels;
using ALB.Resources;
using ALB.Services;

namespace ALB.Components.Prices;

public partial class PriceListPage
{
    [Parameter] public int? GroupId { get; set; }
    [SupplyParameterFromQuery(Name = PriceRoutes.SupplierParameter)]
    public int? SupplierFilter { get; set; }
    private readonly CancellationTokenSource Lifetime = new();
    private List<PriceSupplier> Suppliers = [];
    private List<PriceGroup>? Groups;
    private PriceGroup? CurrentGroup => Groups?.Find(g => g.Id == GroupId);
    private int? AppliedSupplier;
    private PriceSupplier? Supplier => Suppliers.Find(s => s.Id == (CurrentGroup?.SupplierId ?? SupplierFilter));
    private int? MakerId => Supplier is { IsManufacturer: true } supplier ? supplier.Id : null;
    private int? ResellerId => Supplier is { IsManufacturer: false } supplier ? supplier.Id : null;
    private int? SelectedSupplier => Supplier?.Id;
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
        if (Groups is null) return;
        Error = null;
        if (GroupId.HasValue && CurrentGroup is null) Error = PriceResources.NotFound;
    }

    private string? SupplierLabel(int? id)
    {
        var supplier = Suppliers.Find(s => s.Id == id);
        var name = supplier?.Code ?? supplier?.Name;
        return supplier?.PriceDate is DateOnly date ? $"{name} · {date:d}" : name;
    }

    private string? GroupName(int? id) => Groups?.Find(g => g.Id == id)?.Name;

    private void SelectSupplier(int? id)
    {
        Error = AppliedText = Description = null;
        NavigationManager.NavigateTo(PriceRoutes.GroupsForSupplier(id));
    }

    private void BackToGroups()
    {
        Error = AppliedText = Description = null;
        if (GroupId.HasValue) NavigationManager.NavigateTo(PriceRoutes.GroupsForSupplier(SelectedSupplier));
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
