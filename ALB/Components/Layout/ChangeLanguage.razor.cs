using ALB.DataModel.Localization;

namespace ALB.Components.Layout;

public partial class ChangeLanguage
{
    private async Task SelectedCultureChanged(IReadOnlyCollection<string?>? obj)
    {
        var culture = obj?.FirstOrDefault();
        if (string.IsNullOrEmpty(culture) || Cultures.CurrentCulture() == culture) return;
        
        // Сохраняем профиль до полной навигации, которая завершает текущий интерактивный сеанс.
        await CurrentUser.SetCultureAsync(culture);
        CultureService.Culture = culture;

        var uri = new Uri(NavigationManager.Uri).GetComponents(UriComponents.PathAndQuery, UriFormat.Unescaped);
        var query = $"?culture={Uri.EscapeDataString(culture)}&redirectUri={Uri.EscapeDataString(uri)}";

        NavigationManager.NavigateTo("/Culture/SetCulture" + query, forceLoad: true);
    }
}
