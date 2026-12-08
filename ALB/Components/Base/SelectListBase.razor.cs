namespace ALB.Components.Base;
public partial class SelectListBase<TItem, TValue>
{
    [Parameter] public TItem? SelectedValue { get; set; }
    [Parameter] public EventCallback<TItem?> SelectedValueChanged { get; set; }

    /// <summary>
    /// Method used to get the display field from the supplied data source.
    /// </summary>
    [Parameter] public Func<TItem, string>? TextField { get; set; }

    /// <summary>
    /// Method used to get the value field from the supplied data source.
    /// </summary>
    [Parameter] public Func<TItem?, TValue>? ValueField { get; set; }

    [Parameter] public IEnumerable<TItem> ListItems { get; set; } = Enumerable.Empty<TItem>();

    [Parameter] public TValue? Value { get; set; }
    [Parameter] public EventCallback<TValue> ValueChanged { get; set; }

    private async Task SelectedChanged(TItem? arg)
    {
        if (arg != null)
        {
            SelectedValue = arg;
            await SelectedValueChanged.InvokeAsync(arg);
            Value = ValueField!.Invoke(arg);
            await ValueChanged.InvokeAsync(Value);
        }
    }

    /*private Func<ListItem<TValue>, string> convert = x => x?.String ?? String.Empty;*/

}

