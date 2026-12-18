import { Component, DestroyRef, inject, signal, viewChild } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { finalize, Observable } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ContactEditorComponent } from '@app/modules/user/components/contact-editor/contact-editor.component';
import { contactRequests, type ContactsValue } from '@app/modules/user/models/contacts-value';
import type { RestaurantResponse } from '../../models/restaurant.models';
import { RestaurantApiService } from '../../services/restaurant-api.service';
import { requestError } from '@app/core/http/request-error';
@Component({
  selector: 'app-restaurant-form-dialog',
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatInputModule,
    MatFormFieldModule,
    MatSelectModule,
    ContactEditorComponent,
  ],
  templateUrl: './restaurant-form-dialog.component.html',
  styleUrl: './restaurant-form-dialog.component.scss',
})
export class RestaurantFormDialogComponent {
  readonly restaurant = inject<RestaurantResponse | null>(MAT_DIALOG_DATA);
  private readonly dialog = inject(MatDialogRef<RestaurantFormDialogComponent>);
  private readonly api = inject(RestaurantApiService);
  private readonly destroyRef = inject(DestroyRef);
  readonly editor = viewChild(ContactEditorComponent);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly contacts = signal<ContactsValue>(
    contactRequests(this.restaurant?.addresses ?? [], this.restaurant?.phones ?? []),
  );
  readonly form = inject(FormBuilder).nonNullable.group({
    name: [this.restaurant?.name ?? '', [Validators.required, Validators.maxLength(200)]],
    description: [this.restaurant?.description ?? ''],
    restaurantStatus: [this.restaurant?.restaurantStatus ?? 1, Validators.required],
  });
  save(): void {
    this.form.markAllAsTouched();
    if (this.busy() || this.form.invalid || !this.editor()?.validate()) {
      this.error.set(
        'Confira os campos. O restaurante precisa de pelo menos um endereço e um telefone.',
      );
      return;
    }
    this.busy.set(true);
    this.error.set('');
    const request = { ...this.form.getRawValue(), ...this.contacts() };
    const operation: Observable<unknown> = this.restaurant
      ? this.api.update(this.restaurant.id, request)
      : this.api.create(request);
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
