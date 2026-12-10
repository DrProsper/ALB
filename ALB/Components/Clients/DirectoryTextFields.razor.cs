using ALB.AppModel.Models.ClientModels;

namespace ALB.Components.Clients;

public partial class DirectoryTextFields
{
    [Parameter, EditorRequired] public IReadOnlyList<TextField> Fields { get; set; } = [];
    [Parameter] public bool ReadOnly { get; set; }
}
