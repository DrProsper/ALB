using Microsoft.AspNetCore.Components.Web;

namespace ALB.Components.MessageBox;

public partial class MessageBoxCustom : MudComponentBase
{
    private IDialogReference? reference;
    private ActivatableCallback? yesCallback, cancelCallback, noCallback;

    [CascadingParameter]
    private IMudDialogInstance? DialogInstance { get; set; }

    /// <summary>
    /// The message box title. If null or empty, title will be hidden
    /// </summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>
    /// Define the message box title as a renderfragment (overrides Title)
    /// </summary>
    [Parameter] public RenderFragment? TitleContent { get; set; }

    [Parameter] public string? Icon { get; set; }
    /// <summary>
    /// The message box message as string.
    /// </summary>
    [Parameter] public string? Message { get; set; }

    /// <summary>
    /// The message box message as markup string.
    /// </summary>
    [Parameter] public MarkupString MarkupMessage { get; set; }

    /// <summary>
    /// Define the message box body as a renderfragment (overrides Message)
    /// </summary>
    [Parameter] public RenderFragment? MessageContent { get; set; }

    /// <summary>
    /// Text of the cancel button. Leave null to hide the button.
    /// </summary>
    [Parameter] public string? CancelText { get; set; }

    /// <summary>
    /// Define the cancel button as a render fragment (overrides CancelText).
    /// Must be a MudButton
    /// </summary>
    [Parameter] public RenderFragment? CancelButton { get; set; }

    /// <summary>
    /// Text of the no button. Leave null to hide the button.
    /// </summary>
    [Parameter] public string? NoText { get; set; }

    /// <summary>
    /// Define the no button as a render fragment (overrides NoText).
    /// Must be a MudButton
    /// </summary>
    [Parameter] public RenderFragment? NoButton { get; set; }

    /// <summary>
    /// Text of the yes/OK button. Leave null to hide the button.
    /// </summary>
    [Parameter] public string YesText { get; set; } = "OK";

    /// <summary>
    /// Define the yes button as a render fragment (overrides YesText).
    /// Must be a MudButton
    /// </summary>
    [Parameter] public RenderFragment? YesButton { get; set; }

    /// <summary>
    /// Fired when the yes button is clicked
    /// </summary>
    [Parameter] public EventCallback<bool> OnYes { get; set; }

    /// <summary>
    /// Fired when the no button is clicked
    /// </summary>
    [Parameter] public EventCallback<bool> OnNo { get; set; }

    /// <summary>
    /// Fired when the cancel button is clicked or the msg box was closed via the X
    /// </summary>
    [Parameter] public EventCallback<bool> OnCancel { get; set; }

    /// <summary>
    /// Bind this two-way to show and close an inlined message box. Has no effect on opened msg boxes
    /// </summary>
    [Parameter]
    public bool IsVisible
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            if (IsInline)
            {
                if (field)
                {
                    _ = Show();
                }
                else
                {
                    Close();
                }
            }

            IsVisibleChanged.InvokeAsync(value);
        }
    }

    /// <summary>
    /// Raised when the inline dialog's display status changes.
    /// </summary>
    [Parameter] public EventCallback<bool> IsVisibleChanged { get; set; }

    private bool IsInline => DialogInstance == null;

    public async Task<bool?> Show(DialogOptions? options = null)
    {
        options ??= new DialogOptions();

        var parameters = new DialogParameters
        {
            [nameof(Title)] = Title,
            [nameof(TitleContent)] = TitleContent,
            [nameof(Message)] = Message,
            [nameof(MarkupMessage)] = MarkupMessage,
            [nameof(MessageContent)] = MessageContent,
            [nameof(CancelText)] = CancelText,
            [nameof(CancelButton)] = CancelButton,
            [nameof(NoText)] = NoText,
            [nameof(NoButton)] = NoButton,
            [nameof(YesText)] = YesText,
            [nameof(YesButton)] = YesButton,
        };
        reference = await DialogService.ShowAsync<MudMessageBox>(parameters, options);
        var result = await reference.Result;
        return result is not null && !result.Canceled;
    }

    public void Close()
    {
        reference?.Close();
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (YesButton is not null)
            yesCallback = new ActivatableCallback() { ActivateCallback = OnYesActivated };
        if (NoButton is not null)
            noCallback = new ActivatableCallback() { ActivateCallback = OnNoActivated };
        if (CancelButton is not null)
            cancelCallback = new ActivatableCallback() { ActivateCallback = OnCancelActivated };
    }

    private void OnYesActivated(object arg1, MouseEventArgs arg2) => OnYesClicked();

    private void OnNoActivated(object arg1, MouseEventArgs arg2) => OnNoClicked();

    private void OnCancelActivated(object arg1, MouseEventArgs arg2) => OnCancelClicked();

    private void OnYesClicked() => DialogInstance?.Close(DialogResult.Ok(true));

    private void OnNoClicked() => DialogInstance?.Close(DialogResult.Ok(false));

    private void OnCancelClicked() => DialogInstance?.Close(DialogResult.Cancel());

    private void HandleKeyDown(KeyboardEventArgs args)
    {
        if (args.Key == "Escape")
        {
            OnCancelClicked();
        }
    }
}
