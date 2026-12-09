using System.Globalization;
using ALB.AppModel.Models.ClientModels;
using ALB.AppModel.Models.ProjectModels;
using ALB.AppModel.Services.Clients;
using ALB.AppModel.Services.Common;
using ALB.CommonLibrary;
using ALB.DataModel.Data;
using ALB.DataModel.Enums;
using ALB.DataModel.Localization;
using ALB.DataModel.ProjectModels;
using ALB.IdentityModel.Services;
using ALB.Resources;
using Microsoft.EntityFrameworkCore;

namespace ALB.AppModel.Services.Projects;

public sealed partial class ProjectService
{
    private const int MixNumberOffset = 2345;
    private const string LikeEscape = @"\";

    public Task<ListData<ProjectListRow>> SearchAsync(string? search, LanguageId language, int offset, int limit,
        CancellationToken cancellationToken = default) =>
        SearchFilteredAsync(new() { Text = search }, language, offset, limit, cancellationToken);

    public async Task<ListData<ProjectListRow>> SearchFilteredAsync(ProjectSearchCriteria criteria, LanguageId language,
        int offset, int limit, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
        var scope = await RequireAccessAsync(DirectoryRights.ViewProjects);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var projects = scope.VisibleProjects(db.Projects.AsNoTracking());
        if (criteria.UsesOwnerFilter && criteria.OwnerId is { } owner)
            projects = projects.Where(p => p.OwnerId == owner);
        if (criteria.UsesListFilters)
            projects = FilterByStatusAndEquipment(projects, criteria);

        var rows = ProjectRows(FilterBySearchMode(db, projects, criteria));
        if (criteria.Mode == ProjectSearchMode.Text && !string.IsNullOrWhiteSpace(criteria.Text))
        {
            var pattern = DirectorySearch.ContainsPattern(criteria.Text);
            rows = rows.Where(p => EF.Functions.ILike(p.Number!, pattern, LikeEscape) ||
                EF.Functions.ILike(p.Nickname!, pattern, LikeEscape) ||
                EF.Functions.ILike(p.Description!, pattern, LikeEscape));
        }

        if (criteria.UsesListFilters)
        {
            if (criteria.From > criteria.To)
                throw new ProjectOperationException(ProjectResources.InvalidDateRange);
            if (criteria.From is { } from) rows = rows.Where(p => p.Date >= from);
            if (criteria.To is { } to) rows = rows.Where(p => p.Date <= to);
        }

        var total = await rows.CountAsync(cancellationToken);
        var clients = ClientDirectoryService.ClientRows(db.Clients.AsNoTracking(), language);
        var items = await rows.OrderByDescending(p => p.Date.HasValue).ThenByDescending(p => p.Date)
            .ThenByDescending(p => p.LegacyId).ThenBy(p => p.Id).Skip(offset).Take(limit)
            .Select(p => new ProjectListRow(p.LegacyId == null ? p.Id : null, p.LegacyId, p.Number, p.Description,
                clients.Where(c => c.Id == p.ClientId).Select(c => c.Name).FirstOrDefault(), p.Date)
            {
                Nickname = p.Nickname,
                Status = p.Status,
                Owner = db.Users.Where(u => u.UserId == p.OwnerId).Select(u => u.UserName).FirstOrDefault()
            }).ToListAsync(cancellationToken);
        return new ListData<ProjectListRow> { Items = items, TotalItems = total };
    }

    public async Task<ProjectSearchOptions> GetSearchOptionsAsync(CancellationToken cancellationToken = default)
    {
        var scope = await RequireAccessAsync(DirectoryRights.ViewProjects);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var visible = scope.VisibleProjects(db.Projects.AsNoTracking());
        var owners = scope.ViewOthers
            ? await db.Users.Where(u => visible.Any(p => p.OwnerId == u.UserId))
                .OrderBy(u => u.UserName).ThenBy(u => u.UserId)
                .Select(u => new LookupOption(u.UserId, u.UserName)).ToListAsync(cancellationToken)
            : [];
        var equipment = await visible.SelectMany(p => p.EquipmentConfigurations)
            .Select(e => new ProjectEquipmentPath(e.Level1Id, e.Level1Name, e.Level2Id, e.Level2Name,
                e.Level3Id, e.Level3Name, e.Level4Id, e.Level4Name))
            .Distinct().ToListAsync(cancellationToken);
        return new(owners, equipment);
    }

