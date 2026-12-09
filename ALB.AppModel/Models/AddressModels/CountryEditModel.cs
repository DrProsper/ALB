using ALB.AppModel.Models.Base;
using ALB.AppModel.Services.Application;
using ALB.AppModel.Services.Users;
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
        var user = await Service.AuthUser().GetUserAsync()
            ?? throw new InvalidOperationException(AdminResources.UserProfileRequired);
        if (IsNewRecord)
        {
            Data.AuthorId = user.UserId;
            await Db.Countries.AddAsync(Data);
        }

        Data.OwnerId = user.UserId;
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
