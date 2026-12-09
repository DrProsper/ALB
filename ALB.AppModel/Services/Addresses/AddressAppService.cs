using ALB.AppModel.Models.AddressModels;
using ALB.AppModel.Services.Users;
using ALB.CommonLibrary;
using ALB.CommonLibrary.Extensions;
using ALB.DataModel.Data;
using ALB.DataModel.Services;
using Microsoft.AspNetCore.Components.Authorization;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ALB.AppModel.Services.Addresses
{
    internal partial class AddressAppService(
        IDbContextFactory<AlbDbContext> dbContextFactory, ILangService langService, IAuthUser authUser,
        AuthenticationStateProvider authentication, IConfiguration configuration)
        : IAddressAppService
    {
        private const string DefaultCountrySetting = "AddressCatalog:DefaultCountryCode";
        private const string DefaultCountryCode = "UA";
        private readonly string defaultCountryCode = (configuration[DefaultCountrySetting] ?? DefaultCountryCode)
            .Trim().ToUpperInvariant();

        public async Task<CountryListModel?> GetDefaultCountryAsync(CancellationToken cancellationToken = default)
        {
            if (defaultCountryCode.Length == 0) return null;

            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
            return await CountryRows(db).Where(country => !country.IsDeleted && country.ShortName == defaultCountryCode)
                .OrderBy(country => country.Name).ThenBy(country => country.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<ListData<CountryListModel>> GetCountryListAsync(ListOptions options,
            CancellationToken cancellationToken = default)
        {
            await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
            var data = CountryRows(db).WhereLikeAny(options.SearchColumns, options.SearchString);
            if (options.HideDeleted) data = data.Where(country => !country.IsDeleted);

            // Приоритет применяется до выбора диапазона, чтобы страна занимала одну позицию во всём списке.
            var ordered = data.OrderByDescending(country =>
                defaultCountryCode != "" && !country.IsDeleted && country.ShortName == defaultCountryCode);
            ordered = (options.SortColumn, options.SortDirection) switch
            {
                (string column, SortDirect.Ascending) => ordered.ThenBy(country => EF.Property<object>(country, column)),
                (string column, SortDirect.Descending) => ordered.ThenByDescending(country => EF.Property<object>(country, column)),
                _ => ordered.ThenBy(country => country.Name)
            };
            var items = await ordered.ThenBy(country => country.Id).GetPage(options.Pager).ToListAsync(cancellationToken);
            var total = await data.CountAsync(cancellationToken);
            return new ListData<CountryListModel> { Items = items, TotalItems = total };
        }

        private IQueryable<CountryListModel> CountryRows(AlbDbContext db) =>
            from country in db.Countries.AsNoTracking()
            from name in country.Names
            where name.LanguageId == langService.CurrentLanguageId
            select new CountryListModel
            {
                Id = country.Id,
                Name = name.Name,
                ShortName = country.CountryShort,
                PhoneCode = country.PhoneCode,
                Flag = country.Flag,
                IsDeleted = country.IsDeleted
            };

        public async Task<ListData<ListItem<Guid>>> GetRegionsListAsync(Guid? countryId, ListOptions options)
        {
            await using var db = await dbContextFactory.CreateDbContextAsync();

            var data = from region in db.Regions
                       from name in region.Names
                       where countryId == null || region.CountryId == countryId
                       where name.LanguageId == langService.CurrentLanguageId &&
                             (!options.HideDeleted || !region.IsDeleted)
                       select new ListItem<Guid>
                       {

                           Id = region.Id,
                           String = name.Name
                       };

            data = data.WhereLikeAny(options.SearchColumns, options.SearchString);

            var items = await data.OrderBy(region => region.String).GetPage(options, region => region.Id)
                .AsNoTracking()
                .ToListAsync();
            var total = await data.CountAsync();
            var result = new ListData<ListItem<Guid>> { Items = items, TotalItems = total };
            return result;
        }
    }
}
