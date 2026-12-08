namespace ALB.CommonLibrary;

public class ListItem<TValue>
{
    public ListItem()
    {
        Id = default!;
        String = string.Empty;
    }

    public ListItem(TValue id, string? s)
    {
        Id = id;
        String = s ?? string.Empty;
    }

    public TValue Id { get; set; }
    public string String { get; set; }
}
