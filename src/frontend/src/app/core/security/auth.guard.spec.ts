import { TestBed } from '@angular/core/testing';
import {
  ActivatedRouteSnapshot,
  Router,
  RouterStateSnapshot,
  provideRouter,
} from '@angular/router';
import { SessionService } from './session.service';
import { authGuard, roleGuard } from './auth.guard';
describe('access guards', () => {
  const session = { isAuthenticated: vi.fn(), hasRole: vi.fn() };
  beforeEach(() => {
    session.isAuthenticated.mockReset();
    session.hasRole.mockReset();
    TestBed.configureTestingModule({
      providers: [provideRouter([]), { provide: SessionService, useValue: session }],
    });
  });
  it('redirects an expired session to login', () => {
    session.isAuthenticated.mockReturnValue(false);
    const result = TestBed.runInInjectionContext(() =>
      authGuard({} as ActivatedRouteSnapshot, {} as RouterStateSnapshot),
    );
    expect(TestBed.inject(Router).serializeUrl(result as ReturnType<Router['createUrlTree']>)).toBe(
      '/login',
    );
  });
  it('denies a role-restricted route without matching access', () => {
    session.hasRole.mockReturnValue(false);
    const route = new ActivatedRouteSnapshot();
    route.data = { roles: ['ADMIN'] };
    const result = TestBed.runInInjectionContext(() => roleGuard(route, {} as RouterStateSnapshot));
    expect(result).not.toBe(true);
    expect(session.hasRole).toHaveBeenCalledWith('ADMIN');
  });
});
