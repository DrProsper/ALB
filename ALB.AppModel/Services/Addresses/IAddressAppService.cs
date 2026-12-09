using ALB.AppModel.Models.AddressModels;
using ALB.CommonLibrary;
using ALB.DataModel.AddressModels;

namespace ALB.AppModel.Services.Addresses
{
    public interface IAddressAppService
    {
        /// <summary>
        /// Список стран в формате <see cref="CountryListModel"/>
        /// </summary>
        /// <param name="options"></param>
        /// <returns></returns>
        Task<ListData<CountryListModel>> GetCountryListAsync(ListOptions options, CancellationToken cancellationToken = default);
        Task<CountryListModel?> GetDefaultCountryAsync(CancellationToken cancellationToken = default);

        Task<ListData<ListItem<Guid>>> GetRegionsListAsync(Guid? countryId, ListOptions options);

        Task<ListData<StreetListRow>> GetStreetsAsync(Guid cityId, string? search, bool showDeleted,
            ListOptions options, CancellationToken cancellationToken = default);

        Task<StreetDraft?> LoadStreetAsync(Guid cityId, Guid? streetId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ListItem<Guid>>> GetStreetTypesAsync(CancellationToken cancellationToken = default);

        Task<Guid> SaveStreetAsync(StreetDraft draft, CancellationToken cancellationToken = default);

        Task SetStreetDeletedAsync(Guid id, bool deleted, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<AddressChoice>> FindAddressChoicesAsync(AddressObjectType kind, string? search,
            Guid? countryId, Guid? regionId, Guid? cityId, string? postcode, CancellationToken cancellationToken);

        Task<AddressChoice?> GetAddressChoiceAsync(AddressObjectType kind, Guid? id, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<AddressText>> BuildAddressTextsAsync(Address address);
    }
}
