import type { AntiFraudResult } from '../enums/anti-fraud-result';
import type { PaymentStatus } from '../enums/payment-status';

export interface CreatePaymentProviderRequest {
  name: string;
  description?: string | null;
}

export interface OrderPaymentRequest {
  paymentProviderId: number;
}

export interface ProcessPaymentRequest {
  paymentProviderId: number;
}

export interface UpdatePaymentProviderRequest {
  name: string;
  description?: string | null;
}

export interface AntiFraudAnalysisResponse {
  id: number;
  result: AntiFraudResult;
  score: number;
  observations?: string | null;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface PaymentProviderResponse {
  id: number;
  name: string;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface PaymentReceiptResponse {
  id: number;
  receiptCode: string;
  receiptURL?: string | null;
  issuedAt: string;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface PaymentResponse {
  id: number;
  orderId: number;
  paymentProviderId: number;
  antiFraudAnalysisId?: number | null;
  paymentReceiptId?: number | null;
  value: number;
  paymentDate?: string | null;
  status: PaymentStatus;
  observations?: string | null;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}
