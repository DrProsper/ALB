using ALB.AppModel.Models.Errors;
using ALB.DataModel.Enums;
using ALB.Resources;

using Microsoft.AspNetCore.Components;

namespace ALB.AppModel.Services.Diagnostics;

public class ErrorService : IErrorService
{
    public event EventHandler<ErrorMessageEventArgs>? MessageReceived;

    private Task RaiseMessage(MarkupString message, string? title = null, Action<ErrorMessageOptions>? options = null)
    {
        var errorMessageOptions = ErrorMessageOptions.Default;
        options?.Invoke(errorMessageOptions);

        MessageReceived?.Invoke(this, new(message, title ?? String.Empty, errorMessageOptions));

        return Task.CompletedTask;
    }
    public Task Show(string message, string? title = null, Action<ErrorMessageOptions>? options = null)
        => Show((MarkupString)message, title, options);

    public Task Show(MarkupString message, string? title = null, Action<ErrorMessageOptions>? options = null)
    {
        title ??= ErrorMessagesResources.Error_occured;
        return RaiseMessage(message, title, options);
    }
    public Task Show(AppError appError, string? title = null, Action<ErrorMessageOptions>? options = null)
    {
        return Show((MarkupString)appError.Message, title, options);
    }

    public Task Show(AppErrorNumber errorNumber, string? title = null, Action<ErrorMessageOptions>? options = null)
    {
        var message = new AppError(errorNumber).Message; ;
        return Show((MarkupString)message, title, options);
    }
}
