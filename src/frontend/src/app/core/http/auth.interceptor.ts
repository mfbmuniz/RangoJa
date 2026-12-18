import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { SessionService } from '../security/session.service';
export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const session = inject(SessionService);
  const isApi =
    request.url === environment.apiBaseUrl || request.url.startsWith(environment.apiBaseUrl + '/');
  const token = session.accessToken();
  const authenticatedRequest =
    isApi && token ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } }) : request;
  return next(authenticatedRequest).pipe(
    catchError((error: unknown) => {
      if (
        isApi &&
        typeof error === 'object' &&
        error !== null &&
        'status' in error &&
        error.status === 401 &&
        token
      ) {
        session.logout();
      }
      return throwError(() => error);
    }),
  );
};
