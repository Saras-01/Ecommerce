import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject, tap } from 'rxjs';

import { CartResponse } from '../models/cart-response';
import { CartItem } from '../models/cart-item';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private readonly apiUrl = 'https://localhost:7099/api/Cart';

  private cartSubject = new BehaviorSubject<CartResponse>({
    cartId: 0,
    cartItems: [],
    totalAmount: 0
  });

  cart$ = this.cartSubject.asObservable();

  constructor(private http: HttpClient) {}

  // Get cart from backend
  getCart(): Observable<CartResponse> {
    return this.http.get<CartResponse>(this.apiUrl).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  // Add product to cart
  addToCart(productId: number, quantity: number = 1): Observable<CartResponse> {
    return this.http.post<CartResponse>(
      `${this.apiUrl}/items`,
      { productId, quantity }
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  // Update cart item quantity
  updateQuantity(
    cartItemId: number,
    quantity: number
  ): Observable<CartResponse> {
    return this.http.put<CartResponse>(
      `${this.apiUrl}/items/${cartItemId}`,
      { quantity }
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  // Remove one cart item
  removeFromCart(cartItemId: number): Observable<CartResponse> {
    return this.http.delete<CartResponse>(
      `${this.apiUrl}/items/${cartItemId}`
    ).pipe(
      tap(cart => this.cartSubject.next(cart))
    );
  }

  // Clear entire cart
  clearCart(): Observable<void> {
    return this.http.delete<void>(
      `${this.apiUrl}/clear`
    ).pipe(
      tap(() => {
        this.cartSubject.next({
          cartId: 0,
          cartItems: [],
          totalAmount: 0
        });
      })
    );
  }

  // Get current cart items
  getCartItems(): CartItem[] {
    return this.cartSubject.value.cartItems;
  }

  // Get cart count
  getCartCount(): number {
    return this.cartSubject.value.cartItems.reduce(
      (total, item) => total + item.quantity,
      0
    );
  }

  // Get subtotal
  getSubtotal(): number {
    return this.cartSubject.value.totalAmount;
  }
}