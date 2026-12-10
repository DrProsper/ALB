using ALB.AppModel.Models.ClientModels;
using ALB.DataModel.ClientModels;
using ALB.IdentityModel.Services;
using ALB.Resources;

namespace ALB.Components.Clients;

public partial class ClientSubscriptionsDialog
{
    [Parameter] public Guid ClientId { get; set; }
    private IReadOnlyList<SubscriptionRow> Rows = [];
    private IReadOnlyList<LookupOption> Staff = [];
    private Guid? Id, Recipient, Actor;
    private DirectorySubscriptionKind Kind;
    private bool CanAssign, Editing;

    protected override async Task LoadAsync()
    {
        var principal = await Directory.GetPrincipalAsync();
        CanAssign = DirectoryRights.Allows(principal, DirectoryRights.AssignSubscriptions);
        Actor = (await CurrentUser.GetUserAsync())?.UserId;
        Staff = await Directory.GetStaffAsync();
        await ReloadAsync();
    }
    private async Task ReloadAsync() => Rows = await Directory.GetSubscriptionsAsync(ClientId);
    private void Edit(SubscriptionRow? row)
    {
        Id = row?.Id; Recipient = row?.RecipientId ?? Actor;
        Kind = row?.Kind ?? DirectorySubscriptionKind.ContactChanged; Editing = true;
    }
    private Task SaveAsync() => RunAsync(async () =>
    {
        await Directory.SaveSubscriptionAsync(ClientId, Id, Recipient!.Value, Kind);
        Editing = false;
        await ReloadAsync();
    });
    private Task DeleteAsync(SubscriptionRow row) => RunAsync(async () =>
    {
        if (!await MessageService.Confirm(string.Format(MessagesResources.Confirm_to_delete__0_, SubscriptionNames.Get(row.Kind)))) return;
        await Directory.RemoveSubscriptionAsync(row.Id);
        Editing = false;
        await ReloadAsync();
    });
}
