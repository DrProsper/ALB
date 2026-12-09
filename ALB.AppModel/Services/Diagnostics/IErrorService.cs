using ALB.AppModel.Models.Errors;
using ALB.DataModel.Enums;

using Microsoft.AspNetCore.Components;

namespace ALB.AppModel.Services.Diagnostics;

public interface IErrorService
{
    event EventHandler<ErrorMessageEventArgs> MessageReceived;

    Task Show(string message, string? title = null, Action<ErrorMessageOptions>? options = null);

    Task Show(MarkupString message, string? title = null, Action<ErrorMessageOptions>? options = null);

    Task Show(AppError appError, string? title = null, Action<ErrorMessageOptions>? options = null);
    Task Show(AppErrorNumber errorNumber, string? title = null, Action<ErrorMessageOptions>? options = null);
}
