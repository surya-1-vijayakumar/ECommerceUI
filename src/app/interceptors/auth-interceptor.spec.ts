
import { TestBed } from '@angular/core/testing';
import {
  HttpClient,
  provideHttpClient,
  withInterceptors
} from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';

import { authInterceptor } from './auth-interceptor';
import { TokenService } from '../services/token';

describe('authInterceptor', () => {
  let http: HttpClient;
  let httpTestingController: HttpTestingController;
  let token = '';

  const tokenServiceMock = {
    getToken: () => token
  };

  beforeEach(() => {
    token = '';

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(
          withInterceptors([authInterceptor])
        ),
        provideHttpClientTesting(),
        {
          provide: TokenService,
          useValue: tokenServiceMock
        }
      ]
    });

    http = TestBed.inject(HttpClient);
    httpTestingController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTestingController.verify();
  });

  it('should add Authorization header when token exists', () => {
    token = 'test-jwt-token';

    http.get('/api/products').subscribe();

    const request = httpTestingController.expectOne('/api/products');

    expect(request.request.headers.get('Authorization'))
      .toBe('Bearer test-jwt-token');

    request.flush([]);
  });

  it('should not add Authorization header when token does not exist', () => {
    token = '';

    http.get('/api/products').subscribe();

    const request = httpTestingController.expectOne('/api/products');

    expect(request.request.headers.has('Authorization'))
      .toBe(false);

    request.flush([]);
  });
});
