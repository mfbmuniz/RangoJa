import { Component, DestroyRef, EventEmitter, Output, inject, signal } from '@angular/core';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { map, finalize } from 'rxjs';
import { SessionService } from '@app/core/security/session.service';
import { RestaurantApiService } from '../../services/restaurant-api.service';
import type { RestaurantResponse } from '../../models/restaurant.models';
import { requestError } from '@app/core/http/request-error';
@Component({
  selector: 'app-restaurant-selector',
  imports: [MatFormFieldModule, MatSelectModule, MatButtonModule],
  templateUrl: './restaurant-selector.component.html',
  styleUrl: './restaurant-selector.component.scss',
})
export class RestaurantSelectorComponent {
  @Output() readonly selected = new EventEmitter<RestaurantResponse>();
  private readonly api = inject(RestaurantApiService);
  private readonly session = inject(SessionService);
  private readonly destroyRef = inject(DestroyRef);
  readonly restaurants = signal<RestaurantResponse[]>([]);
  readonly error = signal('');
  readonly loading = signal(false);
  constructor() {
    this.load();
  }
  load(): void {
    this.loading.set(true);
    this.error.set('');
    const operation = this.session.hasRole('ADMIN', 'DEV', 'TECHSUPPORT')
      ? this.api.list()
      : this.api.mine({ pageNumber: 1, pageSize: 100 }).pipe(map((page) => page.items));
    operation
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (items) => this.restaurants.set(items),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  select(id: number): void {
    const restaurant = this.restaurants().find((item) => item.id === id);
    if (restaurant) {
      this.selected.emit(restaurant);
    }
  }
}
