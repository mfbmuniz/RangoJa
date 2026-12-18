import type { AddressResponse } from '../../user/models/user.models';
import type { CreateAddressRequest } from '../../user/models/user.models';
import type { CreatePhoneRequest } from '../../user/models/user.models';
import type { MeasurementUnit } from '../enums/measurement-unit';
import type { MenuItemType } from '../enums/menu-item-type';
import type { MenuStatus } from '../enums/menu-status';
import type { PhoneResponse } from '../../user/models/user.models';
import type { RestaurantStatus } from '../enums/restaurant-status';
import type { UserSummaryResponse } from '../../user/models/user.models';

export interface AssignRestaurantEmployeeRequest {
  userId: number;
}

export interface AssignRestaurantOwnerRequest {
  userId: number;
}

export interface CreateCategoryRequest {
  name: string;
  description?: string | null;
}

export interface CreateCustomizationTypeRequest {
  code: string;
  description?: string | null;
}

export interface CreateRecipeItemRequest {
  menuItemId: number;
  ingredientItemId: number;
  quantity: number;
  description?: string | null;
}

export interface CreateRecipeRequest {
  ingredients: RecipeItemRequest[];
}

export interface CreateRestaurantCategoryRequest {
  restaurantId: number;
  categoryId: number;
  description?: string | null;
}

export interface CreateRestaurantEmployeeRequest {
  restaurantId: number;
  userId: number;
  description?: string | null;
}

export interface CreateRestaurantInventoryRequest {
  name: string;
  currentQuantity: number;
  minimumQuantity: number;
  measurementUnit: MeasurementUnit;
  description?: string | null;
}

export interface CreateRestaurantMenuItemRequest {
  categoryId: number;
  inventoryId?: number | null;
  name: string;
  price: number;
  preparationTimeMinutes: number;
  isAvailable: boolean;
  nutritionalInformation?: string | null;
  showOnMenuInitialPage: boolean;
  activeItem: boolean;
  type: MenuItemType;
  customizationTypeIds: number[];
  ingredients?: string | null;
  description: string;
}

export interface CreateRestaurantMenuRequest {
  name: string;
  startMenuDate?: string | null;
  endMenuDate?: string | null;
  description?: string | null;
}

export interface CreateRestaurantOwnerRequest {
  restaurantId: number;
  userId: number;
  description?: string | null;
}

export interface CreateRestaurantRequest {
  addresses?: CreateAddressRequest[] | null;
  phones?: CreatePhoneRequest[] | null;
  name: string;
  restaurantStatus: RestaurantStatus;
  description?: string | null;
}

export interface CustomizationTypeFilterRequest extends PaginationRequest {
  code?: string | null;
}

export interface PaginationRequest {
  pageNumber: number;
  pageSize: number;
  sortBy?: string | null;
  sortDirection?: string | null;
}

export interface ProductFilterRequest extends PaginationRequest {
  name?: string | null;
  categoryId?: number | null;
  type?: MenuItemType | null;
  hasRecipe?: boolean | null;
}

export interface RecipeItemRequest {
  ingredientItemId: number;
  quantity: number;
}

export interface RestaurantFilterRequest extends PaginationRequest {
  name?: string | null;
  restaurantStatus?: RestaurantStatus | null;
}

export interface RestaurantInventoryFilterRequest extends PaginationRequest {
  name?: string | null;
  measurementUnit?: MeasurementUnit | null;
}

export interface RestaurantMenuFilterRequest extends PaginationRequest {
  name?: string | null;
  menuStatus?: MenuStatus | null;
}

export interface RestaurantMenuItemFilterRequest extends PaginationRequest {
  name?: string | null;
  categoryId?: number | null;
  type?: MenuItemType | null;
  activeItem?: boolean | null;
  isAvailable?: boolean | null;
}

export interface UpdateCategoryRequest {
  name: string;
  description?: string | null;
}

export interface UpdateCustomizationTypeRequest {
  code: string;
  description?: string | null;
}

