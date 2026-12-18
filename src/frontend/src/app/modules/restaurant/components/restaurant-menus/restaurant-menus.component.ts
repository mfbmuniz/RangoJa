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
import { CurrencyPipe } from '@angular/common';
import { RestaurantMenuApiService } from '../../services/restaurant-menu-api.service';
import { MenuDialogComponent } from '../menu-dialog/menu-dialog.component';
import { MenuItemDialogComponent } from '../menu-item-dialog/menu-item-dialog.component';
import type {
  RestaurantMenuResponse,
  RestaurantMenuItemResponse,
} from '../../models/restaurant.models';
@Component({
  selector: 'app-restaurant-menus',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatPaginatorModule,
    MatProgressBarModule,
    RestaurantSelectorComponent,
    CurrencyPipe,
  ],
  templateUrl: './restaurant-menus.component.html',
  styleUrl: './restaurant-menus.component.scss',
})
export class RestaurantMenusComponent {
  private readonly api = inject(RestaurantMenuApiService);
  private readonly dialog = inject(MatDialog);
  private readonly session = inject(SessionService);
  private readonly destroyRef = inject(DestroyRef);
  readonly restaurant = signal<RestaurantResponse | null>(null);
  readonly menus = signal<RestaurantMenuResponse[]>([]);
  readonly menu = signal<RestaurantMenuResponse | null>(null);
  readonly items = signal<RestaurantMenuItemResponse[]>([]);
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
    this.menu.set(null);
    this.items.set([]);
    this.loadMenus();
  }
  loadMenus(): void {
    const restaurant = this.restaurant();
    if (!restaurant) {
      return;
    }
    this.loading.set(true);
    this.error.set('');
    this.api
      .menus(restaurant.id, { pageNumber: 1, pageSize: 100 })
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (page) => this.menus.set(page.items),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  selectMenu(menuId: number): void {
    this.menu.set(this.menus().find((menu) => menu.id === menuId) ?? null);
    this.page = 0;
    this.loadItems();
  }
  loadItems(): void {
    const restaurant = this.restaurant(),
      menu = this.menu();
    if (!restaurant || !menu) {
      return;
    }
    this.loading.set(true);
    this.error.set('');
    this.items.set([]);
    this.api
      .items(restaurant.id, menu.id, {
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
  editMenu(menu: RestaurantMenuResponse | null): void {
    const restaurant = this.restaurant();
    if (!restaurant) {
      return;
    }
    this.dialog
      .open(MenuDialogComponent, {
        data: { restaurantId: restaurant.id, menu },
        width: '650px',
        maxWidth: '96vw',
        disableClose: true,
      })
      .afterClosed()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((saved) => {
        if (saved) {
          this.loadMenus();
        }
      });
  }
  activate(menu: RestaurantMenuResponse): void {
    const restaurant = this.restaurant();
    if (!restaurant) {
      return;
    }
    this.dialog
      .open(ConfirmationDialogComponent, {
        data: `Ativar ${menu.name}? A API desativará os demais cardápios.`,
      })
      .afterClosed()
      .pipe(
        filter(Boolean),
        switchMap(() => this.api.activate(restaurant.id, menu.id)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => this.loadMenus(),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  removeMenu(menu: RestaurantMenuResponse): void {
    const restaurant = this.restaurant();
    if (!restaurant) {
      return;
    }
    this.dialog
      .open(ConfirmationDialogComponent, { data: `Remover o cardápio ${menu.name}?` })
      .afterClosed()
      .pipe(
        filter(Boolean),
        switchMap(() => this.api.deleteMenu(restaurant.id, menu.id)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => {
          this.menu.set(null);
          this.items.set([]);
          this.loadMenus();
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  editItem(item: RestaurantMenuItemResponse | null): void {
    const restaurant = this.restaurant(),
      menu = this.menu();
    if (!restaurant || !menu) {
      return;
    }
    this.dialog
      .open(MenuItemDialogComponent, {
        data: { restaurantId: restaurant.id, menuId: menu.id, item },
        width: '850px',
        maxWidth: '96vw',
        disableClose: true,
      })
      .afterClosed()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((saved) => {
        if (saved) {
          this.loadItems();
        }
      });
  }
  removeItem(item: RestaurantMenuItemResponse): void {
    const restaurant = this.restaurant(),
      menu = this.menu();
    if (!restaurant || !menu) {
      return;
    }
    this.dialog
      .open(ConfirmationDialogComponent, { data: `Remover o item ${item.name}?` })
      .afterClosed()
      .pipe(
        filter(Boolean),
        switchMap(() => this.api.deleteItem(restaurant.id, menu.id, item.id)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => this.loadItems(),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  paginate(event: PageEvent): void {
    this.page = event.pageIndex;
    this.size = event.pageSize;
    this.loadItems();
  }
}
