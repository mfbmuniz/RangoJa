import type { CreateOrderItemRequest } from './order.models';
export interface CartLine {
  key: number;
  name: string;
  request: CreateOrderItemRequest;
}
