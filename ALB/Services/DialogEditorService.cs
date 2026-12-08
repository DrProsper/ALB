using ALB.Components.Pages;

namespace ALB.Services
{
    public class DialogEditorService(IDialogService dialogService) : IDialogEditorService
    {
        public async Task<IDialogReference> ShowAsync<TComponent>(DialogParameters parameters) where TComponent : IComponent
        {
            var options = new DialogOptions
            {
                CloseOnEscapeKey = true,
                CloseButton = true,
                BackdropClick = false,
                FullWidth = true,
                MaxWidth = MaxWidth.Medium,
                BackgroundClass = "blured"
            };
            return await ShowAsync<TComponent>(parameters, options);
        }

        public async Task<IDialogReference> ShowAsync<TComponent>(DialogParameters parameters, DialogOptions options) where TComponent : IComponent
        {
            return await dialogService.ShowAsync<TComponent>("", parameters, options);
        }

        public async Task<IDialogReference> ShowAsync<TComponent>(string parameters, DialogOptions options) where TComponent : IComponent
        {
            return await dialogService.ShowAsync<TComponent>(parameters, options);
        }

        public async Task<IDialogReference> ShowAsync(DialogOptions options)
        {
            return await dialogService.ShowAsync<Dialog>("", options);
        }

        public async Task<IDialogReference> ShowAsync(string title, DialogOptions options)
        {
            return await dialogService.ShowAsync<Dialog>(title, options);
        }
    }
}
