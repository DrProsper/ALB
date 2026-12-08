namespace ALB.Services;

/// <summary>
/// Сервис для отображения диалогового окна.
/// Предназначен для использования как редактора.
/// </summary>
public interface IDialogEditorService
{
    Task<IDialogReference> ShowAsync<TComponent>(DialogParameters parameters) where TComponent : IComponent;

    Task<IDialogReference> ShowAsync<TComponent>(DialogParameters parameters, DialogOptions options) where TComponent : IComponent;

    Task<IDialogReference> ShowAsync(DialogOptions options);
    Task<IDialogReference> ShowAsync(string title, DialogOptions options);
}
