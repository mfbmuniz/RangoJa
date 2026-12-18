import { Component, DestroyRef, inject, signal } from '@angular/core';
import { ReactiveFormsModule, FormBuilder } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatDialog } from '@angular/material/dialog';
import { finalize, filter, switchMap } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { SessionService } from '@app/core/security/session.service';
import { requestError } from '@app/core/http/request-error';
import { ConfirmationDialogComponent } from '@app/core/feedback/confirmation-dialog/confirmation-dialog.component';
import { RestaurantSelectorComponent } from '../restaurant-selector/restaurant-selector.component';
import type { RestaurantResponse } from '../../models/restaurant.models';
import { RestaurantInventoryApiService } from '../../services/restaurant-inventory-api.service';
import { InventoryDialogComponent } from '../inventory-dialog/inventory-dialog.component';
import type { RestaurantInventoryResponse } from '../../models/restaurant.models';
@Component({
  selector: 'app-restaurant-inventory',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatPaginatorModule,
    MatProgressBarModule,
    RestaurantSelectorComponent,
  ],
  templateUrl: './restaurant-inventory.component.html',
  styleUrl: './restaurant-inventory.component.scss',
})
export class RestaurantInventoryComponent {
  private readonly api = inject(RestaurantInventoryApiService);
  private readonly dialog = inject(MatDialog);
  private readonly session = inject(SessionService);
  private readonly destroyRef = inject(DestroyRef);
  readonly restaurant = signal<RestaurantResponse | null>(null);
  readonly items = signal<RestaurantInventoryResponse[]>([]);
  readonly loading = signal(false);
  readonly error = signal('');
  readonly total = signal(0);
  readonly form = inject(FormBuilder).nonNullable.group({ name: [''] });
  page = 0;
  size = 20;
  canCreate(): boolean {
    return this.session.hasRole('ADMIN', 'DEV', 'TECHSUPPORT', 'RESTAURANTOWNER');
  }
  select(restaurant: RestaurantResponse): void {
    this.restaurant.set(restaurant);
    this.page = 0;
    this.load();
  }
  load(): void {
    const restaurant = this.restaurant();
    if (!restaurant) {
      return;
    }
    this.loading.set(true);
    this.error.set('');
    this.items.set([]);
    this.api
      .list(restaurant.id, {
        pageNumber: this.page + 1,
        pageSize: this.size,
        name: this.form.controls.name.value,
      })
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (page) => {
          this.items.set(page.items);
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
  edit(item: RestaurantInventoryResponse | null): void {
    const restaurant = this.restaurant();
    if (!restaurant) {
      return;
    }
    this.dialog
      .open(InventoryDialogComponent, {
        data: { restaurantId: restaurant.id, item },
        width: '650px',
        maxWidth: '96vw',
        disableClose: true,
      })
      .afterClosed()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((saved) => {
        if (saved) {
          this.load();
        }
      });
  }
  remove(item: RestaurantInventoryResponse): void {
    const restaurant = this.restaurant();
    if (!restaurant) {
      return;
    }
    this.dialog
      .open(ConfirmationDialogComponent, { data: `Remover ${item.name} do estoque?` })
      .afterClosed()
      .pipe(
        filter(Boolean),
        switchMap(() => this.api.delete(restaurant.id, item.id)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => this.load(),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
}
