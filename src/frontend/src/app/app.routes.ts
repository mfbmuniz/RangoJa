import { Routes } from '@angular/router';
import { authGuard, roleGuard } from './core/security/auth.guard';

const managementRoles = ['ADMIN', 'DEV', 'TECHSUPPORT', 'RESTAURANTOWNER', 'RESTAURANTEMPLOYEE'];
const operatorRoles = ['RESTAURANTOWNER', 'RESTAURANTEMPLOYEE'];

export const routes: Routes = [
  {
    path: 'login',
    data: { mode: 'login' },
    loadComponent: () =>
      import('./modules/authentication/components/auth-page/auth-page.component').then(
        (module) => module.AuthPageComponent,
      ),
  },
  {
    path: 'register',
    data: { mode: 'register' },
    loadComponent: () =>
      import('./modules/authentication/components/auth-page/auth-page.component').then(
        (module) => module.AuthPageComponent,
      ),
  },
  {
    path: 'forgot-password',
    data: { mode: 'forgot' },
    loadComponent: () =>
      import('./modules/authentication/components/auth-page/auth-page.component').then(
        (module) => module.AuthPageComponent,
      ),
  },
  {
    path: 'reset-password',
    data: { mode: 'reset' },
    loadComponent: () =>
      import('./modules/authentication/components/auth-page/auth-page.component').then(
        (module) => module.AuthPageComponent,
      ),
  },
  {
    path: 'app',
    canActivate: [authGuard],
    canActivateChild: [authGuard],
    loadComponent: () =>
      import('./core/layout/authenticated-layout/authenticated-layout.component').then(
        (module) => module.AuthenticatedLayoutComponent,
      ),
    children: [
      {
        path: '',
        pathMatch: 'full',
        loadComponent: () =>
          import('./modules/dashboard/components/dashboard/dashboard.component').then(
            (module) => module.DashboardComponent,
          ),
      },
      {
        path: 'profile',
        loadComponent: () =>
          import('./modules/user/components/profile/profile.component').then(
            (module) => module.ProfileComponent,
          ),
      },
      {
        path: 'users',
        canActivate: [roleGuard],
        data: { roles: ['ADMIN'] },
        loadComponent: () =>
          import('./modules/user/components/user-list/user-list.component').then(
            (module) => module.UserListComponent,
          ),
      },
      {
        path: 'restaurants',
        canActivate: [roleGuard],
        data: { roles: managementRoles },
        loadComponent: () =>
          import('./modules/restaurant/components/restaurant-list/restaurant-list.component').then(
            (module) => module.RestaurantListComponent,
          ),
      },
      {
        path: 'restaurant-workspace',
        canActivate: [roleGuard],
        data: { roles: managementRoles },
        loadComponent: () =>
          import('./modules/restaurant/components/restaurant-menus/restaurant-menus.component').then(
            (module) => module.RestaurantMenusComponent,
          ),
      },
      {
        path: 'inventory',
        canActivate: [roleGuard],
        data: { roles: managementRoles },
        loadComponent: () =>
          import('./modules/restaurant/components/restaurant-inventory/restaurant-inventory.component').then(
            (module) => module.RestaurantInventoryComponent,
          ),
      },
      {
        path: 'recipes',
        canActivate: [roleGuard],
        data: { roles: managementRoles },
        loadComponent: () =>
          import('./modules/restaurant/components/item-recipes/item-recipes.component').then(
            (module) => module.ItemRecipesComponent,
          ),
      },
      {
        path: 'customizations',
        canActivate: [roleGuard],
        data: { roles: managementRoles },
        loadComponent: () =>
          import('./modules/restaurant/components/customization-types/customization-types.component').then(
            (module) => module.CustomizationTypesComponent,
          ),
      },
      {
        path: 'owners',
        canActivate: [roleGuard],
        data: { roles: ['ADMIN'], kind: 'owners' },
        loadComponent: () =>
          import('./modules/restaurant/components/restaurant-people/restaurant-people.component').then(
            (module) => module.RestaurantPeopleComponent,
          ),
      },
      {
        path: 'employees',
        canActivate: [roleGuard],
        data: { roles: ['RESTAURANTOWNER'], kind: 'employees' },
        loadComponent: () =>
          import('./modules/restaurant/components/restaurant-people/restaurant-people.component').then(
            (module) => module.RestaurantPeopleComponent,
          ),
      },
      {
        path: 'orders/new',
        canActivate: [roleGuard],
        data: { roles: ['CLIENT', ...operatorRoles] },
        loadComponent: () =>
          import('./modules/order/components/create-order/create-order.component').then(
            (module) => module.CreateOrderComponent,
          ),
      },
      {
        path: 'orders/mine',
        canActivate: [roleGuard],
        data: { roles: ['CLIENT'], scope: 'mine' },
        loadComponent: () =>
          import('./modules/order/components/order-list/order-list.component').then(
            (module) => module.OrderListComponent,
          ),
      },
      {
        path: 'orders/history',
        canActivate: [roleGuard],
        data: { roles: ['CLIENT'], scope: 'mine', history: true },
        loadComponent: () =>
          import('./modules/order/components/order-list/order-list.component').then(
            (module) => module.OrderListComponent,
          ),
      },
      {
        path: 'orders/restaurant',
        canActivate: [roleGuard],
        data: { roles: operatorRoles, scope: 'restaurant' },
        loadComponent: () =>
          import('./modules/order/components/order-list/order-list.component').then(
            (module) => module.OrderListComponent,
          ),
      },
      {
        path: 'orders/:orderId/payment',
        loadComponent: () =>
          import('./modules/payment/components/payment/payment.component').then(
            (module) => module.PaymentComponent,
          ),
      },
      {
        path: 'orders/:orderId',
        loadComponent: () =>
          import('./modules/order/components/order-details/order-details.component').then(
            (module) => module.OrderDetailsComponent,
          ),
      },
      {
        path: 'settings',
        canActivate: [roleGuard],
        data: { roles: ['ADMIN', 'DEV'] },
        loadComponent: () =>
          import('./modules/application-settings/components/global-settings/global-settings.component').then(
            (module) => module.GlobalSettingsComponent,
          ),
      },
      {
        path: 'preferences',
        canActivate: [roleGuard],
        data: { roles: ['CLIENT'], title: 'Minhas preferências' },
        loadComponent: () =>
          import('./modules/user/components/placeholder/placeholder.component').then(
            (module) => module.PlaceholderComponent,
          ),
      },
      {
        path: 'support',
        canActivate: [roleGuard],
        data: { roles: ['CLIENT'], title: 'Falar com suporte' },
        loadComponent: () =>
          import('./modules/user/components/placeholder/placeholder.component').then(
            (module) => module.PlaceholderComponent,
          ),
      },
    ],
  },
  { path: '', pathMatch: 'full', redirectTo: 'login' },
  { path: '**', redirectTo: 'login' },
];
