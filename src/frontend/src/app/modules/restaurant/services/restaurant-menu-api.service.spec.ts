import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { RestaurantMenuApiService } from './restaurant-menu-api.service';
describe('RestaurantMenuApiService', () => {
  it('uses the server activation operation once, without updating other menus', () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const api = TestBed.inject(RestaurantMenuApiService),
      http = TestBed.inject(HttpTestingController);
    api.activate(3, 8).subscribe();
    const request = http.expectOne('/api/restaurants/3/menus/8/activate');
    expect(request.request.method).toBe('PATCH');
    request.flush({});
    http.verify();
  });
});
