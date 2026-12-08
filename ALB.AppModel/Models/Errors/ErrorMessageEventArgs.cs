using Microsoft.AspNetCore.Components;

namespace ALB.AppModel.Models.Errors;

public class ErrorMessageEventArgs : EventArgs
{
    public ErrorMessageEventArgs(string message, string title, ErrorMessageOptions options)
        : this((MarkupString)message, title, options, null)
    {
    }

    public ErrorMessageEventArgs(MarkupString message, string title, ErrorMessageOptions options)
        : this(message, title, options, null)
    {
    }

    public ErrorMessageEventArgs(string message, string title, ErrorMessageOptions options, TaskCompletionSource<bool>? callback)
        : this((MarkupString)message, title, options, callback)
    {
    }

    public ErrorMessageEventArgs(MarkupString message, string title, ErrorMessageOptions options, TaskCompletionSource<bool>? callback)
    {
        Message = message;
        Title = title;
        Options = options;
        Callback = callback;
    }

    public MarkupString Message { get; }
    public string Title { get; }
    public ErrorMessageOptions Options { get; }
    public TaskCompletionSource<bool>? Callback { get; }
}
