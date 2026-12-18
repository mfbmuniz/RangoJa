import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import {
  USER_ENDPOINTS as endpoints,
  LOCATION_ENDPOINTS as location,
} from '../../../configs/endpoints/user.endpoints';
import { queryParams } from '../../../core/http/query-params';
import type * as Models from '../models/user.models';
import type { PaginatedResponse } from '../../restaurant/models/restaurant.models';
@Injectable({ providedIn: 'root' })
export class UserApiService {
  private readonly http = inject(HttpClient);
  current() {
    return this.http.get<Models.AuthenticatedUserResponse>(endpoints.current);
  }
  updateProfile(request: Models.UpdateProfileRequest) {
    return this.http.put<Models.UserResponse>(endpoints.current, request);
  }
  list() {
    return this.http.get<Models.UserResponse[]>(endpoints.all);
  }
  get(id: number) {
    return this.http.get<Models.UserResponse>(endpoints.byId(id));
  }
  create(request: Models.CreateUserRequest) {
    return this.http.post<Models.UserResponse>(endpoints.all, request);
  }
  update(id: number, request: Models.UpdateUserRequest) {
    return this.http.put<Models.UserResponse>(endpoints.byId(id), request);
  }
  delete(id: number) {
    return this.http.delete<void>(endpoints.byId(id));
  }
  roles() {
    return this.http.get<Models.RoleResponse[]>(endpoints.roles);
  }
  permissions() {
    return this.http.get<Models.PermissionResponse[]>(endpoints.permissions);
  }
  assignRole(id: number, role: string) {
    return this.http.post<void>(endpoints.assignRole(id), { role });
  }
  search(filter: Models.UserFilterRequest) {
    return this.http.get<PaginatedResponse<Models.UserSummaryResponse>>(endpoints.search, {
      params: queryParams(filter),
    });
  }
  countries() {
    return this.http.get<Models.CountryResponse[]>(location.countries);
  }
  states(countryId: number) {
    return this.http.get<Models.StateResponse[]>(location.states, { params: { countryId } });
  }
  cities(stateId: number) {
    return this.http.get<Models.CityResponse[]>(location.cities, { params: { stateId } });
  }
}
