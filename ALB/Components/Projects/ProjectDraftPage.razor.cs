namespace ALB.Components.Projects;

public partial class ProjectDraftPage
{
    [Parameter] public Guid? DraftId { get; set; }
    [SupplyParameterFromQuery(Name = ProjectRoutes.ClientIdParameter)] private string? ClientId { get; set; }
    [SupplyParameterFromQuery(Name = ProjectRoutes.ContactIdParameter)] private string? ContactId { get; set; }
}
