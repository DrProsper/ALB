namespace ALB.DataModel.ClientModels;

public class ClientTranslation
{
    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public LanguageId LanguageId { get; set; }
    public string? Name { get; set; }
    public string? ExtendedName { get; set; }
    // Отдельный юридический адрес хранится как вводимый пользователем текст на языке документа.
    public string? LegalAddress { get; set; }
}
