using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Core.Interfaces.Services;
using RangoJa.Domain.Entities;
using RangoJa.Domain.Enums;
using System.Data;

namespace RangoJa.Core.Services;

public sealed class RestaurantMenuService : IRestaurantMenuService
{
    private readonly IRestaurantMenuRepository _menus;
    private readonly IRestaurantRepository _restaurants;
    private readonly IRestaurantAccessRepository _access;
    private readonly IRestaurantMenuItemRepository _menuItems;
    private readonly ICustomizationTypesRepository _customizationTypeRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICustomizationTypeItemsRepository _customizationTypeItemsRepository;
    private readonly IRestaurantInventoryRepository _inventoryRepository;
    private readonly IRecipeItemRepository _recipeItemsRepository;
    //private readonly IRestaurantMenuItemCustomizationRepository _menuItemCustomizations;

    private readonly IUnitOfWork _work;

    public RestaurantMenuService(
        IRestaurantMenuRepository menus,
        IRestaurantRepository restaurants,
        IRestaurantAccessRepository access,
        IUnitOfWork work,
        IRestaurantMenuItemRepository menuItemRepository,
        ICustomizationTypeItemsRepository customizationTypeItemsRepository,
        ICustomizationTypesRepository customizationTypesRepository,
        ICategoryRepository categoryRepository,
        IRestaurantInventoryRepository inventoryRepository,
        IRecipeItemRepository recipeItemsRepository)
    {
        _menus = menus;
        _restaurants = restaurants;
        _access = access;
        _work = work;
        _menuItems = menuItemRepository;
        _customizationTypeItemsRepository = customizationTypeItemsRepository;
        _customizationTypeRepository = customizationTypesRepository;
        _categoryRepository = categoryRepository;
        _inventoryRepository = inventoryRepository;
        _recipeItemsRepository = recipeItemsRepository;
    }

