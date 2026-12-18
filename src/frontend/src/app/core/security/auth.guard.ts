import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { SessionService } from './session.service';
export const authGuard: CanActivateFn = () =>
  inject(SessionService).isAuthenticated() || inject(Router).createUrlTree(['/login']);
export const roleGuard: CanActivateFn = (route) => {
  const session = inject(SessionService);
  const roles = route.data['roles'] as string[] | undefined;
  return !roles || session.hasRole(...roles) || inject(Router).createUrlTree(['/app']);
};
