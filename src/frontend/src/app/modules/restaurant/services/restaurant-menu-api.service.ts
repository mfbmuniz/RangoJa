import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import {
  RESTAURANT_ENDPOINTS as endpoints,
  REFERENCE_ENDPOINTS as reference,
} from '@app/configs/endpoints/restaurant.endpoints';
import { queryParams } from '@app/core/http/query-params';
import type * as Models from '../models/restaurant.models';
@Injectable({ providedIn: 'root' })
export class RestaurantMenuApiService {
  private readonly http = inject(HttpClient);
  menus(id: number, filter: Models.RestaurantMenuFilterRequest) {
    return this.http.get<Models.PaginatedResponse<Models.RestaurantMenuResponse>>(
      endpoints.menus(id),
      { params: queryParams(filter) },
    );
  }
  menu(id: number, menuId: number) {
    return this.http.get<Models.RestaurantMenuResponse>(endpoints.menu(id, menuId));
  }
  active(id: number) {
    return this.http.get<Models.RestaurantMenuResponse>(endpoints.activeMenu(id));
  }
  createMenu(id: number, request: Models.CreateRestaurantMenuRequest) {
    return this.http.post<Models.RestaurantMenuResponse>(endpoints.menus(id), request);
  }
  updateMenu(id: number, menuId: number, request: Models.UpdateRestaurantMenuRequest) {
    return this.http.put<Models.RestaurantMenuResponse>(endpoints.menu(id, menuId), request);
  }
  deleteMenu(id: number, menuId: number) {
    return this.http.delete<void>(endpoints.menu(id, menuId));
  }
  activate(id: number, menuId: number) {
    return this.http.patch<Models.RestaurantMenuResponse>(endpoints.activate(id, menuId), {});
  }
  items(id: number, menuId: number, filter: Models.RestaurantMenuItemFilterRequest) {
    return this.http.get<Models.PaginatedResponse<Models.RestaurantMenuItemResponse>>(
      endpoints.items(id, menuId),
      { params: queryParams(filter) },
    );
  }
  item(id: number, menuId: number, itemId: number) {
    return this.http.get<Models.RestaurantMenuItemResponse>(endpoints.item(id, menuId, itemId));
  }
  createItem(id: number, menuId: number, request: Models.CreateRestaurantMenuItemRequest) {
    return this.http.post<Models.RestaurantMenuItemResponse>(endpoints.items(id, menuId), request);
  }
  updateItem(
    id: number,
    menuId: number,
    itemId: number,
    request: Models.UpdateRestaurantMenuItemRequest,
  ) {
    return this.http.put<Models.RestaurantMenuItemResponse>(
      endpoints.item(id, menuId, itemId),
      request,
    );
  }
  deleteItem(id: number, menuId: number, itemId: number) {
    return this.http.delete<void>(endpoints.item(id, menuId, itemId));
  }
  types() {
    return this.http.get<Models.PaginatedResponse<Models.CustomizationTypeResponse>>(
      endpoints.customizationTypes,
      { params: { pageNumber: 1, pageSize: 100 } },
    );
  }
  categories() {
    return this.http.get<Models.CategoryResponse[]>(reference.categories);
  }
  itemTypes() {
    return this.http.get<Models.EnumOptionResponse[]>(reference.itemTypes);
  }
  recipe(id: number, itemId: number) {
    return this.http.get<Models.RecipeResponse>(endpoints.recipe(id, itemId));
  }
  createRecipe(id: number, itemId: number, request: Models.CreateRecipeRequest) {
    return this.http.post<Models.RecipeResponse>(endpoints.recipe(id, itemId), request);
  }
  updateRecipe(id: number, itemId: number, request: Models.UpdateRecipeRequest) {
    return this.http.put<Models.RecipeResponse>(endpoints.recipe(id, itemId), request);
  }
  deleteRecipe(id: number, itemId: number) {
    return this.http.delete<void>(endpoints.recipe(id, itemId));
  }
  products(id: number, filter: Models.ProductFilterRequest) {
    return this.http.get<Models.PaginatedResponse<Models.RestaurantMenuItemResponse>>(
      endpoints.products(id),
      { params: queryParams(filter) },
    );
  }
  product(id: number, productId: number) {
    return this.http.get<Models.ProductDetailsResponse>(endpoints.product(id, productId));
  }
  customizations(id: number, productId: number) {
    return this.http.get<Models.AvailableCustomizationResponse[]>(
      endpoints.customizations(id, productId),
    );
  }
}
