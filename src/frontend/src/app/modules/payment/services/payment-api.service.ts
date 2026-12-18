import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { PAYMENT_ENDPOINTS as endpoints } from '@app/configs/endpoints/payment.endpoints';
import type {
  PaymentProviderResponse,
  PaymentResponse,
  ProcessPaymentRequest,
} from '../models/payment.models';
@Injectable({ providedIn: 'root' })
export class PaymentApiService {
  private readonly http = inject(HttpClient);
  providers() {
    return this.http.get<PaymentProviderResponse[]>(endpoints.providers);
  }
  available(id: number) {
    return this.http.get<PaymentProviderResponse[]>(endpoints.available(id));
  }
  get(id: number) {
    return this.http.get<PaymentResponse | null>(endpoints.payments(id));
  }
  process(id: number, request: ProcessPaymentRequest) {
    return this.http.post<PaymentResponse>(endpoints.payments(id), request);
  }
}
