using Microsoft.AspNetCore.Components.Routing;
using static Microsoft.AspNetCore.Components.Web.RenderMode;

namespace ALB.Components;

public partial class App
{
    [CascadingParameter]
    private HttpContext HttpContext { get; set; } = default!;

    // Страницы Identity используют статический SSR, чтобы форма и cookie обрабатывались в HTTP-запросе.
    private IComponentRenderMode? RenderModeForPage => HttpContext.AcceptsInteractiveRouting()
        ? InteractiveServer
        : null;
}
