using ALB.AppModel.Services.Prices;
using ALB.Resources;

namespace ALB.Components.Prices;

public partial class PriceProductPage
{
    [Parameter] public int ProductId { get; set; }
    private PriceItem? Item;
    private List<PricePoint>? Points;
    private DateTime? Day;
    private bool HistoryError, HistoryBusy;
    private string? Error;
    private CancellationTokenSource Load = new();

    protected override async Task OnParametersSetAsync()
    {
        Load.Cancel();
        Load.Dispose();
        Load = new();
        var token = Load.Token;
        Item = null; Points = null; Error = null; HistoryError = HistoryBusy = false; Day = null;
        try
        {
            var item = await Catalog.ReadItemAsync(ProductId, token);
            token.ThrowIfCancellationRequested();
            Item = item;
            if (item is null) Error = PriceResources.NotFound;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception ex) { Log.LogError(ex, "Price product load failed"); Error = PriceResources.Failed; }
    }

    private async Task ReadHistoryAsync(bool byDate)
    {
        if (Item?.Product is not { SupplierId: int supplier } product) { Points = []; return; }
        var token = Load.Token;
        HistoryBusy = true; HistoryError = false; Points = null;
        try
        {
            var rows = await History.ReadAsync(supplier, product.Code, byDate && Day.HasValue ? DateOnly.FromDateTime(Day.Value) : null, token);
            token.ThrowIfCancellationRequested(); Points = rows;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception ex) { Log.LogWarning(ex, "Price archive read failed"); HistoryError = true; }
        finally { if (!token.IsCancellationRequested) HistoryBusy = false; }
    }

    private async Task ChangeReviewAsync(bool unlock)
    {
        if (Item is null || !await MessageService.Confirm(PriceResources.ConfirmReview)) return;
        try { await Catalog.ReviewAsync(ProductId, Item.Product.Xmin, unlock, Load.Token); await OnParametersSetAsync(); }
        catch (PriceEditException ex) { Error = ex.Message; }
        catch (Exception ex) when (!Load.IsCancellationRequested) { Log.LogError(ex, "Price review failed"); Error = PriceResources.Failed; }
    }

    public void Dispose() { Load.Cancel(); Load.Dispose(); }
}
