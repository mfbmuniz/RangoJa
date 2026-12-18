import { Component, DestroyRef, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CurrencyPipe } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { finalize } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { requestError } from '@app/core/http/request-error';
import { PaymentApiService } from '../../services/payment-api.service';
import type { PaymentProviderResponse, PaymentResponse } from '../../models/payment.models';
import { PaymentStatus } from '../../enums/payment-status';
@Component({
  selector: 'app-payment',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    CurrencyPipe,
    MatButtonModule,
    MatFormFieldModule,
    MatSelectModule,
    MatProgressBarModule,
  ],
  templateUrl: './payment.component.html',
  styleUrl: './payment.component.scss',
})
export class PaymentComponent {
  readonly orderId = Number(inject(ActivatedRoute).snapshot.paramMap.get('orderId'));
  private readonly api = inject(PaymentApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly router = inject(Router);
  readonly providers = signal<PaymentProviderResponse[]>([]);
  readonly payment = signal<PaymentResponse | null>(null);
  readonly loading = signal(false);
  readonly submitting = signal(false);
  readonly error = signal('');
  readonly paymentStatus = PaymentStatus;
  readonly form = inject(FormBuilder).nonNullable.group({
    paymentProviderId: [0, Validators.min(1)],
  });
  constructor() {
    this.load();
    this.api
      .get(this.orderId)
      .pipe(takeUntilDestroyed())
      .subscribe({ next: (data) => this.payment.set(data), error: () => this.payment.set(null) });
  }
  load(): void {
    this.loading.set(true);
    this.error.set('');
    this.providers.set([]);
    this.api
      .available(this.orderId)
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (providers) => this.providers.set(providers),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.submitting()) {
      return;
    }
    this.submitting.set(true);
    this.error.set('');
    this.api
      .process(this.orderId, this.form.getRawValue())
      .pipe(
        finalize(() => this.submitting.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (payment) => {
          this.payment.set(payment);
          if (payment.status === PaymentStatus.Approved) {
            void this.router.navigate(['/app/orders/mine']);
          } else {
            this.load();
          }
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  label(status: PaymentStatus): string {
    return (
      {
        [PaymentStatus.Pending]: 'Pendente',
        [PaymentStatus.Approved]: 'Aprovado',
        [PaymentStatus.Declined]: 'Recusado',
        [PaymentStatus.Canceled]: 'Cancelado',
      }[status] ?? 'Status informado pela API'
    );
  }
}
