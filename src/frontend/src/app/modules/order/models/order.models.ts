import type { DeliveryStatus } from '../enums/delivery-status';
import type { DeliveryType } from '../enums/delivery-type';
import type { DiscountType } from '../../restaurant/enums/discount-type';
import type { OrderPaymentRequest } from '../../payment/models/payment.models';
import type { PaginationRequest } from '../../restaurant/models/restaurant.models';
import type { PaymentResponse } from '../../payment/models/payment.models';

export interface CreateCouponRequest {
  code: string;
  name: string;
  discountType: DiscountType;
  discountValue: number;
  minimumOrderValue?: number | null;
  maximumDiscountValue?: number | null;
  startDate?: string | null;
  endDate?: string | null;
  isActive: boolean;
  description?: string | null;
}

export interface CreateFreightChargeRequest {
  taxName: string;
  baseValue: number;
  deliveryRadius: number;
  deliveryType: DeliveryType;
  description?: string | null;
}

export interface CreateOrderItemRequest {
  restaurantMenuItemId: number;
  quantity: number;
  observations?: string | null;
  removedIngredientIds: number[];
  additionalIngredients: OrderItemIngredientRequest[];
}

export interface CreateOrderRequest {
  restaurantId: number;
  salesChannelId?: number | null;
  customerId?: number | null;
  items: CreateOrderItemRequest[];
  observations?: string | null;
  delivery?: OrderDeliveryRequest | null;
  payment?: OrderPaymentRequest | null;
}

export interface CreateOrderStatusRequest {
  name: string;
  description?: string | null;
}

export interface CreateSalesChannelRequest {
  name: string;
  description?: string | null;
}

export interface OrderDeliveryRequest {
  originAddressId: number;
  destinationAddressId: number;
  freightChargeId: number;
}

export interface OrderEstimateRequest {
  restaurantId: number;
  salesChannelId?: number | null;
  customerId?: number | null;
  items: CreateOrderItemRequest[];
  observations?: string | null;
  delivery?: OrderDeliveryRequest | null;
}

export interface OrderFilterRequest extends PaginationRequest {
  startDate?: string | null;
  endDate?: string | null;
  orderStatusId?: number | null;
  orderUniqueIdentifier?: string | null;
  salesChannelId?: number | null;
}

export interface OrderItemIngredientRequest {
  ingredientItemId: number;
  quantity: number;
}

export interface UpdateCouponRequest {
  code: string;
  name: string;
  discountType: DiscountType;
  discountValue: number;
  minimumOrderValue?: number | null;
  maximumDiscountValue?: number | null;
  startDate?: string | null;
  endDate?: string | null;
  isActive: boolean;
  description?: string | null;
}

export interface UpdateFreightChargeRequest {
  taxName: string;
  baseValue: number;
  deliveryRadius: number;
  deliveryType: DeliveryType;
  description?: string | null;
}

export interface UpdateOrderStatusRequest {
  name: string;
  description?: string | null;
}

export interface UpdateSalesChannelRequest {
  name: string;
  description?: string | null;
}

export interface CouponResponse {
  id: number;
  code: string;
  name: string;
  discountType: DiscountType;
  discountValue: number;
  minimumOrderValue?: number | null;
  maximumDiscountValue?: number | null;
  startDate?: string | null;
  endDate?: string | null;
  isActive: boolean;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface DeliveryResponse {
  id: number;
  orderId: number;
  deliveryBoyId?: number | null;
  freightChargeId: number;
  originAddressId: number;
  destinationAddressId: number;
  freightValue: number;
  distanceKm?: number | null;
  estimatedDeliveryMinutes?: number | null;
  deliveryDate?: string | null;
  deliveryStatus: DeliveryStatus;
  isAuthorized: boolean;
  observations?: string | null;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface FreightChargeResponse {
  id: number;
  taxName: string;
  baseValue: number;
  deliveryRadius: number;
  deliveryType: DeliveryType;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface OrderAvailableActionsResponse {
  orderId: number;
  availableActions: string[];
}

export interface OrderDetailsResponse {
  order: OrderResponse;
  items: OrderItemDetailsResponse[];
  payment?: PaymentResponse | null;
  delivery?: DeliveryResponse | null;
}

export interface OrderEstimateResponse {
  subtotal: number;
  serviceTax: number;
  serviceAttendanceFee: number;
  freightValue: number;
  discountValue: number;
  totalPrice: number;
}

export interface OrderItemComponentResponse {
  id: number;
  orderItemId: number;
  restaurantMenuItemId: number;
  quantity: number;
  unitPrice: number;
  subtotal: number;
  observations?: string | null;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface OrderItemDetailsResponse {
  item: OrderItemResponse;
  components: OrderItemComponentResponse[];
}

export interface OrderItemResponse {
  id: number;
  orderId: number;
  restaurantMenuItemId: number;
  quantity: number;
  unitPrice: number;
  subtotal: number;
  observations?: string | null;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface OrderResponse {
  id: number;
  userId: number;
  restaurantId: number;
  salesChannelId: number;
  orderStatusId: number;
  orderUniqueIdentifier: string;
  orderDate: string;
  subtotal: number;
  serviceTax: number;
  serviceAttendanceFee: number;
  discountValue: number;
  totalPrice: number;
  observations?: string | null;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface OrderStatusResponse {
  id: number;
  name: string;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}

export interface SalesChannelResponse {
  id: number;
  name: string;
  description?: string | null;
  createdAt: string;
  modifiedAt?: string | null;
  deletedAt?: string | null;
}
