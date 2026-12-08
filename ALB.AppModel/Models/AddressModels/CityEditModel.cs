using ALB.AppModel.Models.Base;
using ALB.AppModel.Services;
using ALB.DataModel.AddressModels;
using ALB.Resources;

namespace ALB.AppModel.Models.AddressModels;

public class CityEditModel : BaseEditModel<City>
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

    protected override async Task SaveDataAsync()
    {
        if (IsNewRecord)
        {
            Data.CountryId = defaultCountryId;
            Data.RegionId = defaultRegionId;
            Data.AuthorId = Service.AuthUser().User.UserId;
            await Db.Cities.AddAsync(Data);
        }

        Data.OwnerId = Service.AuthUser().User.UserId;
        await Db.SaveChangesAsync();
        //TODO Наладить ведение журнала операций с записями в базу

        /*await Logging.AddAsync(new LogRecord()
        {
            TableId = TableId.Clients,
            Operation = modeAdd ? LogOperation.Add : LogOperation.Edit,
            RowId = Data.Clientid,
            Description = Data.ClientName1
        });*/
    }
}
