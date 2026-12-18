import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import {
  RESTAURANT_ENDPOINTS as endpoints,
  REFERENCE_ENDPOINTS as reference,
} from '@app/configs/endpoints/restaurant.endpoints';
import { queryParams } from '@app/core/http/query-params';
import type * as Models from '../models/restaurant.models';
@Injectable({ providedIn: 'root' })
export class RestaurantInventoryApiService {
  private readonly http = inject(HttpClient);
  list(id: number, filter: Models.RestaurantInventoryFilterRequest) {
    return this.http.get<Models.PaginatedResponse<Models.RestaurantInventoryResponse>>(
      endpoints.inventory(id),
      { params: queryParams(filter) },
    );
  }
  create(id: number, request: Models.CreateRestaurantInventoryRequest) {
    return this.http.post<Models.RestaurantInventoryResponse>(endpoints.inventory(id), request);
  }
  update(id: number, itemId: number, request: Models.UpdateRestaurantInventoryRequest) {
    return this.http.put<Models.RestaurantInventoryResponse>(
      endpoints.inventoryItem(id, itemId),
      request,
    );
  }
  delete(id: number, itemId: number) {
    return this.http.delete<void>(endpoints.inventoryItem(id, itemId));
  }
  available(id: number) {
    return this.http.get<Models.RestaurantInventoryResponse[]>(endpoints.inventoryOptions(id));
  }
  units() {
    return this.http.get<Models.EnumOptionResponse[]>(reference.units);
  }
}
