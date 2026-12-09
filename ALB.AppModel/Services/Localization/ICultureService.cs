using Microsoft.AspNetCore.Http;

namespace ALB.AppModel.Services.Localization;

public interface ICultureService
{
    string Culture { get; set; }
    void SetCulture(HttpContext context);
}
