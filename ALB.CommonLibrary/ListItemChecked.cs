namespace ALB.CommonLibrary;

public class ListItemChecked<TValue> : ListItem<TValue>
{

    public ListItemChecked() : base() { }
    public ListItemChecked(TValue id, string s) : base(id, s) { }
    public ListItemChecked(TValue id, string s, bool isChecked = false) : base(id, s)
    {
        Checked = isChecked;
    }

    public bool Checked { get; set; }
}
