import { effect, inject, Injectable, signal } from '@angular/core';
import { SessionService } from '@app/core/security/session.service';
import type { CartLine } from '../models/cart-line';
import type { CreateOrderItemRequest } from '../models/order.models';
@Injectable({ providedIn: 'root' })
export class CartStateService {
  private readonly session = inject(SessionService);
  private nextKey = 1;
  readonly restaurantId = signal<number | null>(null);
  readonly lines = signal<CartLine[]>([]);
  constructor() {
    effect(() => {
      if (!this.session.accessToken()) {
        this.clear();
      }
    });
  }
  setRestaurant(id: number): void {
    if (this.restaurantId() !== id) {
      this.lines.set([]);
    }
    this.restaurantId.set(id);
  }
  add(name: string, request: CreateOrderItemRequest): void {
    this.lines.update((lines) => [...lines, { key: this.nextKey++, name, request }]);
  }
  update(key: number, request: CreateOrderItemRequest): void {
    this.lines.update((lines) =>
      lines.map((line) => (line.key === key ? { ...line, request } : line)),
    );
  }
  remove(key: number): void {
    this.lines.update((lines) => lines.filter((line) => line.key !== key));
  }
  clear(): void {
    this.restaurantId.set(null);
    this.lines.set([]);
  }
}
