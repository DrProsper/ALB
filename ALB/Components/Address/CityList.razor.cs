using ALB.CommonLibrary;
using ALB.Components.Base;
using ALB.DataModel.AddressModels;
using ALB.Resources;

namespace ALB.Components.Address;

public partial class CityList
{
#nullable disable
    public BaseDataTable<ListItem<Guid>> CitiesTable { get; set; }
#nullable restore

    [Parameter] public Guid? CountryId { get; set; }
    [Parameter] public Guid? RegionId { get; set; }

    [Parameter] public ListItem<Guid>? SelectedCity { get; set; }
    [Parameter] public EventCallback<ListItem<Guid>> SelectedCityChanged { get; set; }
    protected override async Task OnParametersSetAsync()
    {
        if (CitiesTable != null)
        {
            await CitiesTable.Refresh();
        }
        await base.OnParametersSetAsync();
    }

    private async Task NewCity()
    {
        if (CountryId.GetValueOrDefault() == Guid.Empty)
        {
            await MessageService.Info(DirectoryResources.CityCountryRequired);
            return;
        }
        await OpenEditor(Guid.Empty);
    }

    private async Task EditCity()
    {
        if (SelectedCity != null)
        {
            await OpenEditor(SelectedCity.Id);
        }
    }

    private async Task OpenEditor(Guid id)
    {
        var param = new DialogParameters<CityEditor>
        {
            { x => x.Id, id },
            { x => x.CountryId, CountryId },
            { x => x.RegionId, RegionId }
        };

        var dialog = await DialogService.ShowAsync<CityEditor>(param);

        var result = await dialog.Result;
        if (!(result == null || result.Canceled || result.Data == null)) // Сохранили результат
        {
            City city = (City)result.Data;
            await CitiesTable.Refresh();
            var s = CitiesTable.Items?.FirstOrDefault(x => x != null && x.Id == city.Id);
            if (s != null)
            {
                await CitiesTable.SetSelectedItem(s);
            }
        }
    }

    private string SelectedRowClassFunc(ListItem<Guid> element, int rowNumber)
    {
        if (SelectedCity == null || SelectedCity.Id != element.Id)
        {
            return string.Empty;
        }
        return "selected";
    }

    private async Task<IEnumerable<ListItem<Guid>>> ReloadCities(ListOptions arg) =>
        await AddressService.CityListAsync(CountryId ??= Guid.Empty, RegionId, arg);

    private async Task<int> CalcCitiesCount(ListOptions arg) =>
        await AddressService.CityListCountAsync(CountryId ??= Guid.Empty, RegionId, arg);

    private async Task DeleteCity()
    {
        if (SelectedCity != null)
        {
            if (await MessageService.Confirm(
                    string.Format(MessagesResources.Confirm_to_delete__0_, SelectedCity.String)))
            {
                await AddressService.DeleteCityAsync(SelectedCity.Id);
                await CitiesTable.Refresh();
            }
        }
    }

    private async Task ChangeSelectedCity(ListItem<Guid> arg)
    {
        SelectedCity = arg;
        await SelectedCityChanged.InvokeAsync(arg);
    }
}
