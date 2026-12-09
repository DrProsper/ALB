using ALB.DataModel;

namespace ALB.AppModel.Services.Application;

internal interface IAppSettingsService
{
    Task<string> Get(AppSettingType appSettingType, string name);

    Task<bool> Set(AppSettingType appSettingType, string name, string value);


}
