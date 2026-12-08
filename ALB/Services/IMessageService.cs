using ALB.Components.MessageBox;

namespace ALB.Services;

/// <summary>
/// Service to show a simple message or prompt dialog with an optional icon.
/// </summary>
public interface IMessageService
{
    Task Info(string message, string? title = null);
    Task Info(string message, DialogParameters<MessageBoxCustom> parameters);
    Task Info(MarkupString message, string? title = null);
    Task Info(MarkupString message, DialogParameters<MessageBoxCustom> parameters);
    Task Info(DialogParameters<MessageBoxCustom> parameters, DialogOptions? options = null);


    Task<bool> Confirm(string message, string? title = null);
    Task<bool> Confirm(string message, DialogParameters<MessageBoxCustom> parameters);
    Task<bool> Confirm(MarkupString message, string? title = null);
    Task<bool> Confirm(MarkupString message, DialogParameters<MessageBoxCustom> parameters);
    Task<bool> Confirm(DialogParameters<MessageBoxCustom> parameters, DialogOptions? options = null);


    Task Warning(string message, string? title = null);
    Task Warning(string message, DialogParameters<MessageBoxCustom> parameters);
    Task Warning(MarkupString message, string? title = null);      
    Task Warning(MarkupString message, DialogParameters<MessageBoxCustom> parameters);
    Task Warning(DialogParameters<MessageBoxCustom> parameters, DialogOptions? options = null);

    Task Error(string? message, string? title = null);
    Task Error(string message, DialogParameters<MessageBoxCustom> parameters);
    Task Error(MarkupString message, string? title = null);
    Task Error(MarkupString message, DialogParameters<MessageBoxCustom> parameters);
    Task Error(DialogParameters<MessageBoxCustom> parameters, DialogOptions? options = null);


}
