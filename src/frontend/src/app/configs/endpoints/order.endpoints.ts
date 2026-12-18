import { environment } from '../../../environments/environment';
const base = `${environment.apiBaseUrl}/orders`;
export const ORDER_ENDPOINTS = {
  all: base,
  estimate: `${base}/estimate`,
  mine: `${base}/my-orders`,
  history: `${base}/my-orders/history`,
  byId: (id: number) => `${base}/${id}`,
  actions: (id: number) => `${base}/${id}/available-actions`,
  restaurant: (id: number) => `${environment.apiBaseUrl}/restaurants/${id}/orders`,
  restaurantHistory: (id: number) => `${environment.apiBaseUrl}/restaurants/${id}/orders/history`,
  channels: `${environment.apiBaseUrl}/sales-channels/available`,
};
