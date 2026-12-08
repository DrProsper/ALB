using ALB.AppModel.Models.Base;

using Microsoft.AspNetCore.Authorization;

using System.ComponentModel;

namespace ALB.Components.Base;

[Authorize]
//[Authorize(Roles = "Administration, Sales")]
public partial class BaseFind<TClass> : IAsyncDisposable where TClass : IBaseListConditions, INotifyPropertyChanged, new()
{
    [Parameter] public TClass Conditions { get; set; } = new();

    [Parameter] public string ListUrl { get; set; } = nameof(TClass) + "List";
    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public string Title { get; set; } = String.Empty;

    [Parameter] public int Elevation { get; set; } = 6;

    /// <summary>
    /// Перед открытием списка удаляет из LocalStorage <see cref="PagerKey"/>+<see cref="AppOptions.PagerSuffix"/>
    /// </summary>
    [Parameter] public string PagerKey { get; set; } = nameof(TClass);

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            Conditions.PropertyChanged += Conditions_PropertyChanged;
            //Log.LogError("BaseFind Conditions.PropertyChanged +=");
        }
        await base.OnAfterRenderAsync(firstRender);
    }

    private void Conditions_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (Conditions.IsNotifySuspended) return;

        Task.Run(async () => await LocalStorage.SetAsync(Conditions));
        //Log.LogWarning($"BaseFind PropertyChanged fired! {e.PropertyName}");
    }

    private async Task ShowList()
    {
        await LocalStorage.DeleteAsync(PagerKey + AppOptions.PagerSuffix);
        NavigationManager.NavigateTo($"/{ListUrl}");
    }

    private async Task ClearConditions()
    {
        await LocalStorage.DeleteAsync(typeof(TClass).Name);
        Conditions.Clear();
    }

    ValueTask IAsyncDisposable.DisposeAsync()
    {
        Conditions.PropertyChanged -= Conditions_PropertyChanged;
        //Log.LogError("Conditions.PropertyChanged -= Conditions_PropertyChanged;");

        return ValueTask.CompletedTask;
    }
}
