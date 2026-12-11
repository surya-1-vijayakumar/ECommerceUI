
import { TestBed } from '@angular/core/testing';
import { TokenService } from './token';

describe('TokenService', () => {
  let service: TokenService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(TokenService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should save and retrieve token', () => {
    service.setToken('test-token');
    expect(service.getToken()).toBe('test-token');
  });

  it('should save and retrieve role', () => {
    service.setRole('Customer');
    expect(service.getRole()).toBe('Customer');
  });

  it('should save user ID', () => {
    service.setUserId(1);
    expect(localStorage.getItem('userId')).toBe('1');
  });

  it('should clear authentication data', () => {
    service.setToken('test-token');
    service.setRole('Customer');
    service.setUserId(1);

    service.clearAuthData();

    expect(service.getToken()).toBeNull();
    expect(service.getRole()).toBeNull();
    expect(localStorage.getItem('userId')).toBeNull();
  });

  it('should identify logged-in user', () => {
    service.setToken('test-token');
    expect(service.isLoggedIn()).toBe(true);
  });

  it('should identify logged-out user', () => {
    service.clearAuthData();
    expect(service.isLoggedIn()).toBe(false);
  });
});
