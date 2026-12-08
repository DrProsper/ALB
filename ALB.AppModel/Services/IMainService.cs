using ALB.DataModel.Data;
using ALB.DataModel.Services;

using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services;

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
