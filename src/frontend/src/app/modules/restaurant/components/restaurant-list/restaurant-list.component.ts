import { Component, DestroyRef, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { finalize, filter, switchMap } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { SessionService } from '@app/core/security/session.service';
import { requestError } from '@app/core/http/request-error';
import { FeedbackService } from '@app/core/feedback/feedback.service';
import { ConfirmationDialogComponent } from '@app/core/feedback/confirmation-dialog/confirmation-dialog.component';
import { RestaurantFormDialogComponent } from '../restaurant-form-dialog/restaurant-form-dialog.component';
import { RestaurantApiService } from '../../services/restaurant-api.service';
import type { RestaurantResponse } from '../../models/restaurant.models';
@Component({
  selector: 'app-restaurant-list',
  imports: [MatButtonModule, MatProgressBarModule],
  templateUrl: './restaurant-list.component.html',
  styleUrl: './restaurant-list.component.scss',
})
export class RestaurantListComponent {
  readonly session = inject(SessionService);
  private readonly api = inject(RestaurantApiService);
  private readonly dialog = inject(MatDialog);
  private readonly feedback = inject(FeedbackService);
  private readonly destroyRef = inject(DestroyRef);
  readonly restaurants = signal<RestaurantResponse[]>([]);
  readonly loading = signal(false);
  readonly error = signal('');
  constructor() {
    this.load();
  }
  load(): void {
    this.loading.set(true);
    this.error.set('');
    this.api
      .list()
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (data) => this.restaurants.set(data),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  edit(restaurant: RestaurantResponse | null): void {
    this.dialog
      .open(RestaurantFormDialogComponent, {
        data: restaurant,
        width: '850px',
        maxWidth: '96vw',
        disableClose: true,
      })
      .afterClosed()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((saved) => {
        if (saved) {
          this.feedback.success('Restaurante salvo.');
          this.load();
        }
      });
  }
  remove(restaurant: RestaurantResponse): void {
    this.dialog
      .open(ConfirmationDialogComponent, {
        data: `Remover o restaurante ${restaurant.name}?`,
        width: '420px',
      })
      .afterClosed()
      .pipe(
        filter(Boolean),
        switchMap(() => this.api.delete(restaurant.id)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => {
          this.feedback.success('Restaurante removido.');
          this.load();
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
}
