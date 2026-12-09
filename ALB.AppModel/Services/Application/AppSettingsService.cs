using ALB.AppModel.Services.Users;
using ALB.DataModel;
using ALB.DataModel.Data;

using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Application;

internal class AppSettingsService : IAppSettingsService
{
    #region Dependency injection

    private IAuthUser CurrentUser { get; set; }

    private readonly IDbContextFactory<AlbDbContext> dbContextFactory;

    public AppSettingsService(IDbContextFactory<AlbDbContext> contextFactory, IAuthUser currentUser)
    {
        dbContextFactory = contextFactory;
        CurrentUser = currentUser;
    }


    #endregion

    public async Task<string> Get(AppSettingType appSettingType, string name)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        var s = await (from x in db.AppSettings
                       where x.SettingType == appSettingType && x.Name == name
                       select x.Value).FirstOrDefaultAsync();
        return s ?? string.Empty;
    }

    public async Task<bool> Set(AppSettingType appSettingType, string name, string value)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();
        var s = await (from x in db.AppSettings
                       where x.SettingType == appSettingType && x.Name == name
                       select x).FirstOrDefaultAsync();

        if (s == null) return false;

        s.Value = value;
        await db.SaveChangesAsync();
        return true;
    }
}
