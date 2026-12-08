using ALB.AppModel.Models.AddressModels;
using ALB.CommonLibrary;

namespace ALB.AppModel.Services
{
    public interface IAddressAppService
    {
        /// <summary>
        /// Список стран в формате <see cref="CountryListModel"/>
        /// </summary>
        /// <param name="options"></param>
        /// <returns></returns>
        Task<ListData<CountryListModel>> GetCountryListAsync(ListOptions options);

        Task<ListData<ListItem<Guid>>> GetRegionsListAsync(Guid? countryId, ListOptions options);
    }
}
