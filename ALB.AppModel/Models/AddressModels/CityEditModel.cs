using ALB.AppModel.Models.Base;
using ALB.AppModel.Services.Application;
using ALB.AppModel.Services.Users;
using ALB.DataModel.AddressModels;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Models.AddressModels;

public class CityEditModel : BaseEditModel<City>, IAsyncDisposable
{
    private readonly Guid defaultCountryId;
    private readonly Guid defaultRegionId;
    private IMainService Service { get; }

    public CityEditModel(IMainService service, Guid defaultCountryId, Guid defaultRegionId) : base(service,
        (db, id, c) => service.AddressService().CityAsync(db, id, true))
    {
        this.defaultCountryId = defaultCountryId;
        this.defaultRegionId = defaultRegionId;
        Service = service;
        Title = AddressResources.EnterCityNameInAllLanguages;
    }

    private async Task<Guid?> GetCountryIdAsync() => IsNewRecord
        ? defaultCountryId
        : await Db.Cities.AsNoTracking().Where(city => city.Id == Data.Id)
            .Select(city => city.CountryId).SingleOrDefaultAsync();

    public async Task<string?> GetCountryNameAsync()
    {
        var country = await Service.AddressAppService().GetAddressChoiceAsync(AddressObjectType.Country, await GetCountryIdAsync());
        return country?.Name;
    }

    protected override async Task SaveDataAsync()
    {
        var user = await Service.AuthUser().GetUserAsync()
            ?? throw new InvalidOperationException(AdminResources.UserProfileRequired);
        if (await GetCountryIdAsync() is not { } countryId || countryId == Guid.Empty)
            throw new InvalidOperationException(DirectoryResources.CityCountryRequired);

        if (IsNewRecord)
        {
            if (!await Db.Countries.AnyAsync(country => country.Id == countryId && !country.IsDeleted))
                throw new InvalidOperationException(DirectoryResources.CityCountryRequired);
            if (defaultRegionId != Guid.Empty && !await Db.Regions.AnyAsync(region =>
                    region.Id == defaultRegionId && region.CountryId == countryId && !region.IsDeleted))
                throw new InvalidOperationException(DirectoryResources.AddressLinkConflict);

            Data.CountryId = countryId;
            Data.RegionId = defaultRegionId;
            Data.AuthorId = user.UserId;
            await Db.Cities.AddAsync(Data);
        }
        else
        {
            // Сохранённая связь имеет приоритет над значением из восстановленного черновика.
            var country = Db.Entry(Data).Property(city => city.CountryId);
            country.OriginalValue = countryId;
            country.CurrentValue = countryId;
            country.IsModified = false;
        }

        Data.OwnerId = user.UserId;
    }

    public ValueTask DisposeAsync() => Db.DisposeAsync();
}
