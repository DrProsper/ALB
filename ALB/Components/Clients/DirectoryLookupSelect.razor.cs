using ALB.AppModel.Models.ClientModels;

namespace ALB.Components.Clients;

public partial class DirectoryLookupSelect
{
    [Parameter, EditorRequired] public string Label { get; set; } = string.Empty;
    [Parameter] public Guid? Value { get; set; }
    [Parameter] public EventCallback<Guid?> ValueChanged { get; set; }
    [Parameter] public IReadOnlyList<LookupOption> Options { get; set; } = [];
    [Parameter] public bool Disabled { get; set; }
}
