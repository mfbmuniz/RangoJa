import { Component, DestroyRef, inject, signal, computed } from '@angular/core';
import { Router } from '@angular/router';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { CurrencyPipe } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatDialog } from '@angular/material/dialog';
import { finalize, forkJoin, map } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { SessionService } from '@app/core/security/session.service';
import { ConfirmationDialogComponent } from '@app/core/feedback/confirmation-dialog/confirmation-dialog.component';
import { requestError } from '@app/core/http/request-error';
import { RestaurantApiService } from '@app/modules/restaurant/services/restaurant-api.service';
import { RestaurantMenuApiService } from '@app/modules/restaurant/services/restaurant-menu-api.service';
import type {
  RestaurantResponse,
  RestaurantMenuItemResponse,
} from '@app/modules/restaurant/models/restaurant.models';
import { PaymentApiService } from '@app/modules/payment/services/payment-api.service';
import type { PaymentProviderResponse } from '@app/modules/payment/models/payment.models';
import { OrderApiService } from '../../services/order-api.service';
import { CartStateService } from '../../services/cart-state.service';
import type {
  CreateOrderRequest,
  OrderEstimateResponse,
  SalesChannelResponse,
  CreateOrderItemRequest,
} from '../../models/order.models';
import type { CartLine } from '../../models/cart-line';
import { ProductCustomizationDialogComponent } from '../product-customization-dialog/product-customization-dialog.component';
@Component({
  selector: 'app-create-order',
  imports: [
    ReactiveFormsModule,
    CurrencyPipe,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatProgressBarModule,
  ],
  templateUrl: './create-order.component.html',
  styleUrl: './create-order.component.scss',
})
export class CreateOrderComponent {
  private readonly restaurantsApi = inject(RestaurantApiService);
  private readonly productsApi = inject(RestaurantMenuApiService);
  private readonly api = inject(OrderApiService);
  private readonly payments = inject(PaymentApiService);
  private readonly session = inject(SessionService);
  private readonly dialog = inject(MatDialog);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  readonly cart = inject(CartStateService);
  readonly operational = this.session.hasRole('RESTAURANTOWNER', 'RESTAURANTEMPLOYEE');
  readonly channels = signal<SalesChannelResponse[]>([]);
  readonly restaurants = signal<RestaurantResponse[]>([]);
  readonly restaurant = signal<RestaurantResponse | null>(null);
  readonly products = signal<RestaurantMenuItemResponse[]>([]);
  readonly providers = signal<PaymentProviderResponse[]>([]);
  readonly loading = signal(false);
  readonly submitting = signal(false);
  readonly error = signal('');
  readonly estimate = signal<OrderEstimateResponse | null>(null);
  readonly stage = signal<'selection' | 'catalog' | 'review'>('selection');
  readonly itemCount = computed(() => this.cart.lines().length);
  readonly form = inject(FormBuilder).nonNullable.group({
    salesChannelId: [0],
    customerId: [0],
    paymentProviderId: [0],
    observations: [''],
    name: [''],
  });
  constructor() {
    this.loadRestaurants();
    if (this.operational) {
      this.api
        .channels()
        .pipe(takeUntilDestroyed())
        .subscribe({
          next: (channels) => this.channels.set(channels),
          error: (error: unknown) => this.error.set(requestError(error)),
        });
      this.payments
        .providers()
        .pipe(takeUntilDestroyed())
        .subscribe({
          next: (providers) => this.providers.set(providers),
          error: (error: unknown) => this.error.set(requestError(error)),
        });
    }
  }
  loadRestaurants(): void {
    this.loading.set(true);
    this.error.set('');
    const filter = { pageNumber: 1, pageSize: 100 };
    const operation = this.operational
      ? this.restaurantsApi.mine(filter)
      : this.restaurantsApi.available(filter);
    operation
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (page) => this.restaurants.set(page.items),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  choose(restaurant: RestaurantResponse): void {
    if (this.operational && !this.form.controls.salesChannelId.value) {
      this.error.set('Selecione um canal de venda disponibilizado pela API.');
      return;
    }
    if (this.cart.lines().length && this.cart.restaurantId() !== restaurant.id) {
      this.dialog
        .open(ConfirmationDialogComponent, {
          data: 'Trocar de restaurante removerá os produtos atuais do carrinho. Continuar?',
        })
        .afterClosed()
        .pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe((confirmed) => {
          if (confirmed) {
            this.enterCatalog(restaurant);
          }
        });
    } else {
      this.enterCatalog(restaurant);
    }
  }
  private enterCatalog(restaurant: RestaurantResponse): void {
    this.cart.setRestaurant(restaurant.id);
    this.restaurant.set(restaurant);
    this.stage.set('catalog');
    this.estimate.set(null);
    this.loadProducts();
  }
  loadProducts(): void {
    const restaurant = this.restaurant();
    if (!restaurant) {
      return;
    }
    this.loading.set(true);
    this.error.set('');
    forkJoin({
      activeMenu: this.productsApi.active(restaurant.id),
      products: this.productsApi.products(restaurant.id, {
        pageNumber: 1,
        pageSize: 100,
        name: this.form.controls.name.value,
      }),
    })
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (data) => this.products.set(data.products.items),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  customize(productId: number, existing?: CartLine): void {
    const restaurant = this.restaurant();
    if (!restaurant) {
      return;
    }
    this.dialog
      .open(ProductCustomizationDialogComponent, {
        data: { restaurantId: restaurant.id, productId, existing: existing?.request },
        width: '700px',
        maxWidth: '96vw',
      })
      .afterClosed()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((selection: { name: string; request: CreateOrderItemRequest } | null) => {
        if (!selection) {
          return;
        }
        if (existing) {
          this.cart.update(existing.key, selection.request);
        } else {
          this.cart.add(selection.name, selection.request);
        }
        this.estimate.set(null);
      });
  }
  removeLine(key: number): void {
    this.cart.remove(key);
    this.estimate.set(null);
  }
  private request(): CreateOrderRequest | null {
    const restaurant = this.restaurant();
    if (!restaurant) {
      return null;
    }
    const raw = this.form.getRawValue();
    return {
      restaurantId: restaurant.id,
      items: this.cart.lines().map((line) => line.request),
      observations: raw.observations,
      salesChannelId: this.operational ? raw.salesChannelId : null,
      customerId: this.operational && raw.customerId > 0 ? raw.customerId : null,
      payment:
        this.operational && raw.paymentProviderId > 0
          ? { paymentProviderId: raw.paymentProviderId }
          : null,
    };
  }
  review(): void {
    this.stage.set('review');
    this.quote();
  }
  quote(): void {
    const request = this.request();
    if (!request || !request.items.length) {
      return;
    }
    this.loading.set(true);
    this.error.set('');
    this.estimate.set(null);
    this.api
      .estimate(request)
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (estimate) => this.estimate.set(estimate),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  submit(): void {
    const request = this.request();
    if (!request || !request.items.length || this.submitting()) {
      return;
    }
    if (this.operational && !request.payment) {
      this.error.set('Selecione um provedor de pagamento.');
      return;
    }
    this.submitting.set(true);
    this.error.set('');
    this.api
      .create(request)
      .pipe(
        finalize(() => this.submitting.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (response) => {
          this.cart.clear();
          void this.router.navigate(
            this.operational ? ['/app'] : ['/app/orders', response.order.id, 'payment'],
          );
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
}
