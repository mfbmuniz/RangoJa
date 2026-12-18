import { Component, DestroyRef, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { finalize } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { requestError } from '@app/core/http/request-error';
import { OrderApiService } from '../../services/order-api.service';
import type { OrderDetailsResponse } from '../../models/order.models';
@Component({
  selector: 'app-order-details',
  imports: [RouterLink, CurrencyPipe, DatePipe, MatButtonModule, MatProgressBarModule],
  templateUrl: './order-details.component.html',
  styleUrl: './order-details.component.scss',
})
export class OrderDetailsComponent {
  readonly orderId = Number(inject(ActivatedRoute).snapshot.paramMap.get('orderId'));
  private readonly api = inject(OrderApiService);
  private readonly destroyRef = inject(DestroyRef);
  readonly detail = signal<OrderDetailsResponse | null>(null);
  readonly actions = signal<string[]>([]);
  readonly loading = signal(false);
  readonly error = signal('');
  readonly actionError = signal('');
  constructor() {
    this.load();
  }
  load(): void {
    this.loading.set(true);
    this.error.set('');
    this.api
      .details(this.orderId)
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (detail) => this.detail.set(detail),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
    this.api
      .actions(this.orderId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (data) => this.actions.set(data.availableActions),
        error: (error: unknown) => this.actionError.set(requestError(error)),
      });
  }
}
