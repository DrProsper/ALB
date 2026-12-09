using ALB.AppModel.Services.Addresses;
using ALB.AppModel.Services.Storage;
using ALB.AppModel.Services.Users;
using ALB.DataModel.Data;
using ALB.DataModel.Services;
using ALB.DataModel.Users;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Application
{
    public class MainService(IDbContextFactory<AlbDbContext> dbFactory,
        ILocalStorage localStorage,
        IAuthUser authUser,
        IUsersService usersService,
        IUserSettingsService userSettingsService,
        IAddressService addressService,
        IAddressAppService addressAppService) : IMainService
    {
        public IAddressService AddressService() => addressService;
        public IAddressAppService AddressAppService() => addressAppService;

        public IDbContextFactory<AlbDbContext> AlbDbContextFactory() => dbFactory;

        public ILocalStorage LocalStorage() => localStorage;
        public IUsersService UsersService() => usersService;
        public IUserSettingsService SettingsService() => userSettingsService;
        public IAuthUser AuthUser() => authUser;
    }
}
