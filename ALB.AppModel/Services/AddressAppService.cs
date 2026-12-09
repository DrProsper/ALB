using ALB.AppModel.Models.AddressModels;
using ALB.CommonLibrary;
using ALB.CommonLibrary.Extensions;
using ALB.DataModel.Data;
using ALB.DataModel.Services;
using Microsoft.AspNetCore.Components.Authorization;

using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services
{
    internal partial class AddressAppService(
        IDbContextFactory<AlbDbContext> dbContextFactory, ILangService langService, IAuthUser authUser,
        AuthenticationStateProvider authentication)
        : IAddressAppService
    {
        public async Task<ListData<CountryListModel>> GetCountryListAsync(ListOptions options)
        {
            await using var db = await dbContextFactory.CreateDbContextAsync();

            var data = (from country in db.Countries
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
                     });
            data = data.WhereLikeAny(options.SearchColumns, options.SearchString);
            if (options.HideDeleted) data = data.Where(x => x.IsDeleted == false);

            var items = await data.GetPage(options)
                .AsNoTracking()
                .ToListAsync();
            var total = await data.CountAsync();
            var result = new ListData<CountryListModel> { Items = items, TotalItems = total };
            return result;
        }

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

            var items = await data.GetPage(options)
                .AsNoTracking()
                .ToListAsync();
            var total = await data.CountAsync();
            var result = new ListData<ListItem<Guid>> { Items = items, TotalItems = total };
            return result;
        }
    }
}
