using Microsoft.Extensions.Options;

namespace ALB.Components.Layout;

public partial class ChangeLanguage
{
    [CascadingParameter(Name = "App" )] private App Application { get; set; } = null!;
    
    [Inject] private IOptions<RequestLocalizationOptions> LocalizationOptions { get; set; }
    private string SelectedCulture { get; set; } = string.Empty;

    private void SelectedCultureChanged(IReadOnlyCollection<string?>? obj)
    {
        if (obj == null) return;
        if (obj.Count == 0) return;
        var culture = obj.First();
        
        if (SelectedCulture == culture) return;
        
        CurrentUser.SetCultureAsync(culture);
        CultureService.Culture = culture;

        var uri = new Uri(NavigationManager.Uri).GetComponents(UriComponents.PathAndQuery, UriFormat.Unescaped);
        var query = $"?culture={Uri.EscapeDataString(culture)}&redirectUri={Uri.EscapeDataString(uri)}";

        NavigationManager.NavigateTo("/Culture/SetCulture" + query, forceLoad: true);
    }
}
