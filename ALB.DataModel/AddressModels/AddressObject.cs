namespace ALB.DataModel.AddressModels;

[AddINotifyPropertyChangedInterface]
public partial class AddressObject(AddressObjectType objectType) : BaseDbObject
{
    [Required]
    public AddressObjectType ObjectType { get; set; } = objectType;

    // При отсутствии перевода для просмотра сначала используем основное название.
    public LanguageId PrimaryLanguageId { get; set; } = LanguageId.Russian;
    public ICollection<AddressObjectName> Names { get; set; } = new HashSet<AddressObjectName>();
    protected static ICollection<AddressObjectName> CreateNames()
    {
        var names = new HashSet<AddressObjectName>();
        foreach (var lang in Languages.List)
        {
            names.Add(new AddressObjectName { LanguageId = lang.Key });
        }
        return names;
    }
}
