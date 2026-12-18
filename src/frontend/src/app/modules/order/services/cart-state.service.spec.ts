import { TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { SessionService } from '@app/core/security/session.service';
import { CartStateService } from './cart-state.service';
import type { CreateOrderItemRequest } from '../models/order.models';
describe('CartStateService', () => {
  const token = signal<string | null>('test-token');
  const item: CreateOrderItemRequest = {
    restaurantMenuItemId: 1,
    quantity: 1,
    removedIngredientIds: [],
    additionalIngredients: [],
  };
  beforeEach(() => {
    token.set('test-token');
    TestBed.configureTestingModule({
      providers: [{ provide: SessionService, useValue: { accessToken: token } }],
    });
  });
  it('keeps independent personalized lines and clears them when context changes', () => {
    const cart = TestBed.inject(CartStateService);
    cart.setRestaurant(1);
    cart.add('Produto', item);
    cart.add('Produto', { ...item, quantity: 2 });
    expect(cart.lines()).toHaveLength(2);
    expect(cart.lines()[0].key).not.toBe(cart.lines()[1].key);
    cart.setRestaurant(2);
    expect(cart.lines()).toHaveLength(0);
  });
  it('removes temporary data on logout', () => {
    const cart = TestBed.inject(CartStateService);
    cart.setRestaurant(1);
    cart.add('Produto', item);
    TestBed.tick();
    token.set(null);
    TestBed.tick();
    expect(cart.lines()).toHaveLength(0);
  });
});
