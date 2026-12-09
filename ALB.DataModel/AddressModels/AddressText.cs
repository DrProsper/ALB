namespace ALB.DataModel.AddressModels;

/// <summary>
/// Сохранённый текст на одном языке. Он позволяет воспроизвести адрес после обновления справочников.
/// </summary>
public class AddressText
{
    public Guid AddressId { get; set; }
    public Address Address { get; set; } = null!;
    public LanguageId LanguageId { get; set; }
    public string Text { get; set; } = string.Empty;
}
