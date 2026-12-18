import type { CreateRestaurantEmployeeUserRequest } from '../../user/models/user.models';
import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { RESTAURANT_ENDPOINTS as endpoints } from '@app/configs/endpoints/restaurant.endpoints';
import { queryParams } from '@app/core/http/query-params';
import type * as Models from '../models/restaurant.models';
import type {
  CreateRestaurantOwnerRequest,
  RestaurantOwnerResponse,
  RestaurantOwnerDetailsResponse,
  RestaurantEmployeeResponse,
  RestaurantEmployeeDetailsResponse,
  AssignRestaurantOwnerRequest,
  AssignRestaurantEmployeeRequest,
  UpdateRestaurantEmployeeRequest,
} from '../models/restaurant.models';
@Injectable({ providedIn: 'root' })
export class RestaurantApiService {
  private readonly http = inject(HttpClient);
  list() {
    return this.http.get<Models.RestaurantResponse[]>(endpoints.all);
  }
  get(id: number) {
    return this.http.get<Models.RestaurantResponse>(endpoints.byId(id));
  }
  available(filter: Models.RestaurantFilterRequest) {
    return this.http.get<Models.PaginatedResponse<Models.RestaurantResponse>>(endpoints.available, {
      params: queryParams(filter),
    });
  }
  mine(filter: Models.RestaurantFilterRequest) {
    return this.http.get<Models.PaginatedResponse<Models.RestaurantResponse>>(endpoints.mine, {
      params: queryParams(filter),
    });
  }
  create(request: Models.CreateRestaurantRequest) {
    return this.http.post<{ id: number }>(endpoints.all, request);
  }
  update(id: number, request: Models.UpdateRestaurantRequest) {
    return this.http.put<void>(endpoints.byId(id), request);
  }
  delete(id: number) {
    return this.http.delete<void>(endpoints.byId(id));
  }
  owners(id: number) {
    return this.http.get<RestaurantOwnerResponse[]>(endpoints.owners(id));
  }
  owner(id: number, userId: number) {
    return this.http.get<RestaurantOwnerDetailsResponse>(endpoints.owner(id, userId));
  }
  assignOwner(id: number, request: AssignRestaurantOwnerRequest) {
    return this.http.post<RestaurantOwnerResponse>(endpoints.owners(id), request);
  }
  employees(id: number) {
    return this.http.get<RestaurantEmployeeResponse[]>(endpoints.employees(id));
  }
  employee(id: number, userId: number) {
    return this.http.get<RestaurantEmployeeDetailsResponse>(endpoints.employee(id, userId));
  }
  assignEmployee(id: number, request: AssignRestaurantEmployeeRequest) {
    return this.http.post<RestaurantEmployeeResponse>(endpoints.employees(id), request);
  }
  createEmployee(id: number, request: CreateRestaurantEmployeeUserRequest) {
    return this.http.post<RestaurantEmployeeDetailsResponse>(endpoints.newEmployee(id), request);
  }
  updateEmployee(id: number, userId: number, request: UpdateRestaurantEmployeeRequest) {
    return this.http.put<RestaurantEmployeeDetailsResponse>(
      endpoints.employee(id, userId),
      request,
    );
  }
}
