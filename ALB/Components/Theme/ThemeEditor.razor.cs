using ALB.Services;
using System.ComponentModel;

namespace ALB.Components.Theme
{
    public partial class ThemeEditor : IDisposable
    {
#nullable disable
        //[Inject] private LayoutService LayoutSrv { get; set; }
#nullable restore
        private ThemeEditorModel Model { get; set; } = new();

        protected override async Task OnInitializedAsync()
        {
            // Обязательно загрузим, иначе берутся значения по-умолчанию
            // AppThemeDefault().Theme();
            await LayoutSrv.LoadUserPreferences();

            Model.Theme = LayoutSrv.CurrentTheme;
            Model.PropertyChanged += PropertyChanged;
            StateHasChanged();
            await base.OnInitializedAsync();
        }

        private void PropertyChanged(object? sender, PropertyChangedEventArgs e) => LayoutSrv.ApplyChanges();

        public void Dispose() => Model.PropertyChanged -= PropertyChanged;

        public async Task SaveTheme()
        {
            await LayoutSrv.SaveThemeChanges();
            StateHasChanged();
        }
    }
}
