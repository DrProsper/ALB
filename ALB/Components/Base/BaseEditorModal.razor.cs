using ALB.AppModel.Models.Base;
using ALB.AppModel.Services.Diagnostics;
using ALB.AppModel.Services.Storage;
using ALB.DataModel.Base;
using ALB.Resources;
using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel;

namespace ALB.Components.Base;

public partial class BaseEditorModal<TValue> : IAsyncDisposable
    where TValue : BaseDbObject, ICreatable<TValue>, new()
{
#nullable disable
    [CascadingParameter] public IMudDialogInstance MudDialog { get; set; }
    [Parameter] public Guid EditId { get; set; }
    [Parameter] public BaseEditModel<TValue> EditModel { get; set; }
    [Parameter] public EventCallback SetPropertyChanged { get; set; }
    private EditForm EditFrm { get; set; }
#nullable restore
    [Parameter] public RenderFragment? ChildContent { get; set; }

    [Parameter] public EventCallback<TValue> LoadDataFromStorage { get; set; }
    [Parameter] public EventCallback<Guid> LoadDataFromId { get; set; }
    //[Parameter] public ValidationMode ValidationMode { get; set; } = ValidationMode.Manual;
    [Parameter] public bool ShowValidationSummary { get; set; }
    [Parameter] public bool HideAuthorOwnerBlock { get; set; }
    [Parameter] public string Class { get; set; } = String.Empty;

    //private Validations? Validations { get; set; }
    //private ToastParameters ToastParameters { get; set; } = new();
    private bool GoBack { get; set; } = true;
    private bool Loading { get; set; } = true;

    private LocalStorageResult<TValue?> LocalStorageResult { get; set; } = new();

    protected override async Task OnInitializedAsync()
    {
        LocalStorageResult = await LocalStorage.GetAsync<TValue?>(typeof(TValue).Name);
        // Имеем несохраненные данные
        if (LocalStorageResult.Success)
        {
            var isConfirmed = await LocalStorage.GetAsync<bool>(typeof(TValue).Name + "Confirm");

            // Продолжать редактирование без вопроса или спросить
            if (isConfirmed.Value || await ConfirmContinueEditing())
            {
                await EditModel.LoadStorageDataAsync(LocalStorageResult.Value);

                // Дополнительные действия при загрузке из хранилища
                //await LoadDataFromStorage.InvokeAsync(LocalStorageResult.Value);

                if (EditModel != null)
                {
                    EditModel.Data.PropertyChanged += PropertyChanged;
                    await SetPropertyChanged.InvokeAsync();
                    EditModel.IsDirty = true;
                }
                Loading = false;
                Log.LogWarning("Loading = false");
                // Отдельно StateHasChanged для диалога
                // Иначе не перерисовывается Title
                StateHasChanged();
                MudDialog.StateHasChanged();
                return;
            }
        }

        await EditModel?.LoadDataAsync(EditId)!;
        //await LoadDataFromId.InvokeAsync(EditId);

        if (EditModel != null)
        {
            if (EditModel.Error.Number > 0)
            {
                await ErrorService.Show(EditModel.Error);
                //NavigationManager.NavigateTo("/404/", false, true);
                return;
            }
            EditModel.Data.PropertyChanged += PropertyChanged;
            await SetPropertyChanged.InvokeAsync();

            Loading = false;
            StateHasChanged();
        }

        await base.OnInitializedAsync();
    }

    private async Task<bool> ConfirmContinueEditing()
    {
        string message = string.Format(MessagesResources.Document_not_saved) +
                         MessagesResources.Continue_editing_;

        var result = await MessageService.Confirm(message);
        return result;

    }

    private async Task CloseClickAsync()
    {
        GoBack = true;

        if (EditModel is { IsDirty: true })
        {
            if (!await MessageService.Confirm(MessagesResources.Close_document_and_cancel_changes))
            {
                GoBack = false;
                return;
            }

            await CancelOnClickAsync();
        }
    }

    private async Task SaveTempDataAsync()
    {
        if (EditModel != null)
        {
            await LocalStorage.SetAsync(typeof(TValue).Name, EditModel.Data);
            EditModel.IsDirty = true;

            // ! Важно, т.к. предупреждение отменяется только при переходе по внешним ссылкам.
            await DeleteConfirmStateAsync();
            StateHasChanged();
        }
    }

    private async Task DeleteTempDataAsync()
    {
        await LocalStorage.DeleteAsync(typeof(TValue).Name);
        await DeleteConfirmStateAsync();
    }

    public async Task TrySaveChangesAsync()
    {
        if (await MessageService.Confirm(MainResources.Save_changes, AppOptions.Name))
        {
            await SaveDataClickAsync();
        }
        else
        {
            await CancelOnClickAsync();
        }
    }

    private async Task SaveDataClickAsync()
    {
        if (EditModel is { IsDirty: true })
        {
            if (EditFrm.EditContext != null && !(EditFrm.EditContext.Validate()))
            {
                await MessageService.Info(ErrorMessagesResources.Data_validation_failed);
                return;
            }

            if (await EditModel.SaveChangesAsync())
            {
                await DeleteTempDataAsync();
                EditModel.IsDirty = false;
                MudDialog?.Close(DialogResult.Ok(EditModel.Data));
            }
            else
            {
                MarkupString markup = new MarkupString(ErrorMessagesResources.Error_saving_document);
                await MessageService.Error(markup, AppOptions.Name);
            }
        }
    }

    private async Task CancelOnClickAsync()
    {
        if (EditModel != null)
        {
            await EditModel.UndoChangesAsync();
            await DeleteTempDataAsync();
            EditModel.IsDirty = false;
            MudDialog?.Cancel();
        }

        StateHasChanged();
    }

    public ValueTask DisposeAsync()
    {
        if (EditModel != null)
        {
            EditModel.Data.PropertyChanged -= PropertyChanged;
        }
        GC.SuppressFinalize(this);
        return default;
    }

    public void PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        EditModel.IsDirty = true;
        Task.Run(async () => await SaveTempDataAsync());
        MudDialog.StateHasChanged();
    }

    public async Task SetConfirmStateAsync()
    {
        await LocalStorage.SetAsync(typeof(TValue).Name + "Confirm", true);
    }

    private async Task DeleteConfirmStateAsync()
    {
        await LocalStorage.DeleteAsync(typeof(TValue).Name + "Confirm");
    }

    private void OnValidSubmit(EditContext obj)
    {
        StateHasChanged();
    }
}
