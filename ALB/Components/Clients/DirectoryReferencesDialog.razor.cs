using ALB.AppModel.Models.ProjectModels;
using ALB.AppModel.Services.Projects;
using ALB.DataModel.ClientModels;
using ALB.Resources;

namespace ALB.Components.Clients;

public partial class DirectoryReferencesDialog
{
    [Parameter] public Guid ClientId { get; set; }
    [Parameter] public Guid? ContactId { get; set; }
    private DirectoryReferenceKind Kind = DirectoryReferenceKind.Installation;
    private DirectoryReferenceKind[] Kinds = [];
    private IReadOnlyList<DirectoryBusinessReference> Rows = [];
    private IReadOnlyList<ProjectHistoryRow> History = [];

    protected override async Task LoadAsync()
    {
        var history = ProjectAccess.CanViewHistory(await Directory.GetPrincipalAsync());
        Kinds = Enum.GetValues<DirectoryReferenceKind>().Where(k =>
            k != DirectoryReferenceKind.LastDdpOffer && (k != DirectoryReferenceKind.Project || history) && (k != DirectoryReferenceKind.Contract || ContactId is null)).ToArray();
        await ReloadAsync();
    }

    private Task ChangeAsync(DirectoryReferenceKind kind) => RunAsync(async () => { Kind = kind; await ReloadAsync(); });
    private async Task ReloadAsync()
    {
        if (Kind == DirectoryReferenceKind.Project) History = await Projects.GetHistoryAsync(ClientId, ContactId);
        else Rows = await Directory.GetReferencesAsync(ClientId, ContactId, Kind);
    }
    private static string Label(DirectoryReferenceKind kind) => kind switch
    {
        DirectoryReferenceKind.Project => DirectoryResources.ProjectHistory,
        DirectoryReferenceKind.Contract => DirectoryResources.ContractList,
        DirectoryReferenceKind.Installation => DirectoryResources.InstalledEquipment,
        DirectoryReferenceKind.ServiceCall => DirectoryResources.ServiceCalls,
        DirectoryReferenceKind.HistoricalInstallation => DirectoryResources.HistoricalInstallations,
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };
}
