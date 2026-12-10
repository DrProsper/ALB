using System.Resources;

namespace ALB.Resources;

public static class AdminResources
{
    private static readonly ResourceManager ResourceManager = new(typeof(AdminResources));

    public static string Title => GetString(nameof(Title));
    public static string Roles => GetString(nameof(Roles));
    public static string RoleEditor => GetString(nameof(RoleEditor));
    public static string UserEditor => GetString(nameof(UserEditor));
    public static string AllUsers => GetString(nameof(AllUsers));
    public static string AddUser => GetString(nameof(AddUser));
    public static string EditUser => GetString(nameof(EditUser));
    public static string UsersWithRole => GetString(nameof(UsersWithRole));
    public static string AccountActive => GetString(nameof(AccountActive));
    public static string AccountDisabled => GetString(nameof(AccountDisabled));
    public static string DisableAccount => GetString(nameof(DisableAccount));
    public static string EnableAccount => GetString(nameof(EnableAccount));
    public static string CreateProfile => GetString(nameof(CreateProfile));
    public static string ProfileLinked => GetString(nameof(ProfileLinked));
    public static string ProfileMissing => GetString(nameof(ProfileMissing));
    public static string ProfileSaveFailed => GetString(nameof(ProfileSaveFailed));
    public static string UserProfileRequired => GetString(nameof(UserProfileRequired));
    public static string ProfileFieldsTooLong => GetString(nameof(ProfileFieldsTooLong));
    public static string PasswordChanged => GetString(nameof(PasswordChanged));
    public static string RoleInUse => GetString(nameof(RoleInUse));
    public static string BuiltInRole => GetString(nameof(BuiltInRole));
    public static string RolesChanged => GetString(nameof(RolesChanged));

    private static string GetString(string key) => ResourceManager.GetString(key) ?? key;
}
