namespace ALB.DataModel.Services;

public interface ILangService
{
    Language CurrentLanguage { get; }
    LanguageId CurrentLanguageId { get; }
}
