using System.Resources;

namespace ALB.Resources;

public static class ProjectResources
{
    private static readonly ResourceManager ResourceManager = new(typeof(ProjectResources));

    public static string SearchHint => GetString(nameof(SearchHint));
    public static string LegacyProject => GetString(nameof(LegacyProject));
    public static string LegacyReadOnly => GetString(nameof(LegacyReadOnly));
    public static string Owner => GetString(nameof(Owner));
    public static string InvalidParticipants => GetString(nameof(InvalidParticipants));
    public static string LoadFailed => GetString(nameof(LoadFailed));
    public static string BackToProjects => GetString(nameof(BackToProjects));
    public static string SelectParticipants => GetString(nameof(SelectParticipants));
    public static string CreateOnly => GetString(nameof(CreateOnly));
    public static string SearchMode => GetString(nameof(SearchMode));
    public static string QuickSearch => GetString(nameof(QuickSearch));
    public static string Nickname => GetString(nameof(Nickname));
    public static string Configuration => GetString(nameof(Configuration));
    public static string OrganizationCity => GetString(nameof(OrganizationCity));
    public static string MixNumber => GetString(nameof(MixNumber));
    public static string SharkId => GetString(nameof(SharkId));
    public static string DateFrom => GetString(nameof(DateFrom));
    public static string DateTo => GetString(nameof(DateTo));
    public static string AnyStatus => GetString(nameof(AnyStatus));
    public static string IncludeStandardStatuses => GetString(nameof(IncludeStandardStatuses));
    public static string InvalidSearchNumber => GetString(nameof(InvalidSearchNumber));
    public static string InvalidDateRange => GetString(nameof(InvalidDateRange));
    public static string EquipmentLevel => GetString(nameof(EquipmentLevel));
    public static string TwoYears => GetString(nameof(TwoYears));

    public static string StatusLabel(string status) => GetString("Status" + status);

    private static string GetString(string key) => ResourceManager.GetString(key) ?? key;
}
