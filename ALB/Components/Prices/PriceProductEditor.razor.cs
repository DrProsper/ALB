using ALB.AppModel.Services.Prices;
using ALB.DataModel.Localization;
using ALB.DataModel.PriceModels;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.Components.Prices;

public partial class PriceProductEditor
{
    [Parameter] public int? ProductId { get; set; }
    [Parameter] public int? CopyId { get; set; }
    [Parameter] public int? GroupId { get; set; }
    [Inject] private IConfiguration Configuration { get; set; } = null!;
    private int AgilentId => Configuration.GetValue("PriceList:AgilentId", 6);
    private ProductEdit? Edit;
    private List<PriceGroup> Groups = [];
    private List<PriceCurrency> Currencies = [];
    private List<PriceUnit> Units = [];
    private List<PriceTaxCode> Taxes = [];
    private List<PriceCountry> Countries = [];
    private MudForm? Form;
    private CancellationTokenSource Load = new();
    private string? Error, ChildCode;
    private bool CanCheck, Admin, Busy;
    private bool Locked => Edit?.Product is { IsImport: true, IsBlocked: true } && !CanCheck;
    private PriceGroup? Group => Groups.Find(x => x.Id == Edit?.Product.GroupId);
    private ManualPrice Preview => ManualPrice.Calculate(Edit?.Product.BasePrice, Edit?.Product.Discount, Edit?.Product.ExtraCharge);
    private string Back => (ProductId ?? CopyId) is int id ? PriceRoutes.Product(id) : GroupId.HasValue ? PriceRoutes.Group(GroupId.Value) : PriceRoutes.List;
    private static string LangName(LanguageId id) => Languages.List.TryGetValue(id, out var language) ? language.Name : id.ToString();

    protected override async Task OnParametersSetAsync()
    {
        Load.Cancel(); Load.Dispose(); Load = new();
        var token = Load.Token;
        Edit = null; Error = null;
        try
        {
            var (suppliers, groups) = await Catalog.ReadGroupsAsync(token);
            Groups = groups;
            (Currencies, Taxes, Units, CanCheck, Admin) = await Catalog.ReadEditorOptionsAsync(token);
            Countries = await Catalog.CountriesAsync(token);
            ProductEdit e;
            if ((ProductId ?? CopyId) is int id)
            {
                var item = await Catalog.ReadItemAsync(id, token);
                if (item is null) { Error = PriceResources.NotFound; return; }
                e = new() { Product = item.Product, CopyFromProductId = CopyId, Translations = item.Translations, Components = item.Components,
                    Weight = item.Weights.Count == 0 ? null : item.Weights[0] };
                if (CopyId.HasValue) { e.Product.Id = 0; e.Product.Code = ""; e.Product.IsBlocked = false; e.Product.NeedsCheck = false; }
            }
            else
            {
                var group = groups.Find(x => x.Id == GroupId);
                if (group is null) { Error = PriceResources.NotFound; return; }
                var supplier = suppliers.Find(s => s.Id == group.SupplierId);
                e = new() { Product = new() { Id = 0, Code = "", Article = "", GroupId = group.Id,
                    ProductLine = group.ProductLine, SupplierId = group.SupplierId, CurrencyId = supplier?.CurrencyId,
                    IsBundle = group.IsBundleGroup == true, IsImport = supplier?.IsManufacturer, IsClosed = false, BasePrice = 0,
                    InheritDiscount = true, InheritIcbDiscount = true, InheritExtraCharge = true, UseCurrentDescription = true,
                    Discount = group.Discount, IcbDiscount = group.IcbDiscount, ExtraCharge = group.ExtraCharge } };
            }
            foreach (var lang in new[] { LanguageId.Russian, LanguageId.Ukrain })
                if (!e.Translations.Any(t => t.LanguageId == lang)) e.Translations.Add(new() { LanguageId = lang });
            token.ThrowIfCancellationRequested(); Edit = e;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception ex) { Fail(ex); }
    }

    private void ChangeTax(int? id)
    {
        var p = Edit!.Product; p.TaxCodeId = id;
        if (Taxes.Find(x => x.Id == id) is { } tax) p.DutyPercent = tax.DutyPercent;
    }

    private void ChangeGroup(int? id)
    {
        if (Groups.Find(x => x.Id == id) is not { } group) return;
        var p = Edit!.Product; p.GroupId = id; p.ProductLine = group.ProductLine;
        p.Discount = group.Discount; p.IcbDiscount = group.IcbDiscount; p.ExtraCharge = group.ExtraCharge;
    }

    private async Task AddPartAsync()
    {
        if (string.IsNullOrWhiteSpace(ChildCode) || Busy) return;
        Busy = true; Error = null;
        try
        {
            var id = await Catalog.FindCodeAsync(ChildCode, Load.Token);
            var child = id.HasValue ? await Catalog.ReadItemAsync(id.Value, Load.Token) : null;
            if (child is null || child.Product.IsBundle == true) { Error = PriceResources.NotFound; return; }
            Edit!.Components.Add(new(child.Product.Id, child.Product.Code, child.Product.ShortDescription, child.Product.BasePrice));
            ChildCode = null;
        }
        catch (Exception ex) when (!Load.IsCancellationRequested) { Fail(ex); }
        finally { Busy = false; }
    }

    private async Task SaveAsync()
    {
        if (Busy || Form is null || Edit is null) return;
        Busy = true; Error = null;
        try
        {
            await Form.ValidateAsync();
            if (!Form.IsValid) return;
            var id = await Catalog.SaveProductAsync(Edit, Load.Token);
            Snackbar.Add(PriceResources.Saved, Severity.Success); NavigationManager.NavigateTo(PriceRoutes.Product(id));
        }
        catch (PriceEditException ex) { Error = ex.Message; }
        catch (DbUpdateConcurrencyException) { Error = PriceResources.Conflict; }
        catch (Exception ex) when (!Load.IsCancellationRequested) { Fail(ex); }
        finally { Busy = false; }
    }

    private void Fail(Exception ex) { Log.LogError(ex, "Price product edit failed"); Error = PriceResources.Failed; }
    public void Dispose() { Load.Cancel(); Load.Dispose(); }
}
