import { Component, DestroyRef, inject, signal, viewChild } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { finalize } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ContactEditorComponent } from '../contact-editor/contact-editor.component';
import { contactRequests, type ContactsValue } from '../../models/contacts-value';
import type { UserResponse, RoleResponse } from '../../models/user.models';
import { UserApiService } from '../../services/user-api.service';
import { requestError } from '@app/core/http/request-error';
@Component({
  selector: 'app-user-form-dialog',
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatButtonModule,
    MatInputModule,
    MatFormFieldModule,
    MatSelectModule,
    ContactEditorComponent,
  ],
  templateUrl: './user-form-dialog.component.html',
  styleUrl: './user-form-dialog.component.scss',
})
export class UserFormDialogComponent {
  readonly user = inject<UserResponse | null>(MAT_DIALOG_DATA);
  private readonly dialog = inject(MatDialogRef<UserFormDialogComponent>);
  private readonly api = inject(UserApiService);
  private readonly destroyRef = inject(DestroyRef);
  readonly editor = viewChild(ContactEditorComponent);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly roleError = signal('');
  readonly roles = signal<RoleResponse[]>([]);
  readonly contacts = signal<ContactsValue>(
    contactRequests(this.user?.addresses ?? [], this.user?.phones ?? []),
  );
  readonly form = inject(FormBuilder).nonNullable.group({
    name: [this.user?.name ?? '', Validators.required],
    email: [this.user?.email ?? '', [Validators.required, Validators.email]],
    password: [''],
    description: [this.user?.description ?? ''],
    userStatus: [this.user?.userStatus ?? 1],
    roles: [[] as string[]],
  });
  constructor() {
    if (!this.user) {
      this.form.controls.password.addValidators([Validators.required, Validators.minLength(6)]);
    }
    this.api
      .roles()
      .pipe(takeUntilDestroyed())
      .subscribe({
        next: (roles) => this.roles.set(roles),
        error: (error: unknown) => this.roleError.set(requestError(error)),
      });
  }
  save(): void {
    this.form.markAllAsTouched();
    if (this.busy() || this.form.invalid || !this.editor()?.validate()) {
      return;
    }
    this.busy.set(true);
    this.error.set('');
    const raw = this.form.getRawValue();
    const operation = this.user
      ? this.api.update(this.user.id, {
          name: raw.name,
          email: raw.email,
          description: raw.description,
          userStatus: raw.userStatus,
          ...this.contacts(),
        })
      : this.api.create({
          name: raw.name,
          email: raw.email,
          password: raw.password,
          description: raw.description,
          roles: raw.roles,
          ...this.contacts(),
        });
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
  assignRole(): void {
    if (!this.user || !this.form.controls.roles.value.length || this.busy()) {
      return;
    }
    const role = this.form.controls.roles.value[0];
    this.busy.set(true);
    this.api
      .assignRole(this.user.id, role)
      .pipe(
        finalize(() => this.busy.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => {
          this.form.controls.roles.setValue([]);
          this.error.set('');
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
}