    private static IQueryable<Project> FilterBySearchMode(AlbDbContext db, IQueryable<Project> projects,
        ProjectSearchCriteria criteria)
    {
        if (criteria.Mode == ProjectSearchMode.OrganizationCity)
        {
            if (!string.IsNullOrWhiteSpace(criteria.Organization))
            {
                var name = DirectorySearch.ContainsPattern(criteria.Organization);
                projects = projects.Where(p => db.Clients.Any(c => c.Id == p.ClientId &&
                    c.Translations.Any(t => EF.Functions.ILike(t.Name!, name, LikeEscape))));
            }
            if (!string.IsNullOrWhiteSpace(criteria.City))
            {
                var city = DirectorySearch.ContainsPattern(criteria.City);
                projects = projects.Where(p => db.Clients.Any(c => c.Id == p.ClientId && c.Address != null &&
                    db.AddressObjectNames.Any(n => n.AddressObjectId == c.Address.CityId &&
                        EF.Functions.ILike(n.Name, city, LikeEscape))));
            }
            return projects;
        }

        if (criteria.Mode == ProjectSearchMode.Text || string.IsNullOrWhiteSpace(criteria.Text))
            return projects;
        if (criteria.Mode is ProjectSearchMode.Number or ProjectSearchMode.MixNumber)
        {
            if (!int.TryParse(criteria.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var number))
                throw new ProjectOperationException(ProjectResources.InvalidSearchNumber);
            var projectNumber = criteria.Mode == ProjectSearchMode.MixNumber ? number - MixNumberOffset : number;
            return projects.Where(p => p.ProjectNumber == projectNumber);
        }

        var pattern = DirectorySearch.ContainsPattern(criteria.Text);
        return criteria.Mode switch
        {
            ProjectSearchMode.Nickname => projects.Where(p => EF.Functions.ILike(p.Title!, pattern, LikeEscape)),
            ProjectSearchMode.Configuration => projects.Where(p => p.EquipmentConfigurations.Any(
                e => EF.Functions.ILike(e.Description!, pattern, LikeEscape))),
            ProjectSearchMode.SharkId => projects.Where(p => EF.Functions.ILike(p.SharkId!, pattern, LikeEscape)),
            _ => throw new ArgumentOutOfRangeException(nameof(criteria))
        };
    }

    private static IQueryable<Project> FilterByStatusAndEquipment(IQueryable<Project> projects, ProjectSearchCriteria criteria)
    {
        var status = criteria.Status;
        if (criteria.IncludeStandardStatuses)
        {
            // United включает обычные статусы и отдельно выбранный статус, в том числе Test или Pattern.
            projects = projects.Where(p => p.Status.HasValue &&
                (p.Status == status || (p.Status != ProjectStatus.Test && p.Status != ProjectStatus.Pattern)));
        }
        else if (status.HasValue)
            projects = projects.Where(p => p.Status == status);

        var equipment = criteria.Equipment;
        if (!equipment.IsEmpty)
        {
            projects = projects.Where(p => p.EquipmentConfigurations.Any(e =>
                (equipment.Level1 == null || e.Level1Id == equipment.Level1) &&
                (equipment.Level2 == null || e.Level2Id == equipment.Level2) &&
                (equipment.Level3 == null || e.Level3Id == equipment.Level3) &&
                (equipment.Level4 == null || e.Level4Id == equipment.Level4)));
        }
        return projects;
    }
}
