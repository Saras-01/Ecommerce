
import { TestBed } from '@angular/core/testing';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpResponse
} from '@angular/common/http';
import { Observable, of } from 'rxjs';

import { AuthInterceptor } from './auth-interceptor';
import { TokenService } from '../services/token';

class MockHttpHandler implements HttpHandler {
  capturedRequest!: HttpRequest<unknown>;

  handle(request: HttpRequest<unknown>): Observable<HttpEvent<unknown>> {
    this.capturedRequest = request;
    return of(new HttpResponse({ status: 200 }));
  }
}

describe('AuthInterceptor', () => {
  let interceptor: AuthInterceptor;
  let tokenService: { getToken: () => string | null };
  let mockHandler: MockHttpHandler;

  beforeEach(() => {
    tokenService = {
      getToken: () => null
    };

    mockHandler = new MockHttpHandler();

    TestBed.configureTestingModule({
      providers: [
        AuthInterceptor,
        {
          provide: TokenService,
          useValue: tokenService
        }
      ]
    });

    interceptor = TestBed.inject(AuthInterceptor);
  });

  it('should be created', () => {
    expect(interceptor).toBeTruthy();
  });

  it('should attach JWT token when token exists', () => {
    tokenService.getToken = () => 'test-jwt-token';

    const request = new HttpRequest(
      'GET',
      'https://localhost:7099/api/Products'
    );

    interceptor.intercept(request, mockHandler);

    expect(
      mockHandler.capturedRequest.headers.get('Authorization')
    ).toBe('Bearer test-jwt-token');
  });

  it('should not attach Authorization header when token does not exist', () => {
    tokenService.getToken = () => null;

    const request = new HttpRequest(
      'GET',
      'https://localhost:7099/api/Products'
    );

    interceptor.intercept(request, mockHandler);

    expect(
      mockHandler.capturedRequest.headers.has('Authorization')
    ).toBe(false);
  });
});