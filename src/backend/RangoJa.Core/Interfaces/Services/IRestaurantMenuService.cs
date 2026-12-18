using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Services;

public interface IRestaurantMenuService
{
    Task<PaginatedResponse<RestaurantMenuResponse>> GetRestaurantMenusAsync(
        long restaurantId,
        RestaurantMenuFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantMenuResponse> GetRestaurantMenuAsync(
        long restaurantId,
        long id,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantMenuResponse> CreateRestaurantMenuAsync(
        long restaurantId,
        CreateRestaurantMenuRequest request,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantMenuResponse> UpdateRestaurantMenuAsync(
        long restaurantId,
        long id,
        UpdateRestaurantMenuRequest request,
        long callerUserId,
        CancellationToken cancellationToken);

    Task DeleteRestaurantMenuAsync(
        long restaurantId,
        long id,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantMenuResponse> GetActiveMenuAsync(
        long restaurantId,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantMenuResponse> ActivateMenuAsync(
        long restaurantId,
        long menuId,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<PaginatedResponse<RestaurantMenuItemResponse>> GetRestaurantMenuItemsAsync(
        long restaurantId,
        long menuId,
        RestaurantMenuItemFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantMenuItemResponse> GetRestaurantMenuItemAsync(
        long restaurantId,
        long menuId,
        long id,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantMenuItemResponse> CreateRestaurantMenuItemAsync(
        long restaurantId,
        long menuId,
        CreateRestaurantMenuItemRequest request,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantMenuItemResponse> UpdateRestaurantMenuItemAsync(
        long restaurantId,
        long menuId,
        long id,
        UpdateRestaurantMenuItemRequest request,
        long callerUserId,
        CancellationToken cancellationToken);

    Task DeleteRestaurantMenuItemAsync(
        long restaurantId,
        long menuId,
        long id,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RecipeResponse?> GetRecipeAsync(
        long restaurantId,
        long itemId,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RecipeResponse> CreateRecipeAsync(
        long restaurantId,
        long itemId,
        CreateRecipeRequest request,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RecipeResponse> UpdateRecipeAsync(
        long restaurantId,
        long itemId,
        UpdateRecipeRequest request,
        long callerUserId,
        CancellationToken cancellationToken);

    Task DeleteRecipeAsync(
        long restaurantId,
        long itemId,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<PaginatedResponse<CustomizationTypeResponse>> GetCustomizationTypesAsync(
        CustomizationTypeFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<CustomizationTypeResponse> GetCustomizationTypeAsync(
        long id,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<PaginatedResponse<RestaurantMenuItemResponse>> GetAvailableProductsAsync(
        long restaurantId,
        ProductFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<ProductDetailsResponse> GetProductDetailsAsync(
        long restaurantId,
        long productId,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<AvailableCustomizationResponse>> GetAvailableCustomizationsAsync(
        long restaurantId,
        long productId,
        long callerUserId,
        CancellationToken cancellationToken);
}
