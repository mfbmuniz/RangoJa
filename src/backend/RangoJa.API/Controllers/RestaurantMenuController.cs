using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RangoJa.API.Authorization;
using RangoJa.API.Extensions;
using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Services;

namespace RangoJa.API.Controllers;

[ApiController]
[Route("api")]
public sealed class RestaurantMenuController : ControllerBase
{
    private readonly IRestaurantMenuService service;

    public RestaurantMenuController(IRestaurantMenuService service)
    {
        this.service = service;
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/menus")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(PaginatedResponse<RestaurantMenuResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<PaginatedResponse<RestaurantMenuResponse>>> GetRestaurantMenus(
        [FromRoute] long restaurantId,
        [FromQuery] RestaurantMenuFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await service.GetRestaurantMenusAsync(
            restaurantId,
            filter,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/menus/{id:long}")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(RestaurantMenuResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantMenuResponse>> GetRestaurantMenu(
        [FromRoute] long restaurantId,
        [FromRoute] long id,
        CancellationToken cancellationToken)
    {
        var result = await service.GetRestaurantMenuAsync(
            restaurantId,
            id,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpPost("~/api/restaurants/{restaurantId:long}/menus")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(RestaurantMenuResponse), 201)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantMenuResponse>> CreateRestaurantMenu(
        [FromRoute] long restaurantId,
        [FromBody] CreateRestaurantMenuRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateRestaurantMenuAsync(
            restaurantId,
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return StatusCode(201, result);
    }

    [HttpPut("~/api/restaurants/{restaurantId:long}/menus/{id:long}")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(RestaurantMenuResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantMenuResponse>> UpdateRestaurantMenu(
        [FromRoute] long restaurantId,
        [FromRoute] long id,
        [FromBody] UpdateRestaurantMenuRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateRestaurantMenuAsync(
            restaurantId,
            id,
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpDelete("~/api/restaurants/{restaurantId:long}/menus/{id:long}")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(204)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> DeleteRestaurantMenu(
        [FromRoute] long restaurantId,
        [FromRoute] long id,
        CancellationToken cancellationToken)
    {
        await service.DeleteRestaurantMenuAsync(
            restaurantId,
            id,
            User.GetRequiredUserId(),
            cancellationToken);
        return NoContent();
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/menus/active")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(RestaurantMenuResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantMenuResponse>> GetActiveMenu(
        [FromRoute] long restaurantId,
        CancellationToken cancellationToken)
    {
        var result = await service.GetActiveMenuAsync(
            restaurantId,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpPatch("~/api/restaurants/{restaurantId:long}/menus/{menuId:long}/activate")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(RestaurantMenuResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantMenuResponse>> ActivateMenu(
        [FromRoute] long restaurantId,
        [FromRoute] long menuId,
        CancellationToken cancellationToken)
    {
        var result = await service.ActivateMenuAsync(
            restaurantId,
            menuId,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/menus/{menuId:long}/items")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(PaginatedResponse<RestaurantMenuItemResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<PaginatedResponse<RestaurantMenuItemResponse>>> GetRestaurantMenuItems(
        [FromRoute] long restaurantId,
        [FromRoute] long menuId,
        [FromQuery] RestaurantMenuItemFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await service.GetRestaurantMenuItemsAsync(
            restaurantId,
            menuId,
            filter,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/menus/{menuId:long}/items/{id:long}")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(RestaurantMenuItemResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantMenuItemResponse>> GetRestaurantMenuItem(
        [FromRoute] long restaurantId,
        [FromRoute] long menuId,
        [FromRoute] long id,
        CancellationToken cancellationToken)
    {
        var result = await service.GetRestaurantMenuItemAsync(
            restaurantId,
            menuId,
            id,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpPost("~/api/restaurants/{restaurantId:long}/menus/{menuId:long}/items")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(RestaurantMenuItemResponse), 201)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantMenuItemResponse>> CreateRestaurantMenuItem(
        [FromRoute] long restaurantId,
        [FromRoute] long menuId,
        [FromBody] CreateRestaurantMenuItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateRestaurantMenuItemAsync(
            restaurantId,
            menuId,
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return StatusCode(201, result);
    }

    [HttpPut("~/api/restaurants/{restaurantId:long}/menus/{menuId:long}/items/{id:long}")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(RestaurantMenuItemResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantMenuItemResponse>> UpdateRestaurantMenuItem(
        [FromRoute] long restaurantId,
        [FromRoute] long menuId,
        [FromRoute] long id,
        [FromBody] UpdateRestaurantMenuItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateRestaurantMenuItemAsync(
            restaurantId,
            menuId,
            id,
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpDelete("~/api/restaurants/{restaurantId:long}/menus/{menuId:long}/items/{id:long}")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(204)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> DeleteRestaurantMenuItem(
        [FromRoute] long restaurantId,
        [FromRoute] long menuId,
        [FromRoute] long id,
        CancellationToken cancellationToken)
    {
        await service.DeleteRestaurantMenuItemAsync(
            restaurantId,
            menuId,
            id,
            User.GetRequiredUserId(),
            cancellationToken);
        return NoContent();
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/menu-items/{itemId:long}/recipe")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(RecipeResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RecipeResponse>> GetRecipe(
        [FromRoute] long restaurantId,
        [FromRoute] long itemId,
        CancellationToken cancellationToken)
    {
        var result = await service.GetRecipeAsync(
            restaurantId,
            itemId,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpPost("~/api/restaurants/{restaurantId:long}/menu-items/{itemId:long}/recipe")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(RecipeResponse), 201)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RecipeResponse>> CreateRecipe(
        [FromRoute] long restaurantId,
        [FromRoute] long itemId,
        [FromBody] CreateRecipeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateRecipeAsync(
            restaurantId,
            itemId,
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return StatusCode(201, result);
    }

    [HttpPut("~/api/restaurants/{restaurantId:long}/menu-items/{itemId:long}/recipe")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(RecipeResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RecipeResponse>> UpdateRecipe(
        [FromRoute] long restaurantId,
        [FromRoute] long itemId,
        [FromBody] UpdateRecipeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateRecipeAsync(
            restaurantId,
            itemId,
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpDelete("~/api/restaurants/{restaurantId:long}/menu-items/{itemId:long}/recipe")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(204)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> DeleteRecipe(
        [FromRoute] long restaurantId,
        [FromRoute] long itemId,
        CancellationToken cancellationToken)
    {
        await service.DeleteRecipeAsync(
            restaurantId,
            itemId,
            User.GetRequiredUserId(),
            cancellationToken);
        return NoContent();
    }

    [HttpGet("~/api/customization-types")]
    [Authorize]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(PaginatedResponse<CustomizationTypeResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<PaginatedResponse<CustomizationTypeResponse>>> GetCustomizationTypes(
        [FromQuery] CustomizationTypeFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await service.GetCustomizationTypesAsync(
            filter,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/customization-types/{id:long}")]
    [Authorize]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(CustomizationTypeResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<CustomizationTypeResponse>> GetCustomizationType(
        [FromRoute] long id,
        CancellationToken cancellationToken)
    {
        var result = await service.GetCustomizationTypeAsync(
            id,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/products")]
    [Authorize]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(PaginatedResponse<RestaurantMenuItemResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<PaginatedResponse<RestaurantMenuItemResponse>>> GetAvailableProducts(
        [FromRoute] long restaurantId,
        [FromQuery] ProductFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAvailableProductsAsync(
            restaurantId,
            filter,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/products/{productId:long}")]
    [Authorize]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(ProductDetailsResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<ProductDetailsResponse>> GetProductDetails(
        [FromRoute] long restaurantId,
        [FromRoute] long productId,
        CancellationToken cancellationToken)
    {
        var result = await service.GetProductDetailsAsync(
            restaurantId,
            productId,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/products/{productId:long}/available-customizations")]
    [Authorize]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(IReadOnlyList<AvailableCustomizationResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<IReadOnlyList<AvailableCustomizationResponse>>> GetAvailableCustomizations(
        [FromRoute] long restaurantId,
        [FromRoute] long productId,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAvailableCustomizationsAsync(
            restaurantId,
            productId,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }
}

