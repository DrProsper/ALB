using ALB.DataModel.Data;

using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

using System.Globalization;

namespace ALB.AppModel.Services;

public class CultureService(IDbContextFactory<AlbDbContext> dbFactory) : ICultureService
{
    public string Culture { get; set; } = string.Empty;

    public void SetCulture(HttpContext context)
    {
        if (Culture == String.Empty)
        {
            if (context.User.Identity?.Name == null) return;

            using var db = dbFactory.CreateDbContext();
            var userName = context.User.Identity.Name;
            var userCulture = (from x in db.Users
                               where x.UserName == userName
                               select x.Culture).FirstOrDefault();

            if (userCulture == null) return;

            Culture = userCulture;
        }
        var cookieOptions = new CookieOptions() { IsEssential = true };

        context.Response.Cookies.Append(".AspNetCore.Culture",
            $"c={Culture}|uic={Culture}", cookieOptions);

        var culture = new CultureInfo(Culture);
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }
}
