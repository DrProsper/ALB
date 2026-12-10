namespace ALB.Components.Clients;

public partial class ContactsFind
{
    public const string PageRoute = "/Contacts";
    private const string ClientIdParameter = "ClientId";

    [SupplyParameterFromQuery(Name = ClientIdParameter)] private string? ClientId { get; set; }
    private Guid? FilterClientId => Guid.TryParse(ClientId, out var id) && id != Guid.Empty ? id : null;

    internal static string ForClient(Guid id) => $"{PageRoute}?{ClientIdParameter}={id:D}";
}
