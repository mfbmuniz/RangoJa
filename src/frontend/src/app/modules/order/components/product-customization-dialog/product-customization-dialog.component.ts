import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { CurrencyPipe } from '@angular/common';
import { forkJoin, finalize } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { requestError } from '@app/core/http/request-error';
import { RestaurantMenuApiService } from '@app/modules/restaurant/services/restaurant-menu-api.service';
import type {
  ProductDetailsResponse,
  AvailableCustomizationResponse,
} from '@app/modules/restaurant/models/restaurant.models';
import type { CreateOrderItemRequest } from '../../models/order.models';
@Component({
  selector: 'app-product-customization-dialog',
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatCheckboxModule,
    CurrencyPipe,
  ],
  templateUrl: './product-customization-dialog.component.html',
  styleUrl: './product-customization-dialog.component.scss',
})
export class ProductCustomizationDialogComponent {
  readonly data = inject<{
    restaurantId: number;
    productId: number;
    existing?: CreateOrderItemRequest;
  }>(MAT_DIALOG_DATA);
  private readonly api = inject(RestaurantMenuApiService);
  private readonly dialog = inject(MatDialogRef<ProductCustomizationDialogComponent>);
  private readonly fb = inject(FormBuilder).nonNullable;
  readonly detail = signal<ProductDetailsResponse | null>(null);
  readonly extras = signal<AvailableCustomizationResponse[]>([]);
  readonly removed = signal<number[]>(this.data.existing?.removedIngredientIds ?? []);
  readonly loading = signal(true);
  readonly error = signal('');
  readonly form = this.fb.group({
    quantity: [this.data.existing?.quantity ?? 1, [Validators.required, Validators.min(1)]],
    observations: [this.data.existing?.observations ?? ''],
    extras: this.fb.array([this.extraGroup()]),
  });
  private extraGroup() {
    return this.fb.group({
      selected: [false],
      quantity: [1, [Validators.required, Validators.min(0.001)]],
    });
  }
  constructor() {
    forkJoin({
      detail: this.api.product(this.data.restaurantId, this.data.productId),
      extras: this.api.customizations(this.data.restaurantId, this.data.productId),
    })
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(),
      )
      .subscribe({
        next: (data) => {
          this.detail.set(data.detail);
          this.extras.set(data.extras);
          this.form.controls.extras.clear();
          for (const item of data.extras) {
            const group = this.extraGroup();
            const current = this.data.existing?.additionalIngredients.find(
              (value) => value.ingredientItemId === item.restaurantMenuItemId,
            );
            if (current) {
              group.patchValue({ selected: true, quantity: current.quantity });
            }
            this.form.controls.extras.push(group);
          }
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  toggleOriginal(id: number, keep: boolean): void {
    this.removed.update((items) => (keep ? items.filter((item) => item !== id) : [...items, id]));
  }
  confirm(): void {
    this.form.markAllAsTouched();
    if (this.loading() || this.form.invalid || !this.detail()) {
      return;
    }
    const raw = this.form.getRawValue();
    const request: CreateOrderItemRequest = {
      restaurantMenuItemId: this.data.productId,
      quantity: raw.quantity,
      observations: raw.observations,
      removedIngredientIds: this.removed(),
      additionalIngredients: raw.extras.flatMap((value, index) =>
        value.selected
          ? [
              {
                ingredientItemId: this.extras()[index].restaurantMenuItemId,
                quantity: value.quantity,
              },
            ]
          : [],
      ),
    };
    this.dialog.close({ name: this.detail()!.product.name, request });
  }
}
