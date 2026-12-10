using ALB.AppModel.Services.Prices;
using ALB.DataModel.PriceModels;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.Components.Prices;

public partial class PriceGroupEditor
{
    [Parameter] public int? GroupId { get; set; }
    [Parameter] public int? SupplierId { get; set; }
    private PriceGroup? Group;
    private List<PriceGroup> Parents = [];
    private PriceSupplier? Supplier;
    private MudForm? Form;
    private CancellationTokenSource Load = new();
    private string? Error;
    private bool Busy;

    protected override async Task OnParametersSetAsync()
    {
        Load.Cancel(); Load.Dispose(); Load = new();
        var token = Load.Token;
        Error = null; Group = null;
        try
        {
            var (suppliers, groups) = await Catalog.ReadGroupsAsync(token);
            token.ThrowIfCancellationRequested();
            var g = GroupId.HasValue ? groups.Find(x => x.Id == GroupId) :
                new PriceGroup { SupplierId = SupplierId, Discount = 0, IcbDiscount = 0, MinimumProfit = 0, ExtraCharge = 0 };
            Supplier = suppliers.Find(s => s.Id == g?.SupplierId);
            if (g is null || Supplier is null) { Error = PriceResources.NotFound; return; }
            Parents = groups.Where(x => x.SupplierId == g.SupplierId && x.Id != g.Id).ToList();
            Group = g;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception ex) { Log.LogError(ex, "Price group load failed"); Error = PriceResources.Failed; }
    }

    private async Task SaveAsync()
    {
        if (Busy || Form is null || Group is null) return;
        Busy = true; Error = null;
        try
        {
            await Form.ValidateAsync();
            if (!Form.IsValid || GroupId.HasValue && !await MessageService.Confirm(PriceResources.GroupSaveConfirm)) return;
            var id = await Catalog.SaveGroupAsync(Group, Load.Token);
            Snackbar.Add(PriceResources.Saved, Severity.Success); NavigationManager.NavigateTo(PriceRoutes.Group(id));
        }
        catch (PriceEditException ex) { Error = ex.Message; }
        catch (DbUpdateConcurrencyException) { Error = PriceResources.Conflict; }
        catch (Exception ex) when (!Load.IsCancellationRequested) { Log.LogError(ex, "Price group save failed"); Error = PriceResources.Failed; }
        finally { Busy = false; }
    }
    public void Dispose() { Load.Cancel(); Load.Dispose(); }
}
