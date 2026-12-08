using ALB.AppModel.Models.Base;
using ALB.AppModel.Services;
using ALB.DataModel.AddressModels;
using ALB.Resources;

namespace ALB.AppModel.Models.AddressModels;

public class CountryEditModel : BaseEditModel<Country>
{
    private IMainService Service { get; }

    public CountryEditModel(IMainService service) : base(service,
        (db, id, c) => service.AddressService().CountryAsync(db, id, true))
    {
        Service = service;
        Title = AddressResources.EnterCountryNameInAllLanguages;
    }

    protected override async Task SaveDataAsync()
    {
        if (IsNewRecord)
        {
            Data.AuthorId = Service.AuthUser().User.UserId;
            await Db.Countries.AddAsync(Data);
        }

        Data.OwnerId = Service.AuthUser().User.UserId;
        await Db.SaveChangesAsync();
        /*await Logging.AddAsync(new LogRecord()
        {
            TableId = TableId.Clients,
            Operation = modeAdd ? LogOperation.Add : LogOperation.Edit,
            RowId = Data.Clientid,
            Description = Data.ClientName1
        });*/
    }
}
