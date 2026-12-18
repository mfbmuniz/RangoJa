import { Component, DestroyRef, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { finalize } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { requestError } from '@app/core/http/request-error';
import { FeedbackService } from '@app/core/feedback/feedback.service';
import { ApplicationSettingsApiService } from '../../services/application-settings-api.service';
@Component({
  selector: 'app-global-settings',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressBarModule,
  ],
  templateUrl: './global-settings.component.html',
  styleUrl: './global-settings.component.scss',
})
export class GlobalSettingsComponent {
  private readonly api = inject(ApplicationSettingsApiService);
  private readonly feedback = inject(FeedbackService);
  private readonly destroyRef = inject(DestroyRef);
  readonly loaded = signal(false);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly form = inject(FormBuilder).nonNullable.group({
    serviceTax: [0, [Validators.required, Validators.min(0)]],
    maxDeliveryRadius: [0, [Validators.required, Validators.min(0.001)]],
    description: [''],
  });
  constructor() {
    this.load();
  }
  load(): void {
    this.busy.set(true);
    this.error.set('');
    this.api
      .get()
      .pipe(
        finalize(() => this.busy.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (data) => {
          this.form.patchValue({ ...data, description: data.description ?? '' });
          this.loaded.set(true);
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  save(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.busy()) {
      return;
    }
    this.busy.set(true);
    this.api
      .update(this.form.getRawValue())
      .pipe(
        finalize(() => this.busy.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => this.feedback.success('Configurações atualizadas.'),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
}
