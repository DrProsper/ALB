using ALB.AppModel.Models.Base;
using ALB.AppModel.Services.Application;
using ALB.AppModel.Services.Users;
using ALB.DataModel.AddressModels;
using ALB.Resources;

namespace ALB.AppModel.Models.AddressModels;

public class RegionEditModel : BaseEditModel<Region>
{
    private readonly Guid defaultCountryId;
    private IMainService Service { get; }

    public RegionEditModel(IMainService service, Guid defaultCountryId) : base(service,
        (db, id, c) => service.AddressService().RegionAsync(db, id, true))
    {
        this.defaultCountryId = defaultCountryId;
        Service = service;
        Title = AddressResources.EnterRegionNameInAllLanguages;
    }

    protected override async Task SaveDataAsync()
    {
        var user = await Service.AuthUser().GetUserAsync()
            ?? throw new InvalidOperationException(AdminResources.UserProfileRequired);
        if (IsNewRecord)
        {
            Data.CountryId = defaultCountryId;
            Data.AuthorId = user.UserId;
            await Db.Regions.AddAsync(Data);
        }

        Data.OwnerId = user.UserId;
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
