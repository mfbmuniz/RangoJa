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
import { RestaurantInventoryApiService } from '../../services/restaurant-inventory-api.service';
import type {
  RestaurantInventoryResponse,
  EnumOptionResponse,
} from '../../models/restaurant.models';
@Component({
  selector: 'app-inventory-dialog',
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatInputModule,
    MatFormFieldModule,
    MatSelectModule,
  ],
  templateUrl: './inventory-dialog.component.html',
  styleUrl: './inventory-dialog.component.scss',
})
export class InventoryDialogComponent {
  readonly data = inject<{ restaurantId: number; item: RestaurantInventoryResponse | null }>(
    MAT_DIALOG_DATA,
  );
  private readonly api = inject(RestaurantInventoryApiService);
  private readonly dialog = inject(MatDialogRef<InventoryDialogComponent>);
  private readonly destroyRef = inject(DestroyRef);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly units = signal<EnumOptionResponse[]>([]);
  readonly form = inject(FormBuilder).nonNullable.group({
    name: [this.data.item?.name ?? '', Validators.required],
    description: [this.data.item?.description ?? ''],
    currentQuantity: [
      this.data.item?.currentQuantity ?? 0,
      [Validators.required, Validators.min(0)],
    ],
    minimumQuantity: [
      this.data.item?.minimumQuantity ?? 0,
      [Validators.required, Validators.min(0)],
    ],
    measurementUnit: [this.data.item?.measurementUnit ?? 0, Validators.min(1)],
  });
  constructor() {
    this.api
      .units()
      .pipe(takeUntilDestroyed())
      .subscribe({
        next: (units) => this.units.set(units),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  save(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.busy()) {
      return;
    }
    this.busy.set(true);
    const request = this.form.getRawValue();
    const operation = this.data.item
      ? this.api.update(this.data.restaurantId, this.data.item.id, request)
      : this.api.create(this.data.restaurantId, request);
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
