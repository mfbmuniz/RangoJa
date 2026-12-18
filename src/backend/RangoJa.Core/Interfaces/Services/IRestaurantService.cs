using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Services;

public interface IRestaurantService
{
    Task<IReadOnlyList<RestaurantResponse>> GetAllAsync();
    Task<RestaurantResponse?> GetAsync(long id);
    Task<long> CreateAsync(CreateRestaurantRequest request);
    Task<bool> UpdateAsync(long id, UpdateRestaurantRequest request);
    Task<bool> DeleteAsync(long id);

    Task<PaginatedResponse<RestaurantResponse>> GetAvailableAsync(
        RestaurantFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<PaginatedResponse<RestaurantResponse>> GetMineAsync(
        RestaurantFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<RestaurantOwnerResponse>> GetOwnersAsync(
        long restaurantId,
        PaginationRequest filter,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantOwnerDetailsResponse> GetOwnerAsync(
        long restaurantId,
        long userId,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantOwnerResponse> AssignOwnerAsync(
        long restaurantId,
        AssignRestaurantOwnerRequest request,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<RestaurantEmployeeResponse>> GetEmployeesAsync(
        long restaurantId,
        PaginationRequest filter,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantEmployeeDetailsResponse> GetEmployeeAsync(
        long restaurantId,
        long userId,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantEmployeeResponse> AssignEmployeeAsync(
        long restaurantId,
        AssignRestaurantEmployeeRequest request,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantEmployeeDetailsResponse> CreateEmployeeAsync(
        long restaurantId,
        CreateRestaurantEmployeeUserRequest request,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantEmployeeDetailsResponse> UpdateEmployeeAsync(
        long restaurantId,
        long userId,
        UpdateRestaurantEmployeeRequest request,
        long callerUserId,
        CancellationToken cancellationToken);
}
