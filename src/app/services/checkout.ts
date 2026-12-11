import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  CheckoutRequest,
  CheckoutResponse
} from '../models/checkout';

@Injectable({
  providedIn: 'root'
})
export class CheckoutService {

  private readonly apiUrl =
    'https://localhost:7099/api/Checkout';

  constructor(private http: HttpClient) {}

  checkout(
    request: CheckoutRequest
  ): Observable<CheckoutResponse> {

    return this.http.post<CheckoutResponse>(
      this.apiUrl,
      request
    );
  }
}