import { inject, Injectable, signal, computed } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, of, switchMap, tap } from 'rxjs';
import { AuthenticationApiService } from '../../modules/authentication/services/authentication-api.service';
import { UserApiService } from '../../modules/user/services/user-api.service';
import type { LoginRequest } from '../../modules/authentication/models/authentication.models';
import type { AuthenticatedUserResponse } from '../../modules/user/models/user.models';
import { requestError } from '../http/request-error';
@Injectable({ providedIn: 'root' })
export class SessionService {
  private readonly authentication = inject(AuthenticationApiService);
  private readonly users = inject(UserApiService);
  private readonly router = inject(Router);
  readonly accessToken = signal<string | null>(null);
  readonly principal = signal<AuthenticatedUserResponse | null>(null);
  readonly profileError = signal('');
  private expiresAt = 0;
  private expiryTimer: ReturnType<typeof setTimeout> | undefined;
  readonly roles = computed(() => this.principal()?.roles ?? []);
  readonly permissions = computed(() => this.principal()?.permissions ?? []);
  hasRole(...roles: string[]): boolean {
    return roles.some((role) => this.roles().includes(role));
  }
  isAuthenticated(): boolean {
    return !!this.accessToken() && this.expiresAt > Date.now();
  }
  login(request: LoginRequest) {
    return this.authentication.login(request).pipe(
      tap((response) => {
        this.accessToken.set(response.accessToken);
        this.expiresAt = Date.parse(response.expiresAt);
        clearTimeout(this.expiryTimer);
        this.expiryTimer = setTimeout(
          () => this.logout(),
          Math.max(0, this.expiresAt - Date.now()),
        );
      }),
      switchMap(() => this.loadPrincipal()),
    );
  }
  loadPrincipal() {
    this.profileError.set('');
    return this.users.current().pipe(
      tap((principal) => this.principal.set(principal)),
      catchError((error: unknown) => {
        this.principal.set(null);
        this.profileError.set(requestError(error));
        return of(null);
      }),
    );
  }
  logout(): void {
    clearTimeout(this.expiryTimer);
    this.accessToken.set(null);
    this.principal.set(null);
    this.expiresAt = 0;
    this.profileError.set('');
    void this.router.navigate(['/login']);
  }
}