export interface UpdateRecipeItemRequest {
  menuItemId: number;
  ingredientItemId: number;
  quantity: number;
  description?: string | null;
}

export interface UpdateRecipeRequest {
  ingredients: RecipeItemRequest[];
}

export interface UpdateRestaurantEmployeeRequest {
  name: string;
  email: string;
  description?: string | null;
  addresses?: CreateAddressRequest[] | null;
  phones?: CreatePhoneRequest[] | null;
}

export interface UpdateRestaurantInventoryRequest {
  name: string;
  currentQuantity: number;
  minimumQuantity: number;
  measurementUnit: MeasurementUnit;
  description?: string | null;
}

export interface UpdateRestaurantMenuItemRequest {
  categoryId: number;
  inventoryId?: number | null;
  name: string;
  price: number;
  preparationTimeMinutes: number;
  isAvailable: boolean;
  nutritionalInformation?: string | null;
  showOnMenuInitialPage: boolean;
  activeItem: boolean;
  type: MenuItemType;
  customizationTypeIds: number[];
  ingredients?: string | null;
  description: string;
}

export interface UpdateRestaurantMenuRequest {
  name: string;
  startMenuDate?: string | null;
  endMenuDate?: string | null;
  description?: string | null;
}

export interface UpdateRestaurantRequest {
  addresses?: CreateAddressRequest[] | null;
  phones?: CreatePhoneRequest[] | null;
  name: string;
  restaurantStatus: RestaurantStatus;
  description?: string | null;
}

export interface AvailableCustomizationResponse {
  restaurantMenuItemId: number;
  name: string;
  description?: string | null;
  price: number;
}

export interface CategoryResponse {
  id: number;
  name: string;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface CustomizationTypeResponse {
  id: number;
  code: string;
  description?: string | null;
}

export interface EnumOptionResponse {
  value: number;
  name: string;
}

export interface PaginatedResponse<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
}

export interface ProductDetailsResponse {
  product: RestaurantMenuItemResponse;
  recipe?: RecipeResponse | null;
  customizationTypes: CustomizationTypeResponse[];
}

export interface RecipeItemResponse {
  id: number;
  menuItemId: number;
  ingredientItemId: number;
  quantity: number;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface RecipeResponse {
  menuItemId: number;
  ingredients: RecipeItemResponse[];
}

export interface RestaurantCategoryResponse {
  id: number;
  restaurantId: number;
  categoryId: number;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface RestaurantEmployeeDetailsResponse {
  link: RestaurantEmployeeResponse;
  user: UserSummaryResponse;
}

export interface RestaurantEmployeeResponse {
  id: number;
  restaurantId: number;
  userId: number;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface RestaurantInventoryResponse {
  id: number;
  restaurantId: number;
  name: string;
  currentQuantity: number;
  minimumQuantity: number;
  reservedQuantity: number;
  measurementUnit: MeasurementUnit;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface RestaurantMenuItemResponse {
  id: number;
  restaurantMenuId: number;
  categoryId: number;
  inventoryId?: number | null;
  name: string;
  price: number;
  preparationTimeMinutes: number;
  isAvailable: boolean;
  nutritionalInformation?: string | null;
  showOnMenuInitialPage: boolean;
  activeItem: boolean;
  type: MenuItemType;
  customizationTypeIds: number[];
  ingredients?: string | null;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface RestaurantMenuResponse {
  id: number;
  restaurantId: number;
  name: string;
  startMenuDate?: string | null;
  endMenuDate?: string | null;
  menuStatus: MenuStatus;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface RestaurantOwnerDetailsResponse {
  link: RestaurantOwnerResponse;
  user: UserSummaryResponse;
}

export interface RestaurantOwnerResponse {
  id: number;
  restaurantId: number;
  userId: number;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface RestaurantResponse {
  addresses: AddressResponse[];
  phones: PhoneResponse[];
  id: number;
  name: string;
  restaurantStatus: RestaurantStatus;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}
