using ALB.AppModel.Services.Prices;

namespace ALB.Components.Prices;

public partial class PriceJournal
{
    [Parameter] public int? Product { get; set; }
    [Parameter] public int? Group { get; set; }
    [Parameter] public int? Supplier { get; set; }
    private bool Open, Failed;
    private async Task<TableData<PriceActivity>> ReadPageAsync(TableState state, CancellationToken token)
    {
        try
        {
            var rows = await Catalog.ReadChangesAsync(Product, Group, Supplier, state.Page * state.PageSize, state.PageSize, token);
            return new() { Items = rows.Items, TotalItems = rows.TotalItems };
        }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            Log.LogError(ex, "Price journal load failed"); Failed = true; await InvokeAsync(StateHasChanged); return new() { Items = [] };
        }
    }
}
