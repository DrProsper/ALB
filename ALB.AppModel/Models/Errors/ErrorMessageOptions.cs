namespace ALB.AppModel.Models.Errors;

/// <summary>
/// Options to override message dialog appearance.
/// </summary>
public class ErrorMessageOptions
{
    /// <summary>
    /// If true, the message dialogue will be centered on the screen.
    /// </summary>
    public bool CenterMessage { get; set; } = true;

    /// <summary>
    /// If true, the message dialogue will be scrollable.
    /// </summary>
    public bool ScrollableMessage { get; set; } = true;

    /// <summary>
    /// If true, the message dialogue will show the large icon for the current message type.
    /// </summary>
    public bool ShowMessageIcon { get; set; } = true;

    /// <summary>
    /// Overrides the build-in message icon.
    /// </summary>
    public object? MessageIcon { get; set; }

    /// <summary>
    /// Overrides the build-in message icon color.
    /// </summary>
    //public TextColor MessageIconColor { get; set; } = TextColor.Default;

    /// <summary>
    /// Custom text for the Ok button.
    /// </summary>
    public string OkButtonText { get; set; } = "OK";

    /// <summary>
    /// Custom icon for the Ok button.
    /// </summary>
    public object? OkButtonIcon { get; set; }

    /// <summary>
    /// Custom icon color for the Ok button.
    /// </summary>
    //public TextColor OkButtonIconColor { get; set; } = TextColor.Default;

    /// <summary>
    /// Custom color of the Ok button.
    /// </summary>
    //public Color OkButtonColor { get; set; } = Color.Primary;

    /// <summary>
    /// Custom OK button CSS class.
    /// </summary>
    public string OkButtonClass { get; set; } = string.Empty;

    /// <summary>
    /// Custom OK button padding.
    /// </summary>
    //public IFluentSpacing OkButtonPadding { get; set; } = Padding.Is2.OnX;

    /// <summary>
    /// If true, the modal close button will be visible.
    /// </summary>
    public bool ShowCloseButton { get; set; } = true;

    /// <summary>
    /// Custom title CSS class.
    /// </summary>
    public string TitleClass { get; set; } = string.Empty;

    /// <summary>
    /// Custom message CSS class.
    /// </summary>
    public string MessageClass { get; set; } = string.Empty;

    /// <summary>
    /// Defines the message dialog size.
    /// </summary>
    //public ModalSize Size { get; set; } = ModalSize.Default;

    /// <summary>
    /// Creates the default message options.
    /// </summary>
    /// <returns>Default message options.</returns>
    public static ErrorMessageOptions Default => new()
    {
        CenterMessage = true,
        ScrollableMessage = true,
        ShowMessageIcon = true,
        ShowCloseButton = true,
        OkButtonText = "Ok",
        //OkButtonColor = Color.Primary,
        //OkButtonPadding = Padding.Is2.OnX,
        //Size = ModalSize.Default,
    };
}
