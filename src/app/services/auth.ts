import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';

import { TokenService } from './token';

// Registration request
export interface RegisterRequest {
  name: string;
  email: string;
  password: string;
  confirmPassword: string;
}

// Login request
export interface LoginRequest {
  email: string;
  password: string;
}

// Login response from backend
export interface LoginResponse {
  token: string;
  role: string;
  name: string;
  email: string;
  expiry: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private apiUrl = 'https://localhost:7099/api/Auth';

  private currentUserSubject =
    new BehaviorSubject<LoginResponse | null>(null);

  currentUser$ = this.currentUserSubject.asObservable();

  isAuthenticated$: BehaviorSubject<boolean>;

  constructor(
    private http: HttpClient,
    private tokenService: TokenService
  ) {
    this.isAuthenticated$ = new BehaviorSubject<boolean>(
      this.tokenService.hasToken()
    );
  }

  // Register new user
  register(
    request: RegisterRequest
  ): Observable<{ message: string }> {

    return this.http.post<{ message: string }>(
      `${this.apiUrl}/register`,
      request
    );
  }

  // Login user
  login(
    request: LoginRequest
  ): Observable<LoginResponse> {

    return this.http.post<LoginResponse>(
      `${this.apiUrl}/login`,
      request
    ).pipe(

      tap(response => {

        // Store JWT token
        this.tokenService.saveToken(response.token);

        // Update current user
        this.currentUserSubject.next(response);

        // Update authentication status
        this.isAuthenticated$.next(true);

      })

    );
  }

  // Logout user
  logout(): void {

    this.tokenService.removeToken();

    this.currentUserSubject.next(null);

    this.isAuthenticated$.next(false);
  }

  // Get current logged-in user
  getCurrentUser(): LoginResponse | null {

    return this.currentUserSubject.value;
  }

  // Check whether logged-in user is Admin
  isAdmin(): boolean {

    return this.currentUserSubject.value?.role === 'Admin';
  }
}