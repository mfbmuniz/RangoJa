import { Component, DestroyRef, inject, signal } from '@angular/core';
import { ReactiveFormsModule, FormBuilder } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatDialog } from '@angular/material/dialog';
import { finalize, filter, switchMap } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { SessionService } from '@app/core/security/session.service';
import { requestError } from '@app/core/http/request-error';
import { ConfirmationDialogComponent } from '@app/core/feedback/confirmation-dialog/confirmation-dialog.component';
import { RestaurantSelectorComponent } from '../restaurant-selector/restaurant-selector.component';
import type { RestaurantResponse } from '../../models/restaurant.models';
import { RestaurantMenuApiService } from '../../services/restaurant-menu-api.service';
import type { CustomizationTypeResponse } from '../../models/restaurant.models';
@Component({
  selector: 'app-customization-types',
  imports: [MatButtonModule, MatProgressBarModule],
  templateUrl: './customization-types.component.html',
  styleUrl: './customization-types.component.scss',
})
export class CustomizationTypesComponent {
  private readonly api = inject(RestaurantMenuApiService);
  private readonly destroyRef = inject(DestroyRef);
  readonly types = signal<CustomizationTypeResponse[]>([]);
  readonly loading = signal(false);
  readonly error = signal('');
  constructor() {
    this.load();
  }
  load(): void {
    this.loading.set(true);
    this.error.set('');
    this.api
      .types()
      .pipe(
        finalize(() => this.loading.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (page) => this.types.set(page.items),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
}
