using System.Globalization;
using ALB.AppModel.Services;

namespace ALB.Components
{
    public partial class App
    { 
        [Inject] private IAuthUser? AuthUser { get; set; }

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var culture = AuthUser?.User.Culture;  //JSRuntime.InvokeAsync<string>("localStorage.getItem", "culture");
                if (!string.IsNullOrEmpty(culture))
                {
                    var cultureInfo = new CultureInfo(culture);
                    CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
                    CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
                    StateHasChanged();
                }
            }
            return Task.CompletedTask;
        }

    }
}
