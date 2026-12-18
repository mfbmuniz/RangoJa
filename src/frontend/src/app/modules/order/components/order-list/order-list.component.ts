import { Component, DestroyRef, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { finalize } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { requestError } from '@app/core/http/request-error';
import { OrderApiService } from '../../services/order-api.service';
import type {
  OrderResponse,
  SalesChannelResponse,
  OrderStatusResponse,
} from '../../models/order.models';
import type { RestaurantResponse } from '@app/modules/restaurant/models/restaurant.models';
import { RestaurantSelectorComponent } from '@app/modules/restaurant/components/restaurant-selector/restaurant-selector.component';
@Component({
  selector: 'app-order-list',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    CurrencyPipe,
    DatePipe,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatProgressBarModule,
    MatPaginatorModule,
    RestaurantSelectorComponent,
  ],
  templateUrl: './order-list.component.html',
  styleUrl: './order-list.component.scss',
})
export class OrderListComponent {
  private readonly api = inject(OrderApiService);
  private readonly destroyRef = inject(DestroyRef);
  readonly forRestaurant = inject(ActivatedRoute).snapshot.data['scope'] === 'restaurant';
  readonly history = signal(inject(ActivatedRoute).snapshot.data['history'] === true);
  readonly restaurant = signal<RestaurantResponse | null>(null);
  readonly orders = signal<OrderResponse[]>([]);
  readonly channels = signal<SalesChannelResponse[]>([]);
  readonly statuses = signal<OrderStatusResponse[]>([]);
  readonly loading = signal(false);
  readonly error = signal('');
  readonly total = signal(0);
  page = 0;
  size = 20;
  readonly form = inject(FormBuilder).nonNullable.group({
    startDate: [''],
    endDate: [''],
    orderStatusId: [0],
    salesChannelId: [0],
    orderUniqueIdentifier: [''],
  });
  constructor() {
    if (!this.forRestaurant) {
      this.load();
    } else {
      this.api
        .statuses()
        .pipe(takeUntilDestroyed())
        .subscribe({
          next: (items) => this.statuses.set(items),
          error: () => this.statuses.set([]),
        });
    }
    this.api
      .channels()
      .pipe(takeUntilDestroyed())
      .subscribe({ next: (items) => this.channels.set(items), error: () => this.channels.set([]) });
  }
  select(restaurant: RestaurantResponse): void {
    this.restaurant.set(restaurant);
    this.page = 0;
    this.load();
  }
  toggleHistory(): void {
    this.history.update((value) => !value);
    this.page = 0;
    this.load();
  }
  load(): void {
    const restaurant = this.restaurant();
    if (this.forRestaurant && !restaurant) {
      return;
    }
    this.loading.set(true);
    this.error.set('');
    this.orders.set([]);
    const raw = this.form.getRawValue();
    const filter = {
      pageNumber: this.page + 1,
      pageSize: this.size,
      startDate: raw.startDate ? new Date(raw.startDate + 'T00:00:00').toISOString() : null,
      endDate: raw.endDate ? new Date(raw.endDate + 'T23:59:59').toISOString() : null,
      orderStatusId: raw.orderStatusId || null,
      salesChannelId: raw.salesChannelId || null,
      orderUniqueIdentifier: raw.orderUniqueIdentifier,
    };
    const operation =
      this.forRestaurant && restaurant
        ? this.api.restaurant(restaurant.id, filter, this.history())
        : this.api.mine(filter, this.history());
    operation
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (page) => {
          this.orders.set(page.items);
          this.total.set(page.totalCount);
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  paginate(event: PageEvent): void {
    this.page = event.pageIndex;
    this.size = event.pageSize;
    this.load();
  }
}
