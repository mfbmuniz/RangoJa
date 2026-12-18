import { Component, DestroyRef, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatDialog } from '@angular/material/dialog';
import { finalize, filter, switchMap } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { SessionService } from '@app/core/security/session.service';
import { ConfirmationDialogComponent } from '@app/core/feedback/confirmation-dialog/confirmation-dialog.component';
import { FeedbackService } from '@app/core/feedback/feedback.service';
import { requestError } from '@app/core/http/request-error';
import { RestaurantSelectorComponent } from '../restaurant-selector/restaurant-selector.component';
import { RestaurantMenuApiService } from '../../services/restaurant-menu-api.service';
import { MenuItemType } from '../../enums/menu-item-type';
import type {
  RestaurantResponse,
  RestaurantMenuItemResponse,
} from '../../models/restaurant.models';
@Component({
  selector: 'app-item-recipes',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatProgressBarModule,
    RestaurantSelectorComponent,
  ],
  templateUrl: './item-recipes.component.html',
  styleUrl: './item-recipes.component.scss',
})
export class ItemRecipesComponent {
  private readonly api = inject(RestaurantMenuApiService);
  private readonly session = inject(SessionService);
  private readonly dialog = inject(MatDialog);
  private readonly feedback = inject(FeedbackService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder).nonNullable;
  readonly restaurant = signal<RestaurantResponse | null>(null);
  readonly products = signal<RestaurantMenuItemResponse[]>([]);
  readonly ingredients = signal<RestaurantMenuItemResponse[]>([]);
  readonly product = signal<RestaurantMenuItemResponse | null>(null);
  readonly hasRecipe = signal(false);
  readonly loaded = signal(false);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly form = this.fb.group({ ingredients: this.fb.array([this.ingredientGroup()]) });
  private ingredientGroup() {
    return this.fb.group({
      ingredientItemId: [0, Validators.min(1)],
      quantity: [1, [Validators.required, Validators.min(0.001)]],
    });
  }
  canCreate(): boolean {
    return this.session.hasRole('ADMIN', 'DEV', 'TECHSUPPORT', 'RESTAURANTOWNER');
  }
  select(restaurant: RestaurantResponse): void {
    this.restaurant.set(restaurant);
    this.product.set(null);
    this.loaded.set(false);
    this.products.set([]);
    this.error.set('');
    this.busy.set(true);
    this.api
      .products(restaurant.id, { pageNumber: 1, pageSize: 100 })
      .pipe(
        finalize(() => this.busy.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (page) => this.products.set(page.items),
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  selectProduct(id: number): void {
    const restaurant = this.restaurant(),
      product = this.products().find((item) => item.id === id);
    if (!restaurant || !product) {
      return;
    }
    this.product.set(product);
    this.loaded.set(false);
    this.error.set('');
    this.busy.set(true);
    this.api
      .product(restaurant.id, id)
      .pipe(
        switchMap((detail) => {
          this.hasRecipe.set(detail.recipe !== null);
          this.form.controls.ingredients.clear();
          for (const ingredient of detail.recipe?.ingredients ?? []) {
            const group = this.ingredientGroup();
            group.patchValue(ingredient);
            this.form.controls.ingredients.push(group);
          }
          return this.api.items(restaurant.id, product.restaurantMenuId, {
            pageNumber: 1,
            pageSize: 100,
            type: MenuItemType.CustomizationItem,
          });
        }),
        finalize(() => this.busy.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (page) => {
          this.ingredients.set(page.items);
          this.loaded.set(true);
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  add(): void {
    this.form.controls.ingredients.push(this.ingredientGroup());
  }
  remove(index: number): void {
    this.form.controls.ingredients.removeAt(index);
  }
  save(): void {
    const restaurant = this.restaurant(),
      product = this.product();
    this.form.markAllAsTouched();
    if (
      !restaurant ||
      !product ||
      this.form.invalid ||
      !this.form.controls.ingredients.length ||
      this.busy()
    ) {
      return;
    }
    this.busy.set(true);
    const request = this.form.getRawValue();
    const operation = this.hasRecipe()
      ? this.api.updateRecipe(restaurant.id, product.id, request)
      : this.api.createRecipe(restaurant.id, product.id, request);
    operation
      .pipe(
        finalize(() => this.busy.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => {
          this.feedback.success('Receita salva.');
          this.hasRecipe.set(true);
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
  delete(): void {
    const restaurant = this.restaurant(),
      product = this.product();
    if (!restaurant || !product) {
      return;
    }
    this.dialog
      .open(ConfirmationDialogComponent, { data: 'Remover a composição desta receita?' })
      .afterClosed()
      .pipe(
        filter(Boolean),
        switchMap(() => this.api.deleteRecipe(restaurant.id, product.id)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => {
          this.hasRecipe.set(false);
          this.form.controls.ingredients.clear();
        },
        error: (error: unknown) => this.error.set(requestError(error)),
      });
  }
}
