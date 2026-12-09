using ALB.AppModel.Services.Localization;

namespace ALB.Middleware;

public class CultureMiddleware(RequestDelegate next)
{
    public Task Invoke(HttpContext context, ICultureService culture)
    {
        if (context.User.Identity?.Name == null) return next(context);

        if (context.GetEndpoint()?.DisplayName == "/_Host") culture.SetCulture(context);

        return next(context);
    }
}
