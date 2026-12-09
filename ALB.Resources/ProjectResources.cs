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

    private static string GetString(string key) => ResourceManager.GetString(key) ?? key;
}
