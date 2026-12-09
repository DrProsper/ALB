using ALB.AppModel.Services.Addresses;
using ALB.AppModel.Services.Storage;
using ALB.AppModel.Services.Users;
using ALB.DataModel.Data;
using ALB.DataModel.Services;

using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Application;

public interface IMainService
{
    IAddressService AddressService();
    IAddressAppService AddressAppService();
    IAuthUser AuthUser();
    IDbContextFactory<AlbDbContext> AlbDbContextFactory();

    ILocalStorage LocalStorage();
    IUsersService UsersService();
    IUserSettingsService SettingsService();

}
