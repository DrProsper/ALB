namespace ALB.Components.Projects;

internal static class ProjectRoutes
{
    public const string List = "/Projects";
    public const string New = List + "/New";
    private const string Drafts = List + "/Drafts";
    private const string Legacy = List + "/Legacy";
    public const string DraftPattern = Drafts + "/{DraftId:guid}";
    public const string LegacyPattern = Legacy + "/{LegacyId:int}";
    public const string ClientIdParameter = "ClientId";
    public const string ContactIdParameter = "ContactId";

    public static string Draft(Guid id) => $"{Drafts}/{id:D}";
    public static string Imported(int id) => FormattableString.Invariant($"{Legacy}/{id}");

    public static string NewForClient(Guid clientId, Guid? contactId)
    {
        var link = $"{New}?{ClientIdParameter}={clientId:D}";
        return contactId is { } id ? $"{link}&{ContactIdParameter}={id:D}" : link;
    }
}
