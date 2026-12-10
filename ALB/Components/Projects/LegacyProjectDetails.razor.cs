using ALB.AppModel.Models.ProjectModels;
using ALB.AppModel.Services.Projects;
using ALB.Resources;

namespace ALB.Components.Projects;

public partial class LegacyProjectDetails
{
    private const int DescriptionLines = 4;
    [Parameter] public int LegacyId { get; set; }
    private LegacyProjectCard? Card;

    protected override Task OnInitializedAsync() => RunAsync(async token =>
    {
        Card = await Projects.GetLegacyAsync(LegacyId, LangService.CurrentLanguageId, token)
            ?? throw new ProjectOperationException(ErrorMessagesResources.RecordNotFound);
    });
}
