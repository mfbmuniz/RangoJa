import type { PaginationRequest } from '../../restaurant/models/restaurant.models';
import type { PhoneType } from '../enums/phone-type';
import type { TokenType } from '../../restaurant/enums/token-type';
import type { UserStatus } from '../enums/user-status';

export interface AssignRoleRequest {
  role: string;
}

export interface CreateAddressRequest {
  cityId: number;
  street: string;
  number: string;
  additionalInfo?: string | null;
  neighborhood: string;
  postalCode: string;
  latitude?: number | null;
  longitude?: number | null;
  description?: string | null;
}

export interface CreateCityRequest {
  stateId: number;
  name: string;
  acronym?: string | null;
  ibge: string;
  description?: string | null;
}

export interface CreateCountryRequest {
  name: string;
  acronym: string;
  description?: string | null;
}

export interface CreatePermissionRequest {
  code: string;
  name: string;
  description?: string | null;
}

export interface CreatePermissionRoleRequest {
  roleId: number;
  permissionId: number;
  description?: string | null;
}

export interface CreatePhoneRequest {
  number: string;
  type: PhoneType;
  description?: string | null;
}

export interface CreateRestaurantAddressRequest {
  restaurantId: number;
  addressId: number;
  description?: string | null;
}

export interface CreateRestaurantEmployeeUserRequest {
  name: string;
  email: string;
  description?: string | null;
  addresses?: CreateAddressRequest[] | null;
  phones?: CreatePhoneRequest[] | null;
  password: string;
}

export interface CreateRestaurantPhoneRequest {
  restaurantId: number;
  phoneId: number;
  description?: string | null;
}

export interface CreateRoleRequest {
  name: string;
  description?: string | null;
}

export interface CreateStateRequest {
  countryId: number;
  name: string;
  acronym: string;
  description?: string | null;
}

export interface CreateUserAddressRequest {
  userId: number;
  addressId: number;
  description?: string | null;
}

export interface CreateUserConfigurationRequest {
  userId: number;
  key: string;
  value: string;
  description?: string | null;
}

export interface CreateUserPhoneRequest {
  userId: number;
  phoneId: number;
  description?: string | null;
}

export interface CreateUserRequest {
  addresses?: CreateAddressRequest[] | null;
  phones?: CreatePhoneRequest[] | null;
  roles?: string[] | null;
  name: string;
  email: string;
  password: string;
  description?: string | null;
}

export interface CreateUserRoleRequest {
  userId: number;
  roleId: number;
  description?: string | null;
}

export interface UpdateAddressRequest {
  cityId: number;
  street: string;
  number: string;
  additionalInfo?: string | null;
  neighborhood: string;
  postalCode: string;
  latitude?: number | null;
  longitude?: number | null;
  description?: string | null;
}

export interface UpdateCityRequest {
  stateId: number;
  name: string;
  acronym?: string | null;
  ibge: string;
  description?: string | null;
}

export interface UpdateCountryRequest {
  name: string;
  acronym: string;
  description?: string | null;
}

export interface UpdatePermissionRequest {
  code: string;
  name: string;
  description?: string | null;
}

export interface UpdatePhoneRequest {
  number: string;
  type: PhoneType;
  description?: string | null;
}

export interface UpdateProfileRequest {
  name: string;
  email: string;
  description?: string | null;
  addresses?: CreateAddressRequest[] | null;
  phones?: CreatePhoneRequest[] | null;
}

export interface UpdateRoleRequest {
  name: string;
  description?: string | null;
}

export interface UpdateStateRequest {
  countryId: number;
  name: string;
  acronym: string;
  description?: string | null;
}

export interface UpdateUserConfigurationRequest {
  userId: number;
  key: string;
  value: string;
  description?: string | null;
}

export interface UpdateUserRequest {
  addresses?: CreateAddressRequest[] | null;
  phones?: CreatePhoneRequest[] | null;
  name: string;
  email: string;
  userStatus: UserStatus;
  description?: string | null;
}

export interface UserFilterRequest extends PaginationRequest {
  name?: string | null;
}

export interface AddressResponse {
  id: number;
  cityId: number;
  street: string;
  number: string;
  additionalInfo?: string | null;
  neighborhood: string;
  postalCode: string;
  latitude?: number | null;
  longitude?: number | null;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface AuthenticatedUserResponse {
  profile: UserResponse;
  roles: string[];
  permissions: string[];
}

export interface CityResponse {
  id: number;
  stateId: number;
  name: string;
  acronym?: string | null;
  ibge: string;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface CountryResponse {
  id: number;
  name: string;
  acronym: string;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface PermissionResponse {
  id: number;
  code: string;
  name: string;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface PermissionRoleResponse {
  id: number;
  roleId: number;
  permissionId: number;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface PhoneResponse {
  id: number;
  number: string;
  type: PhoneType;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface RestaurantAddressResponse {
  id: number;
  restaurantId: number;
  addressId: number;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface RestaurantPhoneResponse {
  id: number;
  restaurantId: number;
  phoneId: number;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface RoleResponse {
  id: number;
  name: string;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface StateResponse {
  id: number;
  countryId: number;
  name: string;
  acronym: string;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface UserAddressResponse {
  id: number;
  userId: number;
  addressId: number;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface UserConfigurationResponse {
  id: number;
  userId: number;
  key: string;
  value: string;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface UserPhoneResponse {
  id: number;
  userId: number;
  phoneId: number;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface UserResponse {
  addresses: AddressResponse[];
  phones: PhoneResponse[];
  id: number;
  name: string;
  email: string;
  userStatus: UserStatus;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface UserRoleResponse {
  id: number;
  userId: number;
  roleId: number;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface UserSummaryResponse {
  id: number;
  name: string;
  email: string;
}

export interface UserTokenResponse {
  id: number;
  userId: number;
  tokenType: TokenType;
  expiresAt: string;
  usedAt?: string | null;
  revokedAt?: string | null;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}
