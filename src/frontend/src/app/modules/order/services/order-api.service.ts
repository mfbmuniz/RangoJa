import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ORDER_ENDPOINTS as endpoints } from '@app/configs/endpoints/order.endpoints';
import { REFERENCE_ENDPOINTS } from '@app/configs/endpoints/restaurant.endpoints';
import { queryParams } from '@app/core/http/query-params';
import type * as Models from '../models/order.models';
import type { PaginatedResponse } from '../../restaurant/models/restaurant.models';
@Injectable({ providedIn: 'root' })
export class OrderApiService {
  private readonly http = inject(HttpClient);
  channels() {
    return this.http.get<Models.SalesChannelResponse[]>(endpoints.channels);
  }
  estimate(request: Models.OrderEstimateRequest) {
    return this.http.post<Models.OrderEstimateResponse>(endpoints.estimate, request);
  }
  create(request: Models.CreateOrderRequest) {
    return this.http.post<Models.OrderDetailsResponse>(endpoints.all, request);
  }
  details(id: number) {
    return this.http.get<Models.OrderDetailsResponse>(endpoints.byId(id));
  }
  actions(id: number) {
    return this.http.get<Models.OrderAvailableActionsResponse>(endpoints.actions(id));
  }
  mine(filter: Models.OrderFilterRequest, history: boolean) {
    return this.http.get<PaginatedResponse<Models.OrderResponse>>(
      history ? endpoints.history : endpoints.mine,
      { params: queryParams(filter) },
    );
  }
  restaurant(id: number, filter: Models.OrderFilterRequest, history: boolean) {
    return this.http.get<PaginatedResponse<Models.OrderResponse>>(
      history ? endpoints.restaurantHistory(id) : endpoints.restaurant(id),
      { params: queryParams(filter) },
    );
  }
  statuses() {
    return this.http.get<Models.OrderStatusResponse[]>(REFERENCE_ENDPOINTS.orderStatuses);
  }
}
