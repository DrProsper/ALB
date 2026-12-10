using ALB.Resources;
using Microsoft.AspNetCore.Components.Routing;

namespace ALB.Components.Prices;

public partial class PriceEditGuard
{
    [Inject] private IDialogService Dialogs { get; set; } = null!;

    [Parameter] public bool Dirty { get; set; }
    [Parameter] public bool Busy { get; set; }
    [Parameter, EditorRequired] public Func<Task<bool>> SaveChanges { get; set; } = null!;

    private async Task BeforeNavigationAsync(LocationChangingContext context)
    {
        if (Busy)
        {
            context.PreventNavigation();
            return;
        }

        if (!Dirty) return;

        var choice = await Dialogs.ShowMessageBoxAsync(MainResources.Confirmation, PriceResources.SaveBeforeLeaving,
            yesText: PriceResources.Save, noText: PriceResources.DiscardChanges, cancelText: PriceResources.Cancel);
        if (context.CancellationToken.IsCancellationRequested) return;
        if (choice is null || (choice == true && !await SaveChanges()))
            context.PreventNavigation();
    }
}
