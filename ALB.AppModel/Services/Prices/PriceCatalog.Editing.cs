using ALB.DataModel.Data;
using ALB.DataModel.Localization;
using ALB.DataModel.PriceModels;
using ALB.DataModel.Users;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ALB.AppModel.Services.Prices;

public sealed class PriceEditException(string message) : InvalidOperationException(message);

public sealed class ProductEdit
{
    public int? CopyFromProductId { get; set; }
    public PriceProduct Product { get; set; } = new() { Code = "", Article = "" };
    public List<PriceProductTranslation> Translations { get; set; } = [];
    public List<BundleRow> Components { get; set; } = [];
    public int? Weight { get; set; }
}

public readonly record struct ManualPrice(double Net, double Cip)
{
    public static ManualPrice Calculate(double? basis, float? discount, float? markup)
    {
        var amount = basis ?? 0;
        if (amount < 0) return new(amount, amount);
        return new(Round2(amount * (1 - (discount ?? 0) / 100d)), Round2(amount * (1 + (markup ?? 0) / 100d)));
    }

    // В VBA Round2 сравнивает сотые после приведения к Currency (четыре знака).
    private static double Round2(double value) => Math.Floor(Math.Round(value * 100, 4) + 0.5) / 100;
}

public sealed partial class PriceCatalog
{
    private const int Percent = 100;
    private const int ArticlePart = 10000;
    public const string ManualDutyCode = "XXX XXX XXX";
    private const string AddOperation = "Add", EditOperation = "Edit", CheckOperation = "Chek", UnlockOperation = "Blck";

    private async Task<User> RequireActorAsync()
    {
        await RequireUserAsync();
        return await authUser.GetUserAsync() is { Active: true } user
            ? user : throw new PriceEditException(AdminResources.UserProfileRequired);
    }

    // Групповой пересчёт, ручная правка и запись состава должны видеть одну версию каталога.
    internal static Task LockWritesAsync(AlbDbContext db, CancellationToken token) =>
        db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(hashtext('alb_price_list_import'), hashtext(current_database()))", token);

    private static void Audit(AlbDbContext db, User actor, string operation, int? product = null, int? group = null, int? supplier = null) =>
        db.PriceChanges.Add(new()
        {
            ActorId = actor.UserId, At = DateTime.UtcNow, Operation = operation,
            ProductId = product, GroupId = group, SupplierId = supplier
        });

    public async Task<(List<PriceCurrency> Currencies, List<PriceTaxCode> Taxes, List<PriceUnit> Units, bool Check, bool Admin)> ReadEditorOptionsAsync(CancellationToken token)
    {
        var user = await RequireUserAsync();
        await using var db = await factory.CreateDbContextAsync(token);
        return (await db.PriceCurrencies.AsNoTracking().OrderBy(x => x.Abbreviation).ToListAsync(token),
            await db.PriceTaxCodes.AsNoTracking().OrderBy(x => x.Code).ToListAsync(token),
            await db.PriceUnits.AsNoTracking().OrderBy(x => x.Name).ToListAsync(token),
            DirectoryRights.Allows(user, DirectoryRights.CheckPrice), DirectoryRights.IsSuperuser(user));
    }

