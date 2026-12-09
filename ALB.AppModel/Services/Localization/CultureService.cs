using ALB.DataModel;
using ALB.DataModel.Data;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

using System.Globalization;
using System.Security.Claims;

namespace ALB.AppModel.Services.Localization;

public class CultureService(
    IDbContextFactory<AlbDbContext> dbFactory,
    IOptions<IdentityOptions> identityOptions) : ICultureService
{
    public string Culture { get; set; } = AppOptions.DefaultCulture;

    public void SetCulture(HttpContext context)
    {
        if (Culture == String.Empty)
        {
            if (context.User.Identity?.IsAuthenticated != true) return;
            var identityId = context.User.FindFirstValue(identityOptions.Value.ClaimsIdentity.UserIdClaimType);
            if (string.IsNullOrWhiteSpace(identityId)) return;

            using var db = dbFactory.CreateDbContext();
            var userCulture = (from x in db.Users
                               where x.IdentityUserId == identityId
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
