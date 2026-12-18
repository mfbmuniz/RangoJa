import { Component, DestroyRef, inject, signal, viewChild } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { finalize, switchMap } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { UserApiService } from '../../services/user-api.service';
import { SessionService } from '@app/core/security/session.service';
import { requestError } from '@app/core/http/request-error';
import { FeedbackService } from '@app/core/feedback/feedback.service';
import { ContactEditorComponent } from '../contact-editor/contact-editor.component';
import { contactRequests, type ContactsValue } from '../../models/contacts-value';
@Component({
  selector: 'app-profile',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatInputModule,
    MatFormFieldModule,
    MatProgressBarModule,
    ContactEditorComponent,
  ],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.scss',
})
export class ProfileComponent {
  private readonly api = inject(UserApiService);
  private readonly session = inject(SessionService);
  private readonly feedback = inject(FeedbackService);
  private readonly destroyRef = inject(DestroyRef);
  readonly editor = viewChild(ContactEditorComponent);
  readonly contacts = signal<ContactsValue>({ addresses: [], phones: [] });
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly loaded = signal(false);
  readonly error = signal('');
  readonly form = inject(FormBuilder).nonNullable.group({
    name: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    description: [''],
  });
  constructor() {
    this.load();
  }
  load(): void {
    this.loading.set(true);
    this.error.set('');
    this.api
      .current()
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (data) => {
          this.form.patchValue({
            name: data.profile.name,
            email: data.profile.email,
            description: data.profile.description ?? '',
          });
          this.contacts.set(contactRequests(data.profile.addresses, data.profile.phones));
          this.loaded.set(true);
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  save(): void {
    this.form.markAllAsTouched();
    if (this.saving() || this.form.invalid || !this.editor()?.validate()) {
      return;
    }
    this.saving.set(true);
    this.error.set('');
    this.api
      .updateProfile({ ...this.form.getRawValue(), ...this.contacts() })
      .pipe(
        switchMap(() => this.session.loadPrincipal()),
        finalize(() => this.saving.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => {
          this.feedback.success('Perfil atualizado.');
          this.load();
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
}
