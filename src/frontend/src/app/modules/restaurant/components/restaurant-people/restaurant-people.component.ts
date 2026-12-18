import { Component, DestroyRef, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { finalize } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { requestError } from '@app/core/http/request-error';
import { FeedbackService } from '@app/core/feedback/feedback.service';
import { UserApiService } from '@app/modules/user/services/user-api.service';
import type { UserSummaryResponse } from '@app/modules/user/models/user.models';
import { RestaurantSelectorComponent } from '../restaurant-selector/restaurant-selector.component';
import { RestaurantApiService } from '../../services/restaurant-api.service';
import type {
  RestaurantResponse,
  RestaurantOwnerResponse,
  RestaurantEmployeeResponse,
} from '../../models/restaurant.models';
@Component({
  selector: 'app-restaurant-people',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatProgressBarModule,
    RestaurantSelectorComponent,
  ],
  templateUrl: './restaurant-people.component.html',
  styleUrl: './restaurant-people.component.scss',
})
export class RestaurantPeopleComponent {
  readonly owners = inject(ActivatedRoute).snapshot.data['kind'] === 'owners';
  private readonly api = inject(RestaurantApiService);
  private readonly users = inject(UserApiService);
  private readonly feedback = inject(FeedbackService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder).nonNullable;
  readonly restaurant = signal<RestaurantResponse | null>(null);
  readonly links = signal<(RestaurantOwnerResponse | RestaurantEmployeeResponse)[]>([]);
  readonly candidates = signal<UserSummaryResponse[]>([]);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly selectedUser = signal<UserSummaryResponse | null>(null);
  readonly search = this.fb.group({
    name: ['', Validators.required],
    userId: [0, Validators.min(1)],
  });
  readonly person = this.fb.group({
    name: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: [''],
  });
  select(restaurant: RestaurantResponse): void {
    this.restaurant.set(restaurant);
    this.selectedUser.set(null);
    this.load();
  }
  load(): void {
    const restaurant = this.restaurant();
    if (!restaurant) {
      return;
    }
    this.busy.set(true);
    this.error.set('');
    const operation = this.owners
      ? this.api.owners(restaurant.id)
      : this.api.employees(restaurant.id);
    operation
      .pipe(
        finalize(() => this.busy.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (links) => this.links.set(links),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  find(): void {
    if (this.search.controls.name.invalid || this.busy()) {
      return;
    }
    this.busy.set(true);
    this.error.set('');
    this.users
      .search({ name: this.search.controls.name.value, pageNumber: 1, pageSize: 100 })
      .pipe(
        finalize(() => this.busy.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (page) => this.candidates.set(page.items),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  assign(): void {
    const restaurant = this.restaurant();
    if (!restaurant || this.search.controls.userId.invalid || this.busy()) {
      return;
    }
    this.busy.set(true);
    this.error.set('');
    const request = { userId: this.search.controls.userId.value };
    const operation = this.owners
      ? this.api.assignOwner(restaurant.id, request)
      : this.api.assignEmployee(restaurant.id, request);
    operation
      .pipe(
        finalize(() => this.busy.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => {
          this.feedback.success('Vínculo solicitado com sucesso.');
          this.load();
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  details(userId: number): void {
    const restaurant = this.restaurant();
    if (!restaurant) {
      return;
    }
    const operation = this.owners
      ? this.api.owner(restaurant.id, userId)
      : this.api.employee(restaurant.id, userId);
    this.error.set('');
    operation.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (detail) => {
        this.selectedUser.set(detail.user);
        this.person.patchValue({ name: detail.user.name, email: detail.user.email, password: '' });
      },
      error: (error: unknown) => this.error.set(requestError(error)),
    });
  }
  savePerson(): void {
    const restaurant = this.restaurant();
    this.person.markAllAsTouched();
    if (!restaurant || this.person.invalid || this.busy() || this.owners) {
      return;
    }
    const raw = this.person.getRawValue();
    if (!this.selectedUser() && !raw.password) {
      this.error.set('Informe uma senha inicial para o novo funcionário.');
      return;
    }
    this.busy.set(true);
    this.error.set('');
    const selected = this.selectedUser();
    const operation = selected
      ? this.api.updateEmployee(restaurant.id, selected.id, { name: raw.name, email: raw.email })
      : this.api.createEmployee(restaurant.id, raw);
    operation
      .pipe(
        finalize(() => this.busy.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => {
          this.feedback.success('Funcionário salvo.');
          this.load();
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  newPerson(): void {
    this.selectedUser.set(null);
    this.person.reset();
  }
}
