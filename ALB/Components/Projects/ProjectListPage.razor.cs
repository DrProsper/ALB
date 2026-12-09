using ALB.AppModel.Models.ProjectModels;
using ALB.AppModel.Services.Projects;
using ALB.Resources;

namespace ALB.Components.Projects;

public partial class ProjectListPage
{
    private MudTable<ProjectListRow>? Table;
    private ProjectPermissions? Permissions;
    private string? SearchText;
    private string? AppliedSearch;
    private string? Error;

    protected override async Task OnInitializedAsync() => Permissions = await Projects.GetPermissionsAsync();

    private async Task SearchAsync()
    {
        if (Table is not { } table) return;
        AppliedSearch = SearchText;
        // NavigateTo уже запрашивает данные, если текущая страница изменилась.
        if (table.CurrentPage > 0) table.NavigateTo(MudBlazor.Page.First);
        else await table.ReloadServerData();
    }

    private Task ClearAsync()
    {
        SearchText = null;
        return SearchAsync();
    }

    private async Task<TableData<ProjectListRow>> ReadPageAsync(TableState state, CancellationToken token)
    {
        var hadError = Error is not null;
        Error = null;
        try
        {
            var result = await Projects.SearchAsync(AppliedSearch, LangService.CurrentLanguageId,
                state.Page * state.PageSize, state.PageSize, token);
            if (hadError && !token.IsCancellationRequested) await InvokeAsync(StateHasChanged);
            return new() { Items = result.Items, TotalItems = result.TotalItems };
        }
        catch (ProjectOperationException exception) when (!token.IsCancellationRequested)
        {
            Error = exception.Message;
        }
        catch (Exception exception) when (!token.IsCancellationRequested)
        {
            Log.LogError(exception, "Could not load the Projects list.");
            Error = ProjectResources.LoadFailed;
        }
        await InvokeAsync(StateHasChanged);
        return new() { Items = [] };
    }
}
