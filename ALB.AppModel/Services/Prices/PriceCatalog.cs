using ALB.AppModel.Models.ClientModels;
using ALB.AppModel.Services.Clients;
using ALB.AppModel.Services.Common;
using ALB.AppModel.Services.Users;
using ALB.CommonLibrary;
using ALB.DataModel.Data;
using ALB.DataModel.PriceModels;
using ALB.Resources;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;

namespace ALB.AppModel.Services.Prices;

public sealed record PriceRow(int Id, string Code, string Article, string? Description, string? Currency,
    double? Base, double? Net, double? Cip, bool Closed, int? GroupId);
public sealed record PriceItem(PriceProduct Product, string? Group, string? Supplier, string? Currency,
    string? TaxCode, string? Unit, string? Country, List<int> Weights, List<PriceProductTranslation> Translations,
    List<BundleRow> Components);
public sealed record BundleRow(int? Id, string Code, string? Description, double? Base);
public sealed record PriceCountry(Guid Id, string Name);
public sealed record PriceActivity(DateTime At, string UserName, string Operation);

public sealed partial class PriceCatalog(IDbContextFactory<AlbDbContext> factory, AuthenticationStateProvider authentication,
    IAuthUser authUser, IConfiguration configuration)
{
    internal async Task<ClaimsPrincipal> RequireUserAsync()
    {
        var user = (await authentication.GetAuthenticationStateAsync()).User;
        if (user.Identity?.IsAuthenticated != true) throw new UnauthorizedAccessException();
        return user;
    }

    public async Task<(List<PriceSupplier> Suppliers, List<PriceGroup> Groups)> ReadGroupsAsync(CancellationToken token)
    {
        await RequireUserAsync();
        await using var db = await factory.CreateDbContextAsync(token);
        var suppliers = await db.PriceSuppliers.AsNoTracking().OrderBy(x => x.Code).ToListAsync(token);
        var groups = await db.PriceGroups.AsNoTracking().OrderBy(x => x.Name).ThenBy(x => x.Id).ToListAsync(token);
        return (suppliers, groups);
    }

    public async Task<ListData<PriceRow>> SearchAsync(int? group, int? supplier, string? description,
        bool showClosed, int offset, int limit, CancellationToken token)
    {
        await RequireUserAsync();
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
        await using var db = await factory.CreateDbContextAsync(token);
        var products = db.PriceProducts.AsNoTracking().AsQueryable();
        if (group.HasValue) products = products.Where(x => x.GroupId == group);
        if (supplier.HasValue) products = products.Where(x => x.SupplierId == supplier);
        if (!showClosed) products = products.Where(x => x.IsClosed != true);
        if (!string.IsNullOrWhiteSpace(description))
        {
            var pattern = DirectorySearch.ContainsPattern(description);
            products = products.Where(x => x.IsBundle != true &&
                (EF.Functions.ILike(x.ShortDescription!, pattern, @"\") ||
                 EF.Functions.ILike(x.CurrentShortDescription!, pattern, @"\") ||
                 db.PriceProductTranslations.Any(t => t.ProductId == x.Id && EF.Functions.ILike(t.ShortDescription!, pattern, @"\"))));
        }
        var total = await products.CountAsync(token);
        var rows = await (from p in products
                          join c in db.PriceCurrencies on p.CurrencyId equals c.Id into currencies
                          from c in currencies.DefaultIfEmpty()
                          orderby p.Code, p.Id
                          select new PriceRow(p.Id, p.Code, p.Article, p.ShortDescription, c.Abbreviation,
                              p.BasePrice, p.NetPrice, p.CipPrice, p.IsClosed == true, p.GroupId))
            .Skip(offset).Take(limit).ToListAsync(token);
        return new() { Items = rows, TotalItems = total };
    }

    public async Task<int?> FindCodeAsync(string input, CancellationToken token)
    {
        await RequireUserAsync();
        await using var db = await factory.CreateDbContextAsync(token);
        var code = input.Trim();
        var query = db.PriceProducts.Where(p => p.Code == code || p.Article == code);
        var id = await query.OrderByDescending(p => p.Code == code).Select(p => (int?)p.Id).FirstOrDefaultAsync(token);
        if (id.HasValue) return id;
        var folded = code.ToUpperInvariant();
        return await db.PriceProducts.Where(p => p.Code.ToUpper() == folded).OrderBy(p => p.Id)
            .Select(p => (int?)p.Id).FirstOrDefaultAsync(token);
    }

    public async Task<PriceItem?> ReadItemAsync(int id, CancellationToken token)
    {
        await RequireUserAsync();
        await using var db = await factory.CreateDbContextAsync(token);
        var item = await db.PriceProducts.AsNoTracking().Where(p => p.Id == id).Select(p => new
        {
            Product = p,
            Group = db.PriceGroups.Where(g => g.Id == p.GroupId).Select(g => g.Name).FirstOrDefault(),
            Supplier = db.PriceSuppliers.Where(s => s.Id == p.SupplierId).Select(s => s.Code).FirstOrDefault(),
            Currency = db.PriceCurrencies.Where(c => c.Id == p.CurrencyId).Select(c => c.Abbreviation).FirstOrDefault(),
            TaxCode = db.PriceTaxCodes.Where(t => t.Id == p.TaxCodeId).Select(t => t.Code).FirstOrDefault(),
            Unit = db.PriceUnits.Where(u => u.Id == p.UnitId).Select(u => u.Name).FirstOrDefault(),
            Country = db.Countries.Where(c => c.Id == p.CountryId).Select(c => c.CountryShort).FirstOrDefault(),
        }).SingleOrDefaultAsync(token);
        if (item is null) return null;
        var components = await (from b in db.PriceBundleComponents
                                join p in db.PriceProducts on b.ChildProductId equals p.Id into matches
                                from p in matches.DefaultIfEmpty()
                                where b.BundleProductId == id orderby b.Id
                                select new BundleRow(b.ChildProductId, p.Code ?? b.LegacyChildCode, p.ShortDescription, p.BasePrice))
            .ToListAsync(token);
        var weights = await db.PriceWeights.Where(w => w.ProductId == id).OrderBy(w => w.Id).Select(w => w.Weight).ToListAsync(token);
        var translations = await db.PriceProductTranslations.AsNoTracking().Where(t => t.ProductId == id)
            .OrderBy(t => t.LanguageId).ToListAsync(token);
        return new(item.Product, item.Group, item.Supplier, item.Currency, item.TaxCode, item.Unit, item.Country, weights, translations, components);
    }

    public async Task<ListData<PriceActivity>> ReadChangesAsync(int? product, int? group, int? supplier, int offset, int limit, CancellationToken token)
    {
        if (supplier.HasValue) await RequireSupplierAccessAsync();
        else await RequireUserAsync();

        await using var db = await factory.CreateDbContextAsync(token);
        var changes = (product, group, supplier) switch
        {
            (int productId, null, null) => db.PriceChanges.Where(x => x.ProductId == productId),
            (null, int groupId, null) => db.PriceChanges.Where(x => x.GroupId == groupId),
            (null, null, int supplierId) => db.PriceChanges.Where(x => x.SupplierId == supplierId),
            _ => throw new ArgumentException("Select one Price List journal subject.")
        };
        var count = await changes.CountAsync(token);
        var rows = await (from change in changes join u in db.Users on change.ActorId equals u.UserId
                          orderby change.At descending, change.Id descending
                          select new PriceActivity(change.At, u.UserName, change.Operation)).Skip(offset).Take(limit).ToListAsync(token);
        return new() { Items = rows, TotalItems = count };
    }

    public async Task<List<PriceTaxCode>> ReadTaxCodesAsync(CancellationToken token)
    {
        await RequireUserAsync();
        await using var db = await factory.CreateDbContextAsync(token);
        return await db.PriceTaxCodes.AsNoTracking().OrderBy(x => x.Code).ThenBy(x => x.Id).ToListAsync(token);
    }

    public async Task<DirectoryFile> ExportGroupAsync(int groupId, CancellationToken token)
    {
        await RequireUserAsync();
        await using var db = await factory.CreateDbContextAsync(token);
        var name = await db.PriceGroups.Where(g => g.Id == groupId).Select(g => g.Name).SingleAsync(token);
        var rows = await db.PriceProducts.Where(p => p.GroupId == groupId).OrderBy(p => p.Code)
            .Select(p => new { p.Code, p.ShortDescription, p.BasePrice }).ToListAsync(token);
        return DirectorySpreadsheet.Create($"Price-{groupId}", [PriceResources.Code, MainResources.Description, PriceResources.Base],
            rows.Select(r => new[] { r.Code, r.ShortDescription, r.BasePrice?.ToString("R", CultureInfo.InvariantCulture) }),
            caption: name, numericColumn: 2);
    }
}
