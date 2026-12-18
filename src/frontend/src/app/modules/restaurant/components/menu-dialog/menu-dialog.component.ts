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
import { RestaurantMenuApiService } from '../../services/restaurant-menu-api.service';
import type { RestaurantMenuResponse } from '../../models/restaurant.models';
@Component({
  selector: 'app-menu-dialog',
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatInputModule,
    MatFormFieldModule,
  ],
  templateUrl: './menu-dialog.component.html',
  styleUrl: './menu-dialog.component.scss',
})
export class MenuDialogComponent {
  readonly data = inject<{ restaurantId: number; menu: RestaurantMenuResponse | null }>(
    MAT_DIALOG_DATA,
  );
  private readonly api = inject(RestaurantMenuApiService);
  private readonly dialog = inject(MatDialogRef<MenuDialogComponent>);
  private readonly destroyRef = inject(DestroyRef);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly form = inject(FormBuilder).nonNullable.group({
    name: [this.data.menu?.name ?? '', Validators.required],
    description: [this.data.menu?.description ?? ''],
    startMenuDate: [this.data.menu?.startMenuDate?.slice(0, 10) ?? ''],
    endMenuDate: [this.data.menu?.endMenuDate?.slice(0, 10) ?? ''],
  });
  save(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.busy()) {
      return;
    }
    this.busy.set(true);
    const raw = this.form.getRawValue();
    const request = {
      ...raw,
      startMenuDate: raw.startMenuDate || null,
      endMenuDate: raw.endMenuDate || null,
    };
    const operation = this.data.menu
      ? this.api.updateMenu(this.data.restaurantId, this.data.menu.id, request)
      : this.api.createMenu(this.data.restaurantId, request);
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
