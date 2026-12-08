using ALB.DataModel.Enums;
using ALB.Resources;

namespace ALB.AppModel.Models.Errors;

public class AppError
{
    public AppError() { }

    public AppError(AppErrorNumber number, string parameter1 = "") : this(number, parameter1, string.Empty) { }

    public AppError(AppErrorNumber number, string parameter1, string parameter2)
    {
        Number = number;
        Parameter1 = parameter1;
        Parameter2 = parameter2;

        var t = typeof(ErrorMessagesResources);
        var f = t.GetField(number.ToString());
        if (f == null) return;

        var message = f.GetValue(t)?.ToString();
        if (message != null) Message = string.Format(message, parameter1, parameter2);
    }

    public AppErrorNumber Number { get; set; } = AppErrorNumber.None;
    public string Message { get; private set; } = string.Empty;
    public string Parameter1 { get; private set; } = string.Empty;
    public string Parameter2 { get; private set; } = string.Empty;
}