    private static bool ValidPercent(float? n) => n is >= 0 and < Percent;
    public async Task<PriceGroup> SaveGroupAsync(PriceGroup input, CancellationToken token)
    {
        var actor = await RequireActorAsync();
        if (input.SupplierId is not > 0 || string.IsNullOrWhiteSpace(input.Name) || input.Name.Length > PriceFieldLengths.GroupName ||
            input.ProductLine?.Length > PriceFieldLengths.ProductLine ||
            input.ExtraCharge is { } markup && !float.IsFinite(markup) ||
            !ValidPercent(input.Discount) || !ValidPercent(input.IcbDiscount) || !ValidPercent(input.MinimumProfit))
            throw new PriceEditException(PriceResources.Invalid);
        await using var db = await factory.CreateDbContextAsync(token);
        await using var tx = await db.Database.BeginTransactionAsync(token);
        await LockWritesAsync(db, token);
        if (!await db.PriceSuppliers.AnyAsync(s => s.Id == input.SupplierId, token))
            throw new PriceEditException(PriceResources.Invalid);
        var name = input.Name.Trim();
        if (await db.PriceGroups.AnyAsync(g => g.SupplierId == input.SupplierId && g.Name == name && g.Id != input.Id, token))
            throw new PriceEditException(PriceResources.Duplicate);
        var added = input.Id == 0;
        var g = added ? new PriceGroup() : await db.PriceGroups.SingleOrDefaultAsync(g => g.Id == input.Id, token)
            ?? throw new PriceEditException(PriceResources.NotFound);
        if (!added && g.Xmin != input.Xmin) throw new PriceEditException(PriceResources.Conflict);
        if (!added && g.SupplierId != input.SupplierId) throw new PriceEditException(PriceResources.Invalid);
        if (added) db.Add(g);
        if (input.ParentId != g.ParentId)
        {
            var parents = await db.PriceGroups.Where(x => x.SupplierId == input.SupplierId)
                .ToDictionaryAsync(x => x.Id, x => x.ParentId, token);
            var seen = new HashSet<int> { g.Id };
            for (var id = input.ParentId; id.HasValue; id = parents[id.Value])
                if (!parents.ContainsKey(id.Value) || !seen.Add(id.Value)) throw new PriceEditException(PriceResources.Invalid);
            g.ParentId = input.ParentId;
            g.LegacyParentId = input.ParentId ?? 0;
        }
        g.Name = name;
        g.SupplierId = input.SupplierId;
        g.ProductLine = input.ProductLine;
        g.Discount = input.Discount;
        g.IcbDiscount = input.IcbDiscount;
        g.MinimumProfit = input.MinimumProfit;
        g.ExtraCharge = input.ExtraCharge;
        g.IsBundleGroup = input.IsBundleGroup;
        g.IsConsumable = input.IsConsumable;
        g.SpecialRules = input.SpecialRules;
        await db.SaveChangesAsync(token);
        if (!added) await RepriceGroupAsync(db, g, token);
        Audit(db, actor, added ? AddOperation : EditOperation, group: g.Id);
        await db.SaveChangesAsync(token);
        await tx.CommitAsync(token);
        return g;
    }

    internal static async Task RepriceGroupAsync(AlbDbContext db, PriceGroup g, CancellationToken token)
    {
        // Как в триггере ALBASE, NET при собственной скидке использует значение до UPDATE.
        await db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE "PriceProducts" SET
              "MinimumProfit"=CASE WHEN "BasePrice">0 THEN {g.MinimumProfit} ELSE "MinimumProfit" END,
              "NetPrice"=CASE WHEN "InheritDiscount" THEN round(("BasePrice"*(1-{g.Discount}::real/100))::numeric,2)
                              WHEN NOT "InheritDiscount" THEN round(("BasePrice"*(1-"Discount"/100))::numeric,2) ELSE "NetPrice" END,
              "Discount"=CASE WHEN "InheritDiscount" IS NOT NULL THEN {g.Discount} ELSE "Discount" END,
              "IcbDiscount"=CASE WHEN "InheritIcbDiscount" THEN {g.IcbDiscount} ELSE "IcbDiscount" END,
              "CipPrice"=CASE WHEN "BasePrice">0 AND "InheritExtraCharge" THEN round("BasePrice"*(1+{g.ExtraCharge}::real/100))
                              WHEN "BasePrice">0 AND NOT "InheritExtraCharge" THEN round("BasePrice"*(1+"ExtraCharge"/100)) ELSE "CipPrice" END,
              "ExtraCharge"=CASE WHEN "BasePrice">0 AND "InheritExtraCharge" THEN {g.ExtraCharge} ELSE "ExtraCharge" END
            WHERE "GroupId"={g.Id}
            """, token);
        await RepriceBundlesAsync(db, null, g.Id, token);
    }

    private static Task RepriceBundlesAsync(AlbDbContext db, int? product, int? group, CancellationToken token) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE "PriceProducts" p SET ("BasePrice","NetPrice","CipPrice","SpecialPrice") =
                (SELECT sum(c."BasePrice"),sum(c."NetPrice"),sum(c."CipPrice"),sum(c."SpecialPrice")
                 FROM "PriceBundleComponents" b JOIN "PriceProducts" c ON c."Id"=b."ChildProductId" WHERE b."BundleProductId"=p."Id")
            WHERE p."IsBundle" AND (p."Id"={product}::int OR EXISTS (
                 SELECT FROM "PriceBundleComponents" b JOIN "PriceProducts" c ON c."Id"=b."ChildProductId"
                 WHERE b."BundleProductId"=p."Id" AND (c."Id"={product}::int OR c."GroupId"={group}::int)))
            """, token);

