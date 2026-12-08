using ALB.Components.MessageBox;
using ALB.Library;
using ALB.Resources;

namespace ALB.Services;

/// <summary>
/// Сервис обеспечивает вызов MessageBoxCustom для реализации Info, Confirm, Warning и Error сообщений
/// Вызывать можно с различными сочетаниями параметров.
/// </summary>
/// <param name="dialogService"></param>
internal class MessageService(IDialogService dialogService) : IMessageService
{
    private IDialogService DialogService { get; } = dialogService;

    private const string DefaultTitle = AppOptions.Title;
    
    private static readonly DialogParameters<MessageBoxCustom> DefaultDialogParameters = new()
    {
        { x => x.Title, DefaultTitle},
        { x => x.YesText, MainResources.Yes }
    };

    private static readonly DialogParameters<MessageBoxCustom> DefaultConfirmDialogParameters = new()
    {
        { x => x.Title, MainResources.Confirmation},
        { x => x.YesText, MainResources.Yes },
        { x => x.CancelText, MainResources.Cancel }
    };

    private static readonly DialogOptions DefaultDialogOptions = new()
    {
        CloseOnEscapeKey = true,
        MaxWidth = MaxWidth.Small
    };

    #region Info
    public async Task Info(string message, string? title)
    {
        var param = DefaultDialogParameters;
        if (title != null) param.SetTitle(title);
        await Info(message, param);
    }

    public async Task Info(string message, DialogParameters<MessageBoxCustom> parameters)
    {
        parameters.Add(x => x.MarkupMessage, (MarkupString)message);
        await Info(parameters);
    }

    public async Task Info(MarkupString message, string? title)
    {
        var param = DefaultDialogParameters;
        if (title != null) param.SetTitle(title);
        await Info(message, param);
    }

    public async Task Info(MarkupString message, DialogParameters<MessageBoxCustom> parameters)
    {
        parameters.Add(x => x.MarkupMessage, message);
        await Info(parameters);
    }

    public async Task Info(DialogParameters<MessageBoxCustom> parameters, DialogOptions? options = null)
    {
        options ??= DefaultDialogOptions;
        IDialogReference reference = await DialogService.ShowAsync<MessageBoxCustom>(String.Empty, parameters, options);
        await reference.Result;
    }
    #endregion

    #region Confirm
    public async Task<bool> Confirm(string message, string? title = null)
    {
        var param = DefaultConfirmDialogParameters;
        if (title != null) param.SetTitle(title);
        return await Confirm(message, param);
    }

    public async Task<bool> Confirm(string message, DialogParameters<MessageBoxCustom> parameters)
    {
        parameters.Add(x => x.MarkupMessage, (MarkupString)message);
        return await Confirm(parameters);
    }

    public async Task<bool> Confirm(MarkupString message, string? title)
    {
        var param = DefaultConfirmDialogParameters;
        if (title != null) param.SetTitle(title);
        return await Confirm(message, param);
    }

    public async Task<bool> Confirm(MarkupString message, DialogParameters<MessageBoxCustom> parameters)
    {
        parameters.Add(x => x.MarkupMessage, message);
        return await Confirm(parameters);
    }

    public async Task<bool> Confirm(DialogParameters<MessageBoxCustom> parameters, DialogOptions? options = null)
    {
        options ??= DefaultDialogOptions;
        var reference = await DialogService.ShowAsync<MessageBoxCustom>("", parameters, options);

        var result = await reference.Result;
        if (result == null || result.Canceled || result.Data is not bool data)
        {
            return false;
        }

        return data;
    }
    #endregion

    #region Warning
    public async Task Warning(string message, string? title)
    {
        var param = DefaultDialogParameters;
        if (title != null) param.SetTitle(title);
        await Warning(message, param);
    }

    public async Task Warning(string message, DialogParameters<MessageBoxCustom> parameters)
    {
        parameters.Add(x => x.MarkupMessage, (MarkupString)message);
        await Warning(parameters);
    }

    public async Task Warning(MarkupString message, string? title)
    {
        var param = DefaultDialogParameters;
        if (title != null) param.SetTitle(title);
        await Warning(message, param);
    }

    public async Task Warning(MarkupString message, DialogParameters<MessageBoxCustom> parameters)
    {
        parameters.Add(x => x.MarkupMessage, message);
        await Warning(parameters);
    }

    public async Task Warning(DialogParameters<MessageBoxCustom> parameters, DialogOptions? options = null)
    {
        options ??= DefaultDialogOptions;
        parameters.Add(x => x.Icon, Icons.Material.Filled.Warning);
        IDialogReference reference = await DialogService.ShowAsync<MessageBoxCustom>(String.Empty, parameters, options);
        await reference.Result;
    }
    #endregion Warning

    #region Error
    public async Task Error(string? message, string? title)
    {
        var param = DefaultDialogParameters;
        if (title != null) param.SetTitle(title);
        await Error(message ?? String.Empty, param);
    }

    public async Task Error(string message, DialogParameters<MessageBoxCustom> parameters)
    {
        parameters.Add(x => x.MarkupMessage, (MarkupString)message);
        await Error(parameters);
    }

    public async Task Error(MarkupString message, string? title )
    {
        var param = DefaultDialogParameters;
        if (title != null) param.SetTitle(title);
        await Info(message, param);
    }

    public async Task Error(MarkupString message, DialogParameters<MessageBoxCustom> parameters)
    {
        parameters.Add(x => x.MarkupMessage, message);
        await Info(parameters);
    }

    public async Task Error(DialogParameters<MessageBoxCustom> parameters, DialogOptions? options = null)
    {
        options ??= DefaultDialogOptions;
        parameters.Add(x => x.Icon, Icons.Material.Filled.Error);
        IDialogReference reference = await DialogService.ShowAsync<MessageBoxCustom>("", parameters, options);
        await reference.Result;
    }
    #endregion Error
}
