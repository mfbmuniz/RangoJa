export interface CreateGlobalConfigurationRequest {
  serviceTax: number;
  maxDeliveryRadius: number;
  description?: string | null;
}

export interface UpdateGlobalConfigurationRequest {
  serviceTax: number;
  maxDeliveryRadius: number;
  description?: string | null;
}

export interface GlobalConfigurationResponse {
  id: number;
  serviceTax: number;
  maxDeliveryRadius: number;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}