    public async Task<PaginatedResponse<RestaurantMenuResponse>> GetRestaurantMenusAsync(
        long restaurantId,
        RestaurantMenuFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, cancellationToken);
        return await _menus.SearchAsync(restaurantId, filter, cancellationToken);
    }

    public async Task<RestaurantMenuResponse> GetRestaurantMenuAsync(
        long restaurantId,
        long id,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, cancellationToken);
        return Map(await GetMenuAsync(restaurantId, id, cancellationToken));
    }

    public async Task<RestaurantMenuResponse> CreateRestaurantMenuAsync(
        long restaurantId,
        CreateRestaurantMenuRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, cancellationToken);
        Validate(request.Name, request.StartMenuDate, request.EndMenuDate);

        var menu = new RestaurantMenu
        {
            RestaurantId = restaurantId,
            Name = request.Name.Trim(),
            Description = request.Description,
            StartMenuDate = request.StartMenuDate,
            EndMenuDate = request.EndMenuDate,
            MenuStatus = MenuStatus.Deactivated
        };

        _menus.Insert(menu);
        await _work.SaveAsync();
        return Map(menu);
    }

    public async Task<RestaurantMenuResponse> UpdateRestaurantMenuAsync(
        long restaurantId,
        long id,
        UpdateRestaurantMenuRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, cancellationToken);
        Validate(request.Name, request.StartMenuDate, request.EndMenuDate);
        var menu = await GetMenuAsync(restaurantId, id, cancellationToken);
        menu.Name = request.Name.Trim();
        menu.Description = request.Description;
        menu.StartMenuDate = request.StartMenuDate;
        menu.EndMenuDate = request.EndMenuDate;
        _menus.Update(menu);
        await _work.SaveAsync();
        return Map(menu);
    }

    public async Task DeleteRestaurantMenuAsync(
        long restaurantId,
        long id,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, cancellationToken);
        var menu = await GetMenuAsync(restaurantId, id, cancellationToken);
        if (menu.MenuStatus == MenuStatus.Activated)
        {
            throw new InvalidOperationException("Desative o cardápio antes de excluí-lo.");
        }

        _menus.SoftDelete(menu);
        await _work.SaveAsync();
    }

    public async Task<RestaurantMenuResponse> GetActiveMenuAsync(
        long restaurantId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, cancellationToken);
        var menu = await _menus.GetActiveAsync(restaurantId, cancellationToken);
        if (menu is null)
        {
            throw new KeyNotFoundException("Nenhum cardápio ativo encontrado.");
        }

        return Map(menu);
    }

    public async Task<RestaurantMenuResponse> ActivateMenuAsync(
        long restaurantId,
        long menuId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, cancellationToken);
        var menu = await GetMenuAsync(restaurantId, menuId, cancellationToken);
        if (menu.MenuStatus == MenuStatus.Activated)
        {
            return Map(menu);
        }

        return await _work.ExecuteAsync(async () =>
        {
            var previous = await _menus.GetActiveAsync(restaurantId, cancellationToken);
            if (previous is not null)
            {
                previous.MenuStatus = MenuStatus.Deactivated;
                _menus.Update(previous);
                await _work.SaveAsync();
            }

            menu.MenuStatus = MenuStatus.Activated;
            _menus.Update(menu);
            await _work.SaveAsync();
            return Map(menu);
        });
    }

    public Task<PaginatedResponse<RestaurantMenuItemResponse>> GetRestaurantMenuItemsAsync(
        long restaurantId,
        long menuId,
        RestaurantMenuItemFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        return GetMenuItemsAsync(restaurantId, menuId, filter, callerUserId, cancellationToken);
    }

    private async Task<PaginatedResponse<RestaurantMenuItemResponse>> GetMenuItemsAsync(
        long restaurantId, long menuId, RestaurantMenuItemFilterRequest filter,
        long callerUserId, CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, cancellationToken);
        await GetMenuAsync(restaurantId, menuId, cancellationToken);

        var items = (await _menuItems.GetAllAsync(cancellationToken: cancellationToken))
            .Where(item => item.RestaurantMenuId == menuId);

        if (!string.IsNullOrWhiteSpace(filter.Name))
            items = items.Where(item => item.Name.Contains(filter.Name.Trim(), StringComparison.OrdinalIgnoreCase));
        if (filter.CategoryId.HasValue)
            items = items.Where(item => item.CategoryId == filter.CategoryId.Value);
        if (filter.Type.HasValue)
            items = items.Where(item => item.Type == filter.Type.Value);
        if (filter.ActiveItem.HasValue)
            items = items.Where(item => item.ActiveItem == filter.ActiveItem.Value);
        if (filter.IsAvailable.HasValue)
            items = items.Where(item => item.IsAvailable == filter.IsAvailable.Value);

        return await PageItemsAsync(items, filter, cancellationToken);
    }

    public Task<RestaurantMenuItemResponse> GetRestaurantMenuItemAsync(
        long restaurantId,
        long menuId,
        long id,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        return GetMenuItemAsync(restaurantId, menuId, id, callerUserId, cancellationToken);
    }

    private async Task<RestaurantMenuItemResponse> GetMenuItemAsync(
        long restaurantId, long menuId, long id, long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, cancellationToken);
        await GetMenuAsync(restaurantId, menuId, cancellationToken);
        var item = await GetItemAsync(menuId, id, cancellationToken);
        return await MapItemAsync(item, cancellationToken);
    }

    public async Task<RestaurantMenuItemResponse> CreateRestaurantMenuItemAsync(long restaurantId,long menuId,CreateRestaurantMenuItemRequest request,long callerUserId,CancellationToken cancellationToken)
    {
        // Verifica se o restaurante existe.
        var restaurant = await _restaurants.GetByIdAsync(
            restaurantId,
            cancellationToken: cancellationToken);

        if (restaurant is null)
            throw new KeyNotFoundException("Restaurante não encontrado.");

        // Verifica se o restaurante está ativo.
        if (restaurant.RestaurantStatus != RestaurantStatus.Active)
            throw new InvalidOperationException("O restaurante está inativo.");

        // Verifica se o usuário possui autorização.
        await ValidateRestaurantAccessAsync(
            restaurantId,
            callerUserId,
            cancellationToken);

        // Verifica se o cardápio existe e pertence ao restaurante.
        await GetMenuAsync(
            restaurantId,
            menuId,
            cancellationToken);

        // Verifica se a categoria existe, quando informada.
        if (request.CategoryId is long categoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(
                categoryId,
                cancellationToken: cancellationToken);

            if (category is null)
                throw new KeyNotFoundException("Categoria não encontrada.");
        }

        // Verifica se o inventário existe e pertence ao restaurante.
        if (request.InventoryId is long inventoryId)
        {
            var inventory = await _inventoryRepository.GetByIdAsync(
                inventoryId,
                cancellationToken: cancellationToken);

            if (inventory is null)
                throw new KeyNotFoundException("Inventário não encontrado.");

            if (inventory.RestaurantId != restaurantId)
                throw new InvalidOperationException(
                    "O inventário informado não pertence ao restaurante.");
        }

        // Remove possíveis IDs duplicados.
        var customizationTypeIds = (request.CustomizationTypeIds ?? [])
            .Distinct()
            .ToList();

        // Valida os tipos de customização.
        if (customizationTypeIds.Count > 0)
        {
            var customizationTypes =
                await _customizationTypeRepository.GetCustomizationTypesAsync(
                    customizationTypeIds,
                    cancellationToken);

            var existingIds = customizationTypes
                .Select(ct => ct.Id)
                .ToHashSet();

            if (!existingIds.SetEquals(customizationTypeIds))
            {
                throw new KeyNotFoundException(
                    "Um ou mais tipos de customização não foram encontrados.");
            }
        }

        var createdAt = DateTime.UtcNow;

        // Cria a entidade.
        var newMenuItem = new RestaurantMenuItem
        {
            RestaurantMenuId = menuId,
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            IsAvailable = request.IsAvailable,
            ActiveItem = false,
            CategoryId = request.CategoryId,
            CreatedAt = createdAt,
            DeletedAt = null,
            ModifiedAt = null,
            Ingredients = request.Ingredients,
            InventoryId = request.InventoryId,
            NutritionalInformation = request.NutritionalInformation,
            PreparationTimeMinutes = request.PreparationTimeMinutes,
            ShowOnMenuInitialPage = request.ShowOnMenuInitialPage,
            Type = request.Type,

            CustomizationTypeItems = customizationTypeIds
                .Select(customizationTypeId => new CustomizationTypeItem
                {
                    CustomizationTypeId = customizationTypeId,
                    CreatedAt = createdAt,
                    ModifiedAt = null,
                    DeletedAt = null
                })
                .ToList()
        };

        // Adiciona a entidade e seus relacionamentos.
        _menuItems.Insert(newMenuItem);
        await _work.SaveAsync();
        // Monta o DTO de resposta.
        return Map(newMenuItem);
    }

    private Task ValidateRestaurantAccessAsync(
        long restaurantId, long callerUserId, CancellationToken cancellationToken)
    {
        return RequireAccessAsync(restaurantId, callerUserId, cancellationToken);
    }

    public async Task<RestaurantMenuItemResponse> UpdateRestaurantMenuItemAsync(
        long restaurantId,
        long menuId,
        long id,
        UpdateRestaurantMenuItemRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, cancellationToken);
        await GetMenuAsync(restaurantId, menuId, cancellationToken);
        var item = await GetItemAsync(menuId, id, cancellationToken);

        if (request.CategoryId > 0 && await _categoryRepository.GetByIdAsync(
                request.CategoryId, cancellationToken: cancellationToken) is null)
            throw new KeyNotFoundException("Categoria não encontrada.");
        if (request.InventoryId is long inventoryId)
        {
            var inventory = await _inventoryRepository.GetByIdAsync(
                inventoryId, cancellationToken: cancellationToken);
            if (inventory is null || inventory.RestaurantId != restaurantId)
                throw new KeyNotFoundException("Inventário do restaurante não encontrado.");
        }

        var typeIds = request.CustomizationTypeIds.Distinct().ToList();
        if (typeIds.Count > 0)
            await _customizationTypeRepository.GetCustomizationTypesAsync(typeIds, cancellationToken);

        return await _work.ExecuteAsync(async () =>
        {
            item.CategoryId = request.CategoryId;
            item.InventoryId = request.InventoryId;
            item.Name = request.Name.Trim();
            item.Description = request.Description;
            item.Price = request.Price;
            item.PreparationTimeMinutes = request.PreparationTimeMinutes;
            item.IsAvailable = request.IsAvailable;
            item.NutritionalInformation = request.NutritionalInformation;
            item.ShowOnMenuInitialPage = request.ShowOnMenuInitialPage;
            item.ActiveItem = request.ActiveItem;
            item.Type = request.Type;
            item.Ingredients = request.Ingredients;
            _menuItems.Update(item);

            var current = (await _customizationTypeItemsRepository.GetAllAsync(
                    cancellationToken: cancellationToken))
                .Where(link => link.RestaurantMenuItemId == id).ToList();
            foreach (var link in current.Where(link => !typeIds.Contains(link.CustomizationTypeId)))
                _customizationTypeItemsRepository.SoftDelete(link);
            foreach (var typeId in typeIds.Where(typeId => current.All(link => link.CustomizationTypeId != typeId)))
                _customizationTypeItemsRepository.Insert(new CustomizationTypeItem
                {
                    RestaurantMenuItemId = id,
                    CustomizationTypeId = typeId
                });

            await _work.SaveAsync();
            return await MapItemAsync(item, cancellationToken);
        });
    }

    public async Task DeleteRestaurantMenuItemAsync(
        long restaurantId,
        long menuId,
        long id,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, cancellationToken);
        await GetMenuAsync(restaurantId, menuId, cancellationToken);
        var item = await GetItemAsync(menuId, id, cancellationToken);
        _menuItems.SoftDelete(item);
        await _work.SaveAsync();
    }

    public async Task<RecipeResponse?> GetRecipeAsync(
        long restaurantId,
        long itemId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, cancellationToken);
        var item = await GetRestaurantItemAsync(restaurantId, itemId, cancellationToken);
        var ingredients = (await _recipeItemsRepository.GetAllAsync(
                cancellationToken: cancellationToken))
            .Where(recipeItem => recipeItem.MenuItemId == item.Id).ToList();
        return ingredients.Count == 0 ? null : Map(itemId, ingredients);
    }

    public async Task<RecipeResponse> CreateRecipeAsync(
        long restaurantId,
        long itemId,
        CreateRecipeRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        // Verifica se o restaurante existe.
        var restaurant = await _restaurants.GetByIdAsync(
            restaurantId,
            cancellationToken: cancellationToken);

        if (restaurant is null)
            throw new KeyNotFoundException("Restaurante não encontrado.");

        // Verifica se o usuário possui autorização.
        await ValidateRestaurantAccessAsync(
            restaurantId,
            callerUserId,
            cancellationToken);

        // Verifica se o item proprietário da receita existe.
        var menuItem = await _menuItems.GetByIdAsync(
            itemId,
            cancellationToken: cancellationToken);

        if (menuItem is null)
            throw new KeyNotFoundException("Item do cardápio não encontrado.");

        // Verifica se o item pertence ao restaurante.
        await GetMenuAsync(
            restaurantId,
            menuItem.RestaurantMenuId,
            cancellationToken);

        // Verifica se o item pode possuir uma receita.
        if (menuItem.Type == MenuItemType.CustomizationItem || menuItem.Type == MenuItemType.Ingredient)
            throw new InvalidOperationException(
                "Um ingrediente não pode possuir uma receita.");

        // Verifica se foram informados ingredientes.
        if (request.Ingredients is null || request.Ingredients.Count == 0)
            throw new ArgumentException(
                "A receita deve possuir pelo menos um ingrediente.");

        if ((await _recipeItemsRepository.GetAllAsync(cancellationToken: cancellationToken))
            .Any(recipeItem => recipeItem.MenuItemId == itemId))
            throw new InvalidOperationException("Este item já possui uma receita.");

        if (request.Ingredients.Select(ingredient => ingredient.IngredientItemId)
            .Distinct().Count() != request.Ingredients.Count)
            throw new ArgumentException("A receita contém ingredientes duplicados.");

        var newRecipeItems = new List<RecipeItem>();

        var createdAt = DateTime.UtcNow;

        foreach (var ingredient in request.Ingredients)
        {
            // Verifica se a quantidade é válida.
            if (ingredient.Quantity <= 0)
                throw new ArgumentException(
                    "A quantidade do ingrediente deve ser maior que zero.");

            // Verifica se o ingrediente existe.
            var ingredientMenuItem = await _menuItems.GetByIdAsync(
                ingredient.IngredientItemId,
                cancellationToken: cancellationToken);

            if (ingredientMenuItem is null)
            {
                throw new KeyNotFoundException(
                    $"Ingrediente {ingredient.IngredientItemId} não encontrado.");
            }

            // Verifica se o ingrediente pertence ao restaurante.
            await GetMenuAsync(
                restaurantId,
                ingredientMenuItem.RestaurantMenuId,
                cancellationToken);

            // Verifica se o item informado é realmente um ingrediente.
            if (ingredientMenuItem.Type != MenuItemType.Ingredient)
            {
                throw new InvalidOperationException(
                    $"O item {ingredientMenuItem.Name} não é um ingrediente.");
            }

            // Adiciona o ingrediente à receita.
            newRecipeItems.Add(new RecipeItem
            {
                MenuItemId = itemId,
                IngredientItemId = ingredient.IngredientItemId,
                Quantity = ingredient.Quantity,
                CreatedAt = createdAt,
                ModifiedAt = null,
                DeletedAt = null
            });
        }

        // Persiste os ingredientes da receita.
        _recipeItemsRepository.InsertRange(newRecipeItems);
        await _work.SaveAsync();

        // Monta o DTO de resposta.
        return Map(itemId, newRecipeItems);
    }

    public async Task<RecipeResponse> UpdateRecipeAsync(
        long restaurantId,
        long itemId,
        UpdateRecipeRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, cancellationToken);
        var item = await GetRestaurantItemAsync(restaurantId, itemId, cancellationToken);
        if (item.Type is MenuItemType.Ingredient or MenuItemType.CustomizationItem)
            throw new InvalidOperationException("Um ingrediente não pode possuir receita.");
        if (request.Ingredients.Count == 0 || request.Ingredients.Any(ingredient => ingredient.Quantity <= 0))
            throw new ArgumentException("Informe ingredientes com quantidades positivas.");

        var ids = request.Ingredients.Select(ingredient => ingredient.IngredientItemId).ToList();
        if (ids.Count != ids.Distinct().Count())
            throw new ArgumentException("A receita contém ingredientes duplicados.");
        foreach (var ingredientId in ids)
        {
            var ingredient = await GetRestaurantItemAsync(restaurantId, ingredientId, cancellationToken);
            if (ingredient.Type != MenuItemType.Ingredient)
                throw new ArgumentException($"O item {ingredientId} não é um ingrediente.");
        }

        return await _work.ExecuteAsync(async () =>
        {
            var current = (await _recipeItemsRepository.GetAllAsync(
                    cancellationToken: cancellationToken))
                .Where(recipeItem => recipeItem.MenuItemId == itemId).ToList();
            foreach (var old in current.Where(old => !ids.Contains(old.IngredientItemId)))
                _recipeItemsRepository.SoftDelete(old);
            foreach (var ingredient in request.Ingredients)
            {
                var existing = current.FirstOrDefault(old => old.IngredientItemId == ingredient.IngredientItemId);
                if (existing is null)
                    _recipeItemsRepository.Insert(new RecipeItem
                    {
                        MenuItemId = itemId,
                        IngredientItemId = ingredient.IngredientItemId,
                        Quantity = ingredient.Quantity
                    });
                else
                {
                    existing.Quantity = ingredient.Quantity;
                    _recipeItemsRepository.Update(existing);
                }
            }
            await _work.SaveAsync();
            return Map(itemId, (await _recipeItemsRepository.GetAllAsync(
                cancellationToken: cancellationToken)).Where(recipeItem => recipeItem.MenuItemId == itemId).ToList());
        });
    }

    public async Task DeleteRecipeAsync(
        long restaurantId,
        long itemId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, cancellationToken);
        await GetRestaurantItemAsync(restaurantId, itemId, cancellationToken);
        var current = (await _recipeItemsRepository.GetAllAsync(cancellationToken: cancellationToken))
            .Where(recipeItem => recipeItem.MenuItemId == itemId).ToList();
        if (current.Count == 0)
            throw new KeyNotFoundException("Receita não encontrada.");
        foreach (var ingredient in current)
            _recipeItemsRepository.SoftDelete(ingredient);
        await _work.SaveAsync();
    }

    public async Task<PaginatedResponse<CustomizationTypeResponse>> GetCustomizationTypesAsync(
        CustomizationTypeFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        var types = (await _customizationTypeRepository.GetAllAsync(cancellationToken: cancellationToken))
            .Where(type => string.IsNullOrWhiteSpace(filter.Code) ||
                type.Code.Contains(filter.Code.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(type => type.Code).ToList();
        return new PaginatedResponse<CustomizationTypeResponse>
        {
            Items = types.Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize).Select(MapCustomizationType).ToList(),
            TotalCount = types.Count,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<CustomizationTypeResponse> GetCustomizationTypeAsync(
        long id,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        var type = await _customizationTypeRepository.GetByIdAsync(id, cancellationToken: cancellationToken);
        return type is null
            ? throw new KeyNotFoundException("Tipo de personalização não encontrado.")
            : MapCustomizationType(type);
    }

    public async Task<PaginatedResponse<RestaurantMenuItemResponse>> GetAvailableProductsAsync(
        long restaurantId,
        ProductFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireBrowseAccessAsync(restaurantId, callerUserId, cancellationToken);
        var menu = await _menus.GetActiveAsync(restaurantId, cancellationToken);
        if (menu is null)
            throw new KeyNotFoundException("Nenhum cardápio ativo encontrado.");

        var recipeIds = (await _recipeItemsRepository.GetAllAsync(cancellationToken: cancellationToken))
            .Select(ingredient => ingredient.MenuItemId).ToHashSet();
        var items = (await _menuItems.GetAllAsync(cancellationToken: cancellationToken))
            .Where(item => item.RestaurantMenuId == menu.Id && item.IsAvailable && item.ActiveItem &&
                item.Type is not MenuItemType.Ingredient and not MenuItemType.CustomizationItem);
        if (!string.IsNullOrWhiteSpace(filter.Name))
            items = items.Where(item => item.Name.Contains(filter.Name.Trim(), StringComparison.OrdinalIgnoreCase));
        if (filter.CategoryId.HasValue)
            items = items.Where(item => item.CategoryId == filter.CategoryId.Value);
        if (filter.Type.HasValue)
            items = items.Where(item => item.Type == filter.Type.Value);
        if (filter.HasRecipe.HasValue)
            items = items.Where(item => recipeIds.Contains(item.Id) == filter.HasRecipe.Value);
        return await PageItemsAsync(items, filter, cancellationToken);
    }

    public async Task<ProductDetailsResponse> GetProductDetailsAsync(
        long restaurantId,
        long productId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        var product = await GetAvailableProductAsync(restaurantId, productId, callerUserId, cancellationToken);
        var links = (await _customizationTypeItemsRepository.GetAllAsync(cancellationToken: cancellationToken))
            .Where(link => link.RestaurantMenuItemId == productId).ToList();
        var types = (await _customizationTypeRepository.GetAllAsync(cancellationToken: cancellationToken))
            .Where(type => links.Any(link => link.CustomizationTypeId == type.Id))
            .Select(MapCustomizationType).ToList();
        var ingredients = (await _recipeItemsRepository.GetAllAsync(cancellationToken: cancellationToken))
            .Where(ingredient => ingredient.MenuItemId == productId).ToList();
        return new ProductDetailsResponse
        {
            Product = await MapItemAsync(product, cancellationToken),
            Recipe = ingredients.Count == 0 ? null : Map(productId, ingredients),
            CustomizationTypes = types
        };
    }

    public async Task<IReadOnlyList<AvailableCustomizationResponse>> GetAvailableCustomizationsAsync(
        long restaurantId,
        long productId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        var product = await GetAvailableProductAsync(restaurantId, productId, callerUserId, cancellationToken);
        var links = await _customizationTypeItemsRepository.GetAllAsync(cancellationToken: cancellationToken);
        var groupIds = links.Where(link => link.RestaurantMenuItemId == productId)
            .Select(link => link.CustomizationTypeId).ToHashSet();
        if (groupIds.Count == 0)
            return [];
        return (await _menuItems.GetAllAsync(cancellationToken: cancellationToken))
            .Where(item => item.RestaurantMenuId == product.RestaurantMenuId &&
                item.Type == MenuItemType.CustomizationItem && item.IsAvailable && item.ActiveItem &&
                links.Any(link => link.RestaurantMenuItemId == item.Id &&
                    groupIds.Contains(link.CustomizationTypeId)))
            .OrderBy(item => item.Name)
            .Select(item => new AvailableCustomizationResponse
            {
                RestaurantMenuItemId = item.Id,
                Name = item.Name,
                Description = item.Description,
                Price = item.Price
            }).ToList();
    }

    private async Task<RestaurantMenuItem> GetItemAsync(
        long menuId, long itemId, CancellationToken cancellationToken)
    {
        var item = await _menuItems.GetByIdAsync(itemId, cancellationToken: cancellationToken);
        if (item is null || item.RestaurantMenuId != menuId)
            throw new KeyNotFoundException("Item do cardápio não encontrado.");
        return item;
    }

    private async Task<RestaurantMenuItem> GetRestaurantItemAsync(
        long restaurantId, long itemId, CancellationToken cancellationToken)
    {
        var item = await _menuItems.GetByIdAsync(itemId, cancellationToken: cancellationToken);
        if (item is null)
            throw new KeyNotFoundException("Item do cardápio não encontrado.");
        await GetMenuAsync(restaurantId, item.RestaurantMenuId, cancellationToken);
        return item;
    }

    private async Task<RestaurantMenuItem> GetAvailableProductAsync(
        long restaurantId, long productId, long callerUserId, CancellationToken cancellationToken)
    {
        await RequireBrowseAccessAsync(restaurantId, callerUserId, cancellationToken);
        var menu = await _menus.GetActiveAsync(restaurantId, cancellationToken);
        if (menu is null)
            throw new KeyNotFoundException("Nenhum cardápio ativo encontrado.");
        var product = await GetItemAsync(menu.Id, productId, cancellationToken);
        if (!product.IsAvailable || !product.ActiveItem ||
            product.Type is MenuItemType.Ingredient or MenuItemType.CustomizationItem)
            throw new KeyNotFoundException("Produto não disponível.");
        return product;
    }

    private async Task RequireBrowseAccessAsync(
        long restaurantId, long callerUserId, CancellationToken cancellationToken)
    {
        var restaurant = await _restaurants.GetByIdAsync(restaurantId, cancellationToken: cancellationToken);
        if (restaurant is null || restaurant.RestaurantStatus != RestaurantStatus.Active)
            throw new KeyNotFoundException("Restaurante não disponível.");
        if (!await _access.CanBrowseAsync(restaurantId, callerUserId, cancellationToken))
            throw new UnauthorizedAccessException("Acesso não autorizado ao restaurante.");
    }

    private async Task<PaginatedResponse<RestaurantMenuItemResponse>> PageItemsAsync(
        IEnumerable<RestaurantMenuItem> source, PaginationRequest filter, CancellationToken cancellationToken)
    {
        var ordered = source.OrderBy(item => item.Name).ThenBy(item => item.Id).ToList();
        var page = ordered.Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize);
        var responses = new List<RestaurantMenuItemResponse>();
        foreach (var item in page)
            responses.Add(await MapItemAsync(item, cancellationToken));
        return new PaginatedResponse<RestaurantMenuItemResponse>
        {
            Items = responses,
            TotalCount = ordered.Count,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    private async Task<RestaurantMenuItemResponse> MapItemAsync(
        RestaurantMenuItem item, CancellationToken cancellationToken)
    {
        var response = Map(item);
        response.CustomizationTypeIds = (await _customizationTypeItemsRepository.GetAllAsync(
            cancellationToken: cancellationToken))
            .Where(link => link.RestaurantMenuItemId == item.Id)
            .Select(link => link.CustomizationTypeId)
            .ToList();
        return response;
    }

    private static CustomizationTypeResponse MapCustomizationType(CustomizationType type)
    {
        return new CustomizationTypeResponse
        {
            Id = type.Id,
            Code = type.Code,
            Description = type.Description
        };
    }

    private async Task RequireAccessAsync(
        long restaurantId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        if (await _restaurants.GetByIdAsync(
            restaurantId, cancellationToken: cancellationToken) is null)
        {
            throw new KeyNotFoundException($"Restaurante {restaurantId} não encontrado.");
        }

        if (!await _access.CanManageAsync(restaurantId, callerUserId, cancellationToken))
        {
            throw new UnauthorizedAccessException("Acesso não autorizado ao restaurante.");
        }
    }

    private async Task<RestaurantMenu> GetMenuAsync(
        long restaurantId,
        long menuId,
        CancellationToken cancellationToken)
    {
        var menu = await _menus.GetByIdAsync(menuId, cancellationToken: cancellationToken);
        if (menu is null || menu.RestaurantId != restaurantId)
        {
            throw new KeyNotFoundException($"Cardápio {menuId} não encontrado.");
        }

        return menu;
    }

    private static void Validate(string name, DateTime? startsAt, DateTime? endsAt)
    {
        if (string.IsNullOrWhiteSpace(name) ||
            (startsAt.HasValue && endsAt.HasValue && endsAt.Value < startsAt.Value))
        {
            throw new ArgumentException("Nome ou período do cardápio inválido.");
        }
    }

    private static RestaurantMenuResponse Map(RestaurantMenu menu)
    {
        return new RestaurantMenuResponse
        {
            Id = menu.Id,
            RestaurantId = menu.RestaurantId,
            Name = menu.Name,
            Description = menu.Description,
            StartMenuDate = menu.StartMenuDate,
            EndMenuDate = menu.EndMenuDate,
            MenuStatus = menu.MenuStatus,
            CreatedAt = menu.CreatedAt,
            ModifiedAt = menu.ModifiedAt,
            DeletedAt = menu.DeletedAt
        };
    }
    private static RestaurantMenuItemResponse Map(RestaurantMenuItem menuItem)
    {
        return new RestaurantMenuItemResponse
        {
            Id = menuItem.Id,
            RestaurantMenuId = menuItem.RestaurantMenuId,
            Name = menuItem.Name,
            Description = menuItem.Description,
            Price = menuItem.Price,
            IsAvailable = menuItem.IsAvailable,
            ActiveItem = menuItem.ActiveItem,
            CategoryId = menuItem.CategoryId,
            CreatedAt = menuItem.CreatedAt,
            DeletedAt = menuItem.DeletedAt,
            ModifiedAt = menuItem.ModifiedAt,
            Ingredients = menuItem.Ingredients,
            InventoryId = menuItem.InventoryId,
            NutritionalInformation = menuItem.NutritionalInformation,
            PreparationTimeMinutes = menuItem.PreparationTimeMinutes,
            ShowOnMenuInitialPage = menuItem.ShowOnMenuInitialPage,
            Type = menuItem.Type,
            CustomizationTypeIds = menuItem.CustomizationTypeItems
                .Select(cti => cti.CustomizationTypeId)
                .ToList()
        };
    }
    private static RecipeResponse Map(long itemId, IReadOnlyList<RecipeItem> recipeItems)
    {
        return new  RecipeResponse
        {
            MenuItemId = itemId,

            Ingredients = recipeItems
                .Select(ri => new RecipeItemResponse
                {
                    Id = ri.Id,
                    MenuItemId = ri.MenuItemId,
                    IngredientItemId = ri.IngredientItemId,
                    Quantity = ri.Quantity,
                    CreatedAt = ri.CreatedAt,
                    ModifiedAt = ri.ModifiedAt,
                    DeletedAt = ri.DeletedAt
                })
                .ToList()
        };
    }
}
