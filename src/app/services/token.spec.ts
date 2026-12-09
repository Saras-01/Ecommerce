
import { TestBed } from '@angular/core/testing';
import { TokenService } from './token';

describe('TokenService', () => {
  let service: TokenService;

  beforeEach(() => {
    localStorage.clear();

    TestBed.configureTestingModule({
      providers: [TokenService]
    });

    service = TestBed.inject(TokenService);
  });

  afterEach(() => {
    localStorage.clear();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should save the token', () => {
    service.saveToken('test-jwt-token');

    expect(service.getToken()).toBe('test-jwt-token');
  });

  it('should return null when no token exists', () => {
    expect(service.getToken()).toBeNull();
  });

  it('should remove the token', () => {
    service.saveToken('test-jwt-token');

    service.removeToken();

    expect(service.getToken()).toBeNull();
  });

  it('should return true when a token exists', () => {
    service.saveToken('test-jwt-token');

    expect(service.hasToken()).toBe(true);
  });

  it('should return false when no token exists', () => {
    expect(service.hasToken()).toBe(false);
  });
});
