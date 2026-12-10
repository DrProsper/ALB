using ALB.DataModel.PriceModels;

namespace ALB.Components.Prices;

public partial class PriceTaxCodesPage
{
    private readonly CancellationTokenSource lifetime = new();
    private List<PriceTaxCode>? Codes;
    private string? Search;
    private bool Failed;

    private IEnumerable<PriceTaxCode> VisibleCodes
    {
        get
        {
            var search = Search?.Trim();
            if (string.IsNullOrEmpty(search)) return Codes!;
            return Codes!.Where(row => row.Code?.Contains(search, StringComparison.OrdinalIgnoreCase) == true
                || row.Description?.Contains(search, StringComparison.CurrentCultureIgnoreCase) == true);
        }
    }

    protected override async Task OnInitializedAsync()
    {
        var token = lifetime.Token;
        try
        {
            Codes = await Catalog.ReadTaxCodesAsync(token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception ex)
        {
            Log.LogError(ex, "Customs codes could not be loaded.");
            Failed = true;
        }
    }

    public void Dispose()
    {
        lifetime.Cancel();
        lifetime.Dispose();
    }
}
