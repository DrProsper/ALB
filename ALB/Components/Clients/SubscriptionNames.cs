using ALB.DataModel.ClientModels;
using ALB.Resources;

namespace ALB.Components.Clients;

internal static class SubscriptionNames
{
    public static string Get(DirectorySubscriptionKind kind) => kind switch
    {
        DirectorySubscriptionKind.NewProject => DirectoryResources.SubscriptionNewProject,
        DirectorySubscriptionKind.OfferFixed => DirectoryResources.SubscriptionOfferFixed,
        DirectorySubscriptionKind.RequestConfirmed => DirectoryResources.SubscriptionRequestConfirmed,
        DirectorySubscriptionKind.ServiceAdded => DirectoryResources.SubscriptionServiceAdded,
        DirectorySubscriptionKind.ServiceChanged => DirectoryResources.SubscriptionServiceChanged,
        DirectorySubscriptionKind.CompetitorEquipmentChanged => DirectoryResources.SubscriptionEquipmentChanged,
        DirectorySubscriptionKind.ClientRenamed => DirectoryResources.SubscriptionClientRenamed,
        DirectorySubscriptionKind.ContactChanged => DirectoryResources.SubscriptionContactChanged,
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };
}
