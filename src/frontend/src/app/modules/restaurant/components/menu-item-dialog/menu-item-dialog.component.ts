import { Component, DestroyRef, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { finalize, forkJoin } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { requestError } from '@app/core/http/request-error';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { RestaurantMenuApiService } from '../../services/restaurant-menu-api.service';
import { RestaurantInventoryApiService } from '../../services/restaurant-inventory-api.service';
import type {
  RestaurantMenuItemResponse,
  RestaurantInventoryResponse,
  CategoryResponse,
  CustomizationTypeResponse,
  EnumOptionResponse,
} from '../../models/restaurant.models';
@Component({
  selector: 'app-menu-item-dialog',
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatInputModule,
    MatFormFieldModule,
    MatSelectModule,
    MatCheckboxModule,
  ],
  templateUrl: './menu-item-dialog.component.html',
  styleUrl: './menu-item-dialog.component.scss',
})
export class MenuItemDialogComponent {
  readonly data = inject<{
    restaurantId: number;
    menuId: number;
    item: RestaurantMenuItemResponse | null;
  }>(MAT_DIALOG_DATA);
  private readonly api = inject(RestaurantMenuApiService);
  private readonly inventoryApi = inject(RestaurantInventoryApiService);
  private readonly dialog = inject(MatDialogRef<MenuItemDialogComponent>);
  private readonly destroyRef = inject(DestroyRef);
  readonly busy = signal(false);
  readonly loading = signal(true);
  readonly error = signal('');
  readonly inventory = signal<RestaurantInventoryResponse[]>([]);
  readonly categories = signal<CategoryResponse[]>([]);
  readonly types = signal<EnumOptionResponse[]>([]);
  readonly groups = signal<CustomizationTypeResponse[]>([]);
  readonly form = inject(FormBuilder).nonNullable.group({
    name: [this.data.item?.name ?? '', Validators.required],
    description: [this.data.item?.description ?? '', Validators.required],
    categoryId: [this.data.item?.categoryId ?? 0, Validators.min(1)],
    inventoryId: inject(FormBuilder).control<number | null>(
      this.data.item?.inventoryId ?? null,
      Validators.required,
    ),
    price: [this.data.item?.price ?? 0, [Validators.required, Validators.min(0)]],
    preparationTimeMinutes: [
      this.data.item?.preparationTimeMinutes ?? 0,
      [Validators.required, Validators.min(0)],
    ],
    type: [this.data.item?.type ?? 0, Validators.min(1)],
    customizationTypeIds: [this.data.item?.customizationTypeIds ?? []],
    isAvailable: [this.data.item?.isAvailable ?? true],
    activeItem: [this.data.item?.activeItem ?? true],
    showOnMenuInitialPage: [this.data.item?.showOnMenuInitialPage ?? true],
    nutritionalInformation: [this.data.item?.nutritionalInformation ?? ''],
    ingredients: [this.data.item?.ingredients ?? ''],
  });
  constructor() {
    forkJoin({
      inventory: this.inventoryApi.available(this.data.restaurantId),
      categories: this.api.categories(),
      types: this.api.itemTypes(),
      groups: this.api.types(),
    })
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(),
      )
      .subscribe({
        next: (data) => {
          this.inventory.set(data.inventory);
          this.categories.set(data.categories);
          this.types.set(data.types);
          this.groups.set(data.groups.items);
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  save(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.busy() || this.loading()) {
      return;
    }
    this.busy.set(true);
    const request = this.form.getRawValue();
    const operation = this.data.item
      ? this.api.updateItem(this.data.restaurantId, this.data.menuId, this.data.item.id, request)
      : this.api.createItem(this.data.restaurantId, this.data.menuId, request);
    operation
      .pipe(
        finalize(() => this.busy.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => this.dialog.close(true),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
}