    public async Task<int> SaveProductAsync(ProductEdit edit, CancellationToken token)
    {
        var actor = await RequireActorAsync();
        var principal = await RequireUserAsync();
        var canCheck = DirectoryRights.Allows(principal, DirectoryRights.CheckPrice);
        var input = edit.Product;
        var code = input.Code.Trim();
        if (code.Length > PriceFieldLengths.ProductCode || input.GroupId is null ||
            code.Any(char.IsControl) || edit.Weight < 0 ||
            new[] { input.Discount, input.ExtraCharge, input.IcbDiscount, input.DutyPercent }.Any(v => v.HasValue && !float.IsFinite(v.Value)) ||
            edit.Translations.Select(t => t.ShortDescription).Append(input.ShortDescription).Append(input.CurrentShortDescription)
                .Any(s => s?.Length > PriceFieldLengths.ShortDescription) ||
            new[] { input.BasePrice, input.SpecialPrice }.Any(v => v.HasValue && !double.IsFinite(v.Value)))
            throw new PriceEditException(PriceResources.Invalid);
        await using var db = await factory.CreateDbContextAsync(token);
        await using var tx = await db.Database.BeginTransactionAsync(token);
        await LockWritesAsync(db, token);
        var group = await db.PriceGroups.SingleAsync(x => x.Id == input.GroupId, token);
        var added = input.Id == 0;
        var source = added && edit.CopyFromProductId is int sourceId
            ? await db.PriceProducts.AsNoTracking().SingleAsync(x => x.Id == sourceId, token)
            : null;
        if (code.Length == 0 && added && (source?.IsBundle ?? group.IsBundleGroup) == true)
            code = await NextBundleCodeAsync(db, token);
        if (code.Length == 0) throw new PriceEditException(PriceResources.Invalid);
        var p = added ? new PriceProduct { Code = code, Article = "", OriginalCode = source?.OriginalCode ?? code,
            IsImport = source?.IsImport ?? input.IsImport, IsBundle = source?.IsBundle ?? group.IsBundleGroup == true,
            NeedsCheck = false, IsBlocked = false, MinimumProfit = group.MinimumProfit,
            LegacyTaxCodeId = source?.LegacyTaxCodeId, LegacyCountryId = source?.LegacyCountryId ?? 0 }
            : await db.PriceProducts.SingleAsync(x => x.Id == input.Id, token);
        if (!added && p.Xmin != input.Xmin) throw new PriceEditException(PriceResources.Conflict);
        if (!added && p.Code != code && !DirectoryRights.IsSuperuser(principal))
            throw new PriceEditException(DirectoryResources.DirectoryAccessDenied);
        // У некоторых исторических товаров поставщик отличается от владельца группы.
        // Правка существующей карточки сохраняет эту связь, смена группы проверяет владельца.
        if (!added && p.GroupId != group.Id && group.SupplierId != p.SupplierId) throw new PriceEditException(PriceResources.Invalid);
        if (await db.PriceProducts.AnyAsync(x => x.Code == code && x.Id != p.Id, token))
            throw new PriceEditException(PriceResources.Duplicate);
        if (added)
        {
            // Резервируем тот же ключ identity, который использует обычная вставка в PostgreSQL.
            p.Id = await db.Database.SqlQueryRaw<int>("""SELECT nextval(pg_get_serial_sequence('public."PriceProducts"','Id'))::int AS "Value" """).SingleAsync(token);
            p.Article = FormattableString.Invariant($"{p.Id % ArticlePart:0000}.{p.Id / ArticlePart:0000}");
            db.Add(p);
        }
        var translations = await db.PriceProductTranslations.Where(x => x.ProductId == p.Id).ToListAsync(token);
        var protectedEdit = p.ShortDescription != input.ShortDescription || p.CurrentShortDescription != input.CurrentShortDescription || p.DutyPercent != input.DutyPercent
            || p.TaxCodeId != input.TaxCodeId || edit.Translations.Any(t =>
                translations.Find(x => x.LanguageId == t.LanguageId)?.ShortDescription != t.ShortDescription);
        if (protectedEdit && p.IsImport == true && p.IsBlocked == true && !canCheck)
            throw new PriceEditException(DirectoryResources.DirectoryAccessDenied);
        if (p.IsImport == true && input.TaxCodeId is int taxId &&
            (input.TaxCodeId != (source ?? p).TaxCodeId || input.DutyPercent != (source ?? p).DutyPercent))
        {
            var tax = await db.PriceTaxCodes.SingleAsync(t => t.Id == taxId, token);
            if (tax.Code != ManualDutyCode) input.DutyPercent = tax.DutyPercent;
        }
        var priceChanged = added || p.BasePrice != input.BasePrice || p.SpecialPrice != input.SpecialPrice ||
            p.Discount != input.Discount || p.ExtraCharge != input.ExtraCharge || p.IcbDiscount != input.IcbDiscount ||
            p.IsClosed != input.IsClosed || p.GroupId != input.GroupId;
        if (p.BasePrice != input.BasePrice) p.BasePriceEditorId = actor.UserIdOld;
        if (p.SpecialPrice != input.SpecialPrice) p.SpecialPriceEditorId = actor.UserIdOld;
        if (p.Discount != input.Discount) p.DiscountEditorId = actor.UserIdOld;
        if (p.ExtraCharge != input.ExtraCharge) p.ExtraChargeEditorId = actor.UserIdOld;
        if (p.ShortDescription != input.ShortDescription) p.ShortDescriptionEditorId = actor.UserIdOld;
        if (p.CurrentShortDescription != input.CurrentShortDescription) p.CurrentDescriptionEditorId = actor.UserIdOld;
        if (p.IcbDiscount != input.IcbDiscount) p.IcbDiscountEditorId = actor.UserIdOld;
        if (p.CurrencyId != input.CurrencyId) p.CurrencyEditorId = actor.UserIdOld;
        if (p.IsClosed != input.IsClosed) p.ClosedEditorId = actor.UserIdOld;
        if (p.DutyPercent != input.DutyPercent) p.DutyEditorId = actor.UserIdOld;
        if (p.TaxCodeId != input.TaxCodeId) { p.LegacyTaxCodeId = input.TaxCodeId; p.TaxCodeEditorId = actor.UserIdOld; }
        if (priceChanged && !added)
        {
            if (p.BasePrice is not (null or 0)) p.PreviousBasePrice = p.BasePrice;
            p.PreviousPriceDate = p.PriceDate;
        }
        if (added) p.SupplierId = group.SupplierId;
        if (added || p.GroupId != group.Id) { p.ProductLine = group.ProductLine; p.MinimumProfit = group.MinimumProfit; }
        p.Code = code;
        p.GroupId = group.Id;
        p.CurrencyId = input.CurrencyId;
        p.ShortDescription = input.ShortDescription;
        p.LongDescription = input.LongDescription;
        p.CurrentShortDescription = input.CurrentShortDescription;
        p.CurrentLongDescription = input.CurrentLongDescription;
        p.UseCurrentDescription = input.UseCurrentDescription;
        p.Details = input.Details;
        if (p.CountryId != input.CountryId || added && source is null)
            p.LegacyCountryId = await db.Countries.Where(c => c.Id == input.CountryId).Select(c => c.CountryIdOld).FirstOrDefaultAsync(token) ?? 0;
        p.CountryId = input.CountryId;
        p.UnitId = input.UnitId;
        p.TaxCodeId = input.TaxCodeId;
        p.DutyPercent = input.DutyPercent;
        p.IsClosed = input.IsClosed;
        p.IsService = input.IsService;
        p.PriceOnCall = input.PriceOnCall;
        p.BasePrice = input.BasePrice;
        p.SpecialPrice = input.SpecialPrice;
        p.InheritDiscount = input.InheritDiscount;
        p.InheritExtraCharge = input.InheritExtraCharge;
        p.InheritIcbDiscount = input.InheritIcbDiscount;
        p.Discount = input.Discount;
        p.IcbDiscount = input.IcbDiscount;
        p.ExtraCharge = input.ExtraCharge;
        if (priceChanged && p.IsBundle != true)
        {
            p.PriceDate = DateOnly.FromDateTime(DateTime.Today);
            var price = ManualPrice.Calculate(p.BasePrice, p.Discount, p.ExtraCharge);
            p.NetPrice = price.Net;
            p.CipPrice = price.Cip;
            if (p.BasePrice < 0)
            {
                p.Discount = p.ExtraCharge = p.MinimumProfit = 0;
                p.InheritDiscount = p.InheritExtraCharge = false;
            }
        }
        foreach (var t in edit.Translations)
        {
            var stored = translations.Find(x => x.LanguageId == t.LanguageId);
            if (stored is null && t.ShortDescription is null && t.LongDescription is null) continue;
            if (stored is null)
            {
                stored = new() { ProductId = p.Id, LanguageId = t.LanguageId };
                db.Add(stored);
            }
            if (stored.ShortDescription != t.ShortDescription) stored.ShortDescriptionEditorId = actor.UserIdOld;
            stored.ShortDescription = t.ShortDescription;
            stored.LongDescription = t.LongDescription;
        }
        if (p.IsImport == true && protectedEdit && !canCheck)
        {
            p.NeedsCheck = true;
            var broker = await db.PriceBrokerAssignments.Where(b => b.SupplierId == p.SupplierId || b.SupplierId == null)
                .OrderByDescending(b => b.SupplierId != null).ThenBy(b => b.Id).Select(b => b.UserId).FirstOrDefaultAsync(token);
            if (broker.HasValue && broker != actor.UserId) db.PriceReviewAlarms.Add(new() { ProductId = p.Id,
                RaisedOn = DateOnly.FromDateTime(DateTime.Today), RecipientId = broker });
        }
        var weight = await db.PriceWeights.Where(w => w.ProductId == p.Id).OrderBy(w => w.Id).FirstOrDefaultAsync(token);
        var newWeight = edit.Weight.GetValueOrDefault();
        if (newWeight != (weight?.Weight ?? 0))
        {
            if (weight is null) db.PriceWeights.Add(new() { ProductId = p.Id, LegacyProductCode = p.Code, Weight = newWeight });
            else weight.Weight = newWeight;
        }
        if (p.IsBundle == true) await SetComponentsAsync(db, p, edit.Components, token);
        Audit(db, actor, added ? AddOperation : EditOperation, product: p.Id);
        // Правка только перевода или состава тоже меняет версию карточки.
        if (!added) db.Entry(p).Property(x => x.Code).IsModified = true;
        await db.SaveChangesAsync(token);
        if (p.IsBundle == true || priceChanged) await RepriceBundlesAsync(db, p.Id, null, token);
        await tx.CommitAsync(token);
        return p.Id;
    }

