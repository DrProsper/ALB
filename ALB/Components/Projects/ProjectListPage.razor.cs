using ALB.AppModel.Models.ProjectModels;
using ALB.AppModel.Services.Projects;
using ALB.DataModel.Enums;
using ALB.Resources;

namespace ALB.Components.Projects;

public partial class ProjectListPage
{
    private const int MonthsInYear = 12;
    private static readonly ProjectSearchMode[] SearchModes = Enum.GetValues<ProjectSearchMode>();
    private static readonly int[] EquipmentLevels = [1, 2, 3, 4];
    private static readonly ProjectStatus[] Statuses =
    [
        ProjectStatus.Active, ProjectStatus.Frozen, ProjectStatus.Order, ProjectStatus.Warranty,
        ProjectStatus.Closed, ProjectStatus.Cancelled, ProjectStatus.Lost, ProjectStatus.LostForAlt,
        ProjectStatus.Test, ProjectStatus.Pattern
    ];

    private readonly CancellationTokenSource Lifetime = new();
    private MudTable<ProjectListRow>? Table;
    private ProjectPermissions? Permissions;
    private ProjectSearchOptions? SearchOptions;
    private bool LoadingOptions;
    private ProjectSearchMode SearchMode;
    private string? SearchText;
    private string? Organization;
    private string? City;
    private Guid? OwnerId;
    private DateTime? From;
    private DateTime? To;
    private ProjectStatus? Status;
    private bool IncludeStandardStatuses;
    private ProjectEquipmentLevels Equipment;
    private ProjectSearchCriteria AppliedSearch = new();
    private string? OptionsError;
    private string? Error;

    private bool ShowListFilters => SearchMode is ProjectSearchMode.Text or ProjectSearchMode.Nickname;
    private bool ShowOwnerFilter => Permissions?.CanViewOthers == true &&
        (ShowListFilters || SearchMode == ProjectSearchMode.OrganizationCity);
    private static (int Months, string Label)[] DatePresets =>
    [
        (1, MainResources._1Month), (6, MainResources._6_months), (MonthsInYear, MainResources._1Year),
        (2 * MonthsInYear, ProjectResources.TwoYears), (3 * MonthsInYear, MainResources._3_years)
    ];

    protected override async Task OnInitializedAsync() => Permissions = await Projects.GetPermissionsAsync();

    private async Task LoadOptionsAsync(bool expanded)
    {
        if (!expanded || SearchOptions is not null || LoadingOptions) return;
        var token = Lifetime.Token;
        LoadingOptions = true;
        OptionsError = null;
        try
        {
            SearchOptions = await Projects.GetSearchOptionsAsync(token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            Log.LogError(exception, "Could not load the Projects search options.");
            OptionsError = ProjectResources.LoadFailed;
        }
        finally
        {
            LoadingOptions = false;
        }
    }

    private async Task SearchAsync()
    {
        if (Table is not { } table) return;
        AppliedSearch = new ProjectSearchCriteria
        {
            Mode = SearchMode,
            Text = SearchText,
            Organization = Organization,
            City = City,
            OwnerId = OwnerId,
            From = From is { } from ? DateOnly.FromDateTime(from) : null,
            To = To is { } to ? DateOnly.FromDateTime(to) : null,
            Status = Status,
            IncludeStandardStatuses = IncludeStandardStatuses,
            Equipment = Equipment
        };
        // NavigateTo уже запрашивает данные, если текущая страница изменилась.
        if (table.CurrentPage > 0) table.NavigateTo(MudBlazor.Page.First);
        else await table.ReloadServerData();
    }

    private Task ClearAsync()
    {
        SearchMode = ProjectSearchMode.Text;
        SearchText = null;
        Organization = null;
        City = null;
        OwnerId = null;
        From = null;
        To = null;
        Status = null;
        IncludeStandardStatuses = false;
        Equipment = default;
        return SearchAsync();
    }

    private void SetPeriod(int months)
    {
        var today = DateTime.Today;
        From = today.AddMonths(-months);
        To = today;
    }

    private static string ModeLabel(ProjectSearchMode mode) => mode switch
    {
        ProjectSearchMode.Nickname => ProjectResources.Nickname,
        ProjectSearchMode.Number => MainResources.Project_no,
        ProjectSearchMode.Configuration => ProjectResources.Configuration,
        ProjectSearchMode.OrganizationCity => ProjectResources.OrganizationCity,
        ProjectSearchMode.MixNumber => ProjectResources.MixNumber,
        ProjectSearchMode.SharkId => ProjectResources.SharkId,
        _ => ProjectResources.QuickSearch
    };

    private static string StatusLabel(ProjectStatus status) => ProjectResources.StatusLabel(status.ToString());

    private int? SelectedEquipment(int level) => level switch
    {
        1 => Equipment.Level1,
        2 => Equipment.Level2,
        3 => Equipment.Level3,
        _ => Equipment.Level4
    };

    private void SetEquipment(int level, int? id)
    {
        Equipment = level switch
        {
            1 => new(id, null, null, null),
            2 => Equipment with { Level2 = id, Level3 = null, Level4 = null },
            3 => Equipment with { Level3 = id, Level4 = null },
            _ => Equipment with { Level4 = id }
        };
    }

    private IEnumerable<(int? Id, string? Name)> EquipmentChoices(int level) => (SearchOptions?.Equipment ?? [])
        .Where(e => (level < 2 || Equipment.Level1 is null || e.Level1Id == Equipment.Level1) &&
            (level < 3 || Equipment.Level2 is null || e.Level2Id == Equipment.Level2) &&
            (level < 4 || Equipment.Level3 is null || e.Level3Id == Equipment.Level3))
        .Select(e => level switch
        {
            1 => (Id: e.Level1Id, Name: e.Level1Name),
            2 => (Id: e.Level2Id, Name: e.Level2Name),
            3 => (Id: e.Level3Id, Name: e.Level3Name),
            _ => (Id: e.Level4Id, Name: e.Level4Name)
        })
        .Where(e => e.Id.HasValue).DistinctBy(e => e.Id).OrderBy(e => e.Name).ThenBy(e => e.Id);

    private async Task<TableData<ProjectListRow>> ReadPageAsync(TableState state, CancellationToken token)
    {
        var hadError = Error is not null;
        Error = null;
        try
        {
            var result = await Projects.SearchFilteredAsync(AppliedSearch, LangService.CurrentLanguageId,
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

    public void Dispose()
    {
        Lifetime.Cancel();
        Lifetime.Dispose();
    }
}
