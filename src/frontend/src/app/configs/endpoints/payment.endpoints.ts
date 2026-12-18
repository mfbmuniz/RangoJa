import { environment } from '../../../environments/environment';
export const PAYMENT_ENDPOINTS = {
  providers: `${environment.apiBaseUrl}/payment-providers`,
  available: (id: number) => `${environment.apiBaseUrl}/orders/${id}/available-payment-providers`,
  payments: (id: number) => `${environment.apiBaseUrl}/orders/${id}/payments`,
};
