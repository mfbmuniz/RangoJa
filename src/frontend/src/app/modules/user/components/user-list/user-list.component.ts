import { Component, DestroyRef, inject, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { finalize, filter, switchMap } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { UserApiService } from '../../services/user-api.service';
import type { UserResponse, UserSummaryResponse } from '../../models/user.models';
import { UserFormDialogComponent } from '../user-form-dialog/user-form-dialog.component';
import { ConfirmationDialogComponent } from '@app/core/feedback/confirmation-dialog/confirmation-dialog.component';
import { requestError } from '@app/core/http/request-error';
@Component({
  selector: 'app-user-list',
  imports: [
    MatButtonModule,
    MatProgressBarModule,
    ReactiveFormsModule,
    MatInputModule,
    MatFormFieldModule,
  ],
  templateUrl: './user-list.component.html',
  styleUrl: './user-list.component.scss',
})
export class UserListComponent {
  private readonly api = inject(UserApiService);
  private readonly dialog = inject(MatDialog);
  private readonly destroyRef = inject(DestroyRef);
  readonly search = new FormControl('', { nonNullable: true });
  readonly searchResults = signal<UserSummaryResponse[] | null>(null);
  readonly users = signal<UserResponse[]>([]);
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
        next: (users) => this.users.set(users),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  find(): void {
    this.loading.set(true);
    this.error.set('');
    this.api
      .search({ name: this.search.value, pageNumber: 1, pageSize: 100 })
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (page) => this.searchResults.set(page.items),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  editResult(id: number): void {
    this.api
      .get(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (user) => this.edit(user),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  edit(user: UserResponse | null): void {
    this.dialog
      .open(UserFormDialogComponent, {
        data: user,
        width: '850px',
        maxWidth: '96vw',
        disableClose: true,
      })
      .afterClosed()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((saved) => {
        if (saved) {
          this.load();
        }
      });
  }
  remove(user: UserResponse): void {
    this.dialog
      .open(ConfirmationDialogComponent, {
        data: `Remover o usuário ${user.name}?`,
        width: '420px',
      })
      .afterClosed()
      .pipe(
        filter(Boolean),
        switchMap(() => this.api.delete(user.id)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => this.load(),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
}
