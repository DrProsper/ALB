using ALB.DataModel.Data;
using ALB.DataModel.Services;
using ALB.DataModel.Users;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services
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