    private static async Task SetComponentsAsync(AlbDbContext db, PriceProduct parent, List<BundleRow> rows, CancellationToken token)
    {
        var existing = await db.PriceBundleComponents.Where(x => x.BundleProductId == parent.Id).OrderBy(x => x.Id).ToListAsync(token);
        foreach (var row in rows)
        {
            var old = existing.Find(b => b.ChildProductId == row.Id && (row.Id.HasValue || b.LegacyChildCode == row.Code));
            if (old is not null) { existing.Remove(old); continue; }
            if (!row.Id.HasValue || row.Id == parent.Id) throw new PriceEditException(PriceResources.Invalid);
            var child = await db.PriceProducts.SingleAsync(p => p.Id == row.Id, token);
            if (child.IsBundle == true) throw new PriceEditException(PriceResources.Invalid);
            db.PriceBundleComponents.Add(new() { BundleProductId = parent.Id, ChildProductId = child.Id, LegacyChildCode = child.Code });
        }
        db.RemoveRange(existing);
    }

    private async Task<string> NextBundleCodeAsync(AlbDbContext db, CancellationToken token)
    {
        var prefix = (configuration["PriceList:BundlePrefix"] ?? "MX-B") + "--";
        var codes = await db.PriceProducts.Where(p => p.Code.StartsWith(prefix)).Select(p => p.Code).ToListAsync(token);
        var next = codes.Select(c => int.TryParse(c.AsSpan(prefix.Length), out var n) ? n : 0).DefaultIfEmpty().Max() + 1;
        return FormattableString.Invariant($"{prefix}{next:000}");
    }

