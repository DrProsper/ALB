using ALB.AppModel.Services.Prices;
using ALB.DataModel.Localization;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.Components.Prices;

public partial class PriceSuppliersPage
{
    [Parameter] public int? SupplierId { get; set; }
    [SupplyParameterFromQuery(Name = "new")] public bool New { get; set; }

    private CancellationTokenSource load = new();
    private PriceSupplierDirectory? Directory;
    private PriceSupplierEdit? Editor;
    private MudForm? Form;
    private string? Error;
    private string? Search;
    private bool Dirty;
    private bool Busy;

    private DateTime? PriceDate
    {
        get => Editor?.Supplier.PriceDate?.ToDateTime(TimeOnly.MinValue);
        set => Editor!.Supplier.PriceDate = value.HasValue ? DateOnly.FromDateTime(value.Value) : null;
    }

    private IEnumerable<PriceSupplierRow> VisibleSuppliers
    {
        get
        {
            var search = Search?.Trim();
            if (string.IsNullOrEmpty(search)) return Directory!.Suppliers;
            return Directory!.Suppliers.Where(row => row.Code?.Contains(search, StringComparison.CurrentCultureIgnoreCase) == true
                || row.Name?.Contains(search, StringComparison.CurrentCultureIgnoreCase) == true);
        }
    }

    private static string TranslationLabel(string label, LanguageId id) =>
        $"{label} · {(Languages.List.TryGetValue(id, out var language) ? language.Name : id.ToString())}";

    // FieldChanged срабатывает сразу, поэтому быстрый щелчок по другой записи видит правку.
    private void MarkDirty() => Dirty = true;

    protected override Task OnParametersSetAsync() => ReadPageAsync();

    private async Task ReadPageAsync()
    {
        load.Cancel();
        load.Dispose();
        load = new();
        var token = load.Token;
        Directory = null;
        Editor = null;
        Error = null;
        Dirty = false;
        try
        {
            var page = await Catalog.ReadSuppliersAsync(SupplierId, New, token);
            token.ThrowIfCancellationRequested();
            Directory = page;
            Editor = page.Editor;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (PriceEditException ex)
        {
            Error = ex.Message;
        }
        catch (Exception ex)
        {
            Log.LogError(ex, "Supplier directory could not be loaded.");
            Error = PriceResources.Failed;
        }
    }

    private async Task SaveAsync()
    {
        if (!await SaveChangesAsync()) return;
        var id = Editor!.Supplier.Id;
        if (id != SupplierId) NavigationManager.NavigateTo(PriceRoutes.Supplier(id));
    }

    private async Task<bool> SaveChangesAsync()
    {
        if (Busy || Form is not { } form || Editor is not { } editor || Directory is not { } directory) return false;

        var token = load.Token;
        Busy = true;
        Error = null;
        try
        {
            await form.ValidateAsync();
            if (!form.IsValid) return false;

            var saved = await Catalog.SaveSupplierAsync(editor, token);
            var row = new PriceSupplierRow(saved.Id, saved.Code, saved.Name, saved.IsManufacturer, saved.PriceDate);
            var rows = directory.Suppliers.Where(s => s.Id != saved.Id).Append(row)
                .OrderBy(s => s.Code, StringComparer.CurrentCultureIgnoreCase).ThenBy(s => s.Id).ToList();
            // При новом ключе формы MudForm заново вычисляет состояние изменённых полей.
            Editor = editor with { Supplier = saved };
            Directory = directory with { Suppliers = rows, Editor = Editor };
            Search = null;
            Dirty = false;
            Snackbar.Add(PriceResources.Saved, Severity.Success);
            return true;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (PriceEditException ex) { Error = ex.Message; }
        catch (DbUpdateConcurrencyException) { Error = PriceResources.Conflict; }
        catch (Exception ex)
        {
            Log.LogError(ex, "Supplier could not be saved.");
            Error = PriceResources.Failed;
        }
        finally
        {
            Busy = false;
            if (!token.IsCancellationRequested) await InvokeAsync(StateHasChanged);
        }

        return false;
    }

    private async Task ResetAsync()
    {
        Dirty = false;
        if (!SupplierId.HasValue)
        {
            await InvokeAsync(StateHasChanged);
            NavigationManager.NavigateTo(PriceRoutes.Suppliers);
        }
        else await ReadPageAsync();
    }

    public void Dispose()
    {
        load.Cancel();
        load.Dispose();
    }
}
