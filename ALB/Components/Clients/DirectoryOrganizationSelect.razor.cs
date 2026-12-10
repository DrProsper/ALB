using ALB.AppModel.Models.ClientModels;

namespace ALB.Components.Clients;

public partial class DirectoryOrganizationSelect
{
    [Parameter, EditorRequired] public string Label { get; set; } = string.Empty;
    [Parameter] public LookupOption? Value { get; set; }
    [Parameter] public EventCallback<LookupOption?> ValueChanged { get; set; }
    [Parameter] public Guid? ExcludedId { get; set; }
    [Parameter] public bool ReadOnly { get; set; }

    private async Task<IEnumerable<LookupOption>> SearchAsync(string? text, CancellationToken token) =>
        await Directory.FindOrganizationsAsync(text, ExcludedId, LangService.CurrentLanguageId, token);
}
