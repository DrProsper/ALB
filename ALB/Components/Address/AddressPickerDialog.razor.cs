using ALB.AppModel.Models.AddressModels;
using ALB.DataModel.AddressModels;
using PostalAddress = ALB.DataModel.AddressModels.Address;
using ALB.Resources;
using System.Text.Encodings.Web;

namespace ALB.Components.Address;

public partial class AddressPickerDialog
{
    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = null!;
    [Parameter] public PostalAddress Original { get; set; } = new();

    private PostalAddress Draft { get; set; } = new();
    private AddressChoice? Country { get; set; }
    private AddressChoice? Region { get; set; }
    private AddressChoice? City { get; set; }
    private AddressChoice? Street { get; set; }
    private IReadOnlyList<AddressChoice> PostcodeCities { get; set; } = [];
    private string? Message { get; set; }

    protected override async Task OnInitializedAsync()
    {
        // Отмена не должна менять адрес в карточке организации.
        Draft = new PostalAddress
        {
            CountryId = Original.CountryId, RegionId = Original.RegionId, CityId = Original.CityId, StreetId = Original.StreetId,
            House = Original.House, ZipCode = Original.ZipCode, AddInfo = Original.AddInfo
        };
        Country = await AddressAppService.GetAddressChoiceAsync(AddressObjectType.Country, Draft.CountryId);
        Region = await AddressAppService.GetAddressChoiceAsync(AddressObjectType.Region, Draft.RegionId);
        City = await AddressAppService.GetAddressChoiceAsync(AddressObjectType.City, Draft.CityId);
        Street = await AddressAppService.GetAddressChoiceAsync(AddressObjectType.Street, Draft.StreetId);
    }

    private static string NameOf(AddressChoice? item) => item?.Name ?? string.Empty;

    private async Task<IEnumerable<AddressChoice>> FindCountryAsync(string? value, CancellationToken token) =>
        await AddressAppService.FindAddressChoicesAsync(AddressObjectType.Country, value, null, null, null, null, token);
    private async Task<IEnumerable<AddressChoice>> FindRegionAsync(string? value, CancellationToken token) =>
        await AddressAppService.FindAddressChoicesAsync(AddressObjectType.Region, value, Country?.Id, null, null, null, token);
    private async Task<IEnumerable<AddressChoice>> FindCityAsync(string? value, CancellationToken token) =>
        await AddressAppService.FindAddressChoicesAsync(AddressObjectType.City, value, Country?.Id, Region?.Id, null, null, token);
    private async Task<IEnumerable<AddressChoice>> FindStreetAsync(string? value, CancellationToken token) =>
        await AddressAppService.FindAddressChoicesAsync(AddressObjectType.Street, value, Country?.Id, Region?.Id, City?.Id, null, token);

    private Task ChangeCountryAsync(AddressChoice? value)
    {
        if (Country?.Id != value?.Id)
        {
            Country = value;
            Region = City = Street = null;
            PostcodeCities = [];
            Message = null;
        }
        return Task.CompletedTask;
    }

    private async Task ChangeRegionAsync(AddressChoice? value)
    {
        if (Region?.Id == value?.Id) return;
        Region = value;
        City = Street = null;
        PostcodeCities = [];
        Message = null;
        if (value is not null && Country?.Id != value.CountryId)
            Country = await AddressAppService.GetAddressChoiceAsync(AddressObjectType.Country, value.CountryId);
    }

    private async Task ChangeCityAsync(AddressChoice? value)
    {
        if (City?.Id == value?.Id) return;
        City = value;
        Street = null;
        PostcodeCities = [];
        Message = null;
        if (value is null) return;

        if (value.CountryId != Country?.Id)
            Country = await AddressAppService.GetAddressChoiceAsync(AddressObjectType.Country, value.CountryId);
        if (value.RegionId != Region?.Id)
            Region = await AddressAppService.GetAddressChoiceAsync(AddressObjectType.Region, value.RegionId);
        if (!string.IsNullOrWhiteSpace(value.Postcode) && value.Postcode != Draft.ZipCode &&
            (string.IsNullOrWhiteSpace(Draft.ZipCode) || await MessageService.Confirm(
                string.Format(DirectoryResources.ConfirmReplacePostcode, HtmlEncoder.Default.Encode(value.Postcode)))))
            Draft.ZipCode = value.Postcode;
    }

    private async Task ChangeStreetAsync(AddressChoice? value)
    {
        if (value is not null && City?.Id != value.CityId)
            await ChangeCityAsync(await AddressAppService.GetAddressChoiceAsync(AddressObjectType.City, value.CityId));
        Street = value;
    }

    private async Task FindByPostcodeAsync()
    {
        PostcodeCities = await AddressAppService.FindAddressChoicesAsync(AddressObjectType.City, null,
            Country?.Id, Region?.Id, null, Draft.ZipCode.Trim(), CancellationToken.None);
        if (PostcodeCities.Count == 1)
            await ChangeCityAsync(PostcodeCities[0]);
        else
            Message = PostcodeCities.Count == 0 ? DirectoryResources.PostcodeNotFound : DirectoryResources.SeveralCitiesForPostcode;
    }

    private void Apply()
    {
        Draft.CountryId = Country?.Id;
        Draft.RegionId = Region?.Id;
        Draft.CityId = City?.Id;
        Draft.StreetId = Street?.Id;
        Dialog.Close(DialogResult.Ok(new AddressSelection(Draft, Country?.PhoneCode, City?.PhoneCode)));
    }

    private void Cancel() => Dialog.Cancel();
}
