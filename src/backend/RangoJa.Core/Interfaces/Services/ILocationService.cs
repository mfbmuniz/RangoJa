using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Services;

public interface ILocationService
{
    Task<IReadOnlyList<CountryResponse>> GetCountryAsync();
    Task<long> CreateCountryAsync(CreateCountryRequest request);
    Task<bool> UpdateCountryAsync(long id, UpdateCountryRequest request);
    Task<bool> DeleteCountryAsync(long id);
    Task<IReadOnlyList<StateResponse>> GetStateAsync(long? parentId);
    Task<long> CreateStateAsync(CreateStateRequest request);
    Task<bool> UpdateStateAsync(long id, UpdateStateRequest request);
    Task<bool> DeleteStateAsync(long id);
    Task<IReadOnlyList<CityResponse>> GetCityAsync(long? parentId);
    Task<long> CreateCityAsync(CreateCityRequest request);
    Task<bool> UpdateCityAsync(long id, UpdateCityRequest request);
    Task<bool> DeleteCityAsync(long id);
}