    public async Task<List<PriceCountry>> CountriesAsync(CancellationToken token)
    {
        await RequireUserAsync();
        await using var db = await factory.CreateDbContextAsync(token);
        return await db.Countries.OrderBy(c => c.CountryShort).Select(c => new PriceCountry(c.Id,c.CountryShort)).ToListAsync(token);
    }

    public async Task ReviewAsync(int id, uint version, bool unlock, CancellationToken token)
    {
        var actor = await RequireActorAsync();
        if (!DirectoryRights.Allows(await RequireUserAsync(), DirectoryRights.CheckPrice))
            throw new PriceEditException(DirectoryResources.DirectoryAccessDenied);
        await using var db = await factory.CreateDbContextAsync(token);
        await using var tx = await db.Database.BeginTransactionAsync(token);
        await LockWritesAsync(db, token);
        var p = await db.PriceProducts.SingleAsync(x => x.Id == id, token);
        if (p.Xmin != version) throw new PriceEditException(PriceResources.Conflict);
        if (unlock ? p.IsBlocked != true : p.NeedsCheck != true) throw new PriceEditException(PriceResources.Invalid);
        p.IsBlocked = !unlock;
        if (!unlock)
        {
            p.NeedsCheck = false;
            await db.PriceReviewAlarms.Where(a => a.ProductId == id).ExecuteDeleteAsync(token);
        }
        Audit(db, actor, unlock ? UnlockOperation : CheckOperation, product: p.Id);
        await db.SaveChangesAsync(token); await tx.CommitAsync(token);
    }
}
