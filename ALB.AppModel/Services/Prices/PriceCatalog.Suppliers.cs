using System.ComponentModel.DataAnnotations;
using ALB.DataModel.Localization;
using ALB.DataModel.PriceModels;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Prices;

public sealed record PriceSupplierRow(int Id, string? Code, string? Name, bool? IsManufacturer, DateOnly? PriceDate);
public sealed record PriceSupplierEdit(PriceSupplier Supplier, IReadOnlyList<PriceSupplierTranslation> Translations);
public sealed record PriceSupplierDirectory(
    List<PriceSupplierRow> Suppliers, List<PriceCurrency> Currencies, PriceSupplierEdit? Editor);

public sealed partial class PriceCatalog
{
    private const string DefaultSupplierCurrency = "USD";
    private const float DefaultSupplierPriceCoefficient = 0;
    private const string DefaultSupplierLeadTime = "1";

    private async Task RequireSupplierAccessAsync()
    {
        if (!DirectoryRights.Allows(await RequireUserAsync(), DirectoryRights.ManagePriceSuppliers))
            throw new PriceEditException(DirectoryResources.DirectoryAccessDenied);
    }

    public async Task<PriceSupplierDirectory> ReadSuppliersAsync(int? supplierId, bool create, CancellationToken token)
    {
        await RequireSupplierAccessAsync();
        await using var db = await factory.CreateDbContextAsync(token);
        var suppliers = await db.PriceSuppliers
            .OrderBy(x => x.Code).ThenBy(x => x.Id)
            .Select(x => new PriceSupplierRow(x.Id, x.Code, x.Name, x.IsManufacturer, x.PriceDate))
            .ToListAsync(token);
        var currencies = await db.PriceCurrencies.AsNoTracking().OrderBy(x => x.Abbreviation).ToListAsync(token);
        if (!supplierId.HasValue && !create) return new(suppliers, currencies, null);

        var supplier = supplierId.HasValue
            ? await db.PriceSuppliers.AsNoTracking().SingleOrDefaultAsync(s => s.Id == supplierId, token)
                ?? throw new PriceEditException(PriceResources.NotFound)
            : new PriceSupplier
            {
                IsManufacturer = false,
                MaximumDiscount = 0,
                Taxes = 0,
                PriceCoefficient = DefaultSupplierPriceCoefficient,
                SupplyDays = DefaultSupplierLeadTime,
                CurrencyId = currencies.Find(c => c.Abbreviation == DefaultSupplierCurrency)?.Id
            };

        var translations = await db.PriceSupplierTranslations.AsNoTracking().Where(t => t.SupplierId == supplier.Id)
            .ToDictionaryAsync(t => t.LanguageId, token);
        var languages = await db.Languages.Where(l => l.LanguageId != LanguageId.English)
            .OrderBy(l => l.LanguageId).Select(l => l.LanguageId).ToListAsync(token);
        foreach (var language in languages)
            translations.TryAdd(language, new() { SupplierId = supplier.Id, LanguageId = language });

        return new(suppliers, currencies, new(supplier, translations.Values.OrderBy(t => t.LanguageId).ToList()));
    }

    public async Task<PriceSupplier> SaveSupplierAsync(PriceSupplierEdit editor, CancellationToken token)
    {
        await RequireSupplierAccessAsync();
        var actor = await RequireActorAsync();
        var input = editor.Supplier;
        if (string.IsNullOrWhiteSpace(input.Code))
            throw new PriceEditException(PriceResources.SupplierCodeRequired);

        if (!Validator.TryValidateObject(input, new ValidationContext(input), null, validateAllProperties: true) ||
            !float.IsFinite(input.PriceCoefficient) ||
            (input.MaximumDiscount is float discount && !float.IsFinite(discount)) ||
            editor.Translations.Any(t => !Validator.TryValidateObject(t, new ValidationContext(t), null, validateAllProperties: true)))
            throw new PriceEditException(PriceResources.Invalid);

        await using var db = await factory.CreateDbContextAsync(token);
        await using var transaction = await db.Database.BeginTransactionAsync(token);
        await LockWritesAsync(db, token);

        if (input.CurrencyId.HasValue && !await db.PriceCurrencies.AnyAsync(c => c.Id == input.CurrencyId, token))
            throw new PriceEditException(PriceResources.Invalid);

        var added = input.Id == 0;
        var supplier = added ? new PriceSupplier { Taxes = 0 } :
            await db.PriceSuppliers.SingleOrDefaultAsync(s => s.Id == input.Id, token)
            ?? throw new PriceEditException(PriceResources.NotFound);
        if (!added && supplier.Xmin != input.Xmin)
            throw new PriceEditException(PriceResources.Conflict);

        if (added || supplier.CurrencyId != input.CurrencyId)
            supplier.LegacyCurrencyId = input.CurrencyId;

        supplier.Code = input.Code.Trim();
        supplier.Name = input.Name;
        supplier.Address = input.Address;
        supplier.Phones = input.Phones;
        supplier.Faxes = input.Faxes;
        supplier.Email = input.Email;
        supplier.Contact = input.Contact;
        supplier.ContactEmail = input.ContactEmail;
        supplier.MaximumDiscount = input.MaximumDiscount;
        supplier.SupplyTerms = input.SupplyTerms;
        supplier.SupplyDays = input.SupplyDays;
        supplier.PaymentTerms = input.PaymentTerms;
        supplier.PriceCoefficient = input.PriceCoefficient;
        supplier.PriceDate = input.PriceDate;
        supplier.IsManufacturer = input.IsManufacturer;
        supplier.CurrencyId = input.CurrencyId;
        supplier.Website = input.Website;
        supplier.Notes = input.Notes;

        if (added)
        {
            db.PriceSuppliers.Add(supplier);
            await db.SaveChangesAsync(token);
        }
        else
        {
            // Правка только перевода также меняет версию карточки, которую проверяют другие редакторы.
            db.Entry(supplier).Property(s => s.Code).IsModified = true;
        }

        var translations = await db.PriceSupplierTranslations.Where(t => t.SupplierId == supplier.Id)
            .ToDictionaryAsync(t => t.LanguageId, token);
        foreach (var inputTranslation in editor.Translations)
        {
            if (!translations.TryGetValue(inputTranslation.LanguageId, out var translation))
            {
                if (string.IsNullOrEmpty(inputTranslation.Name) && string.IsNullOrEmpty(inputTranslation.Address)) continue;
                translation = new() { SupplierId = supplier.Id, LanguageId = inputTranslation.LanguageId };
                db.PriceSupplierTranslations.Add(translation);
            }

            translation.Name = inputTranslation.Name;
            translation.Address = inputTranslation.Address;
        }

        Audit(db, actor, added ? AddOperation : EditOperation, supplier: supplier.Id);
        await db.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
        return supplier;
    }
}
