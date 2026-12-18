import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { authInterceptor } from './auth.interceptor';
import { SessionService } from '../security/session.service';
describe('authInterceptor', () => {
  let http: HttpClient;
  let requests: HttpTestingController;
  const logout = vi.fn();
  beforeEach(() => {
    logout.mockClear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        { provide: SessionService, useValue: { accessToken: signal('test-token'), logout } },
      ],
    });
    http = TestBed.inject(HttpClient);
    requests = TestBed.inject(HttpTestingController);
  });
  afterEach(() => requests.verify());
  it('attaches Bearer only to API requests', () => {
    http.get('/api/users/me').subscribe();
    const api = requests.expectOne('/api/users/me');
    expect(api.request.headers.get('Authorization')).toBe('Bearer test-token');
    api.flush({});
    http.get('https://example.invalid/resources').subscribe();
    const external = requests.expectOne('https://example.invalid/resources');
    expect(external.request.headers.has('Authorization')).toBe(false);
    external.flush({});
  });
  it('ends the session on an API 401', () => {
    http.get('/api/users/me').subscribe({ error: () => undefined });
    requests.expectOne('/api/users/me').flush({}, { status: 401, statusText: 'Unauthorized' });
    expect(logout).toHaveBeenCalledOnce();
  });
  it('keeps the session on a pending API operation', () => {
    http.get('/api/users/me').subscribe({ error: () => undefined });
    requests.expectOne('/api/users/me').flush({}, { status: 501, statusText: 'Not Implemented' });
    expect(logout).not.toHaveBeenCalled();
  });
});
