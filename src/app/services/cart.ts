import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

import { Product } from '../models/product';
import { CartItem } from '../models/cart-item';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private readonly CART_STORAGE_KEY = 'shopease_cart';

  private cartSubject = new BehaviorSubject<CartItem[]>(
    this.loadCart()
  );

  cartItems$ = this.cartSubject.asObservable();

  constructor() {}

  private loadCart(): CartItem[] {
    try {
      const storedCart = localStorage.getItem(this.CART_STORAGE_KEY);

      if (!storedCart) {
        return [];
      }

      const parsedCart: CartItem[] = JSON.parse(storedCart);

      if (!Array.isArray(parsedCart)) {
        return [];
      }

      return parsedCart;
    } catch {
      return [];
    }
  }

  private saveCart(items: CartItem[]): void {
    localStorage.setItem(
      this.CART_STORAGE_KEY,
      JSON.stringify(items)
    );

    this.cartSubject.next(items);
  }

  getCartItems(): CartItem[] {
    return this.cartSubject.value;
  }

  addToCart(product: Product): boolean {

    if (!product.isActive || product.stockQuantity <= 0) {
      return false;
    }

    const items = [...this.getCartItems()];

    const existingItem = items.find(
      item => item.product.productId === product.productId
    );

    if (existingItem) {

      if (existingItem.quantity >= product.stockQuantity) {
        return false;
      }

      existingItem.quantity++;

    } else {

      items.push({
        product: product,
        quantity: 1
      });

    }

    this.saveCart(items);

    return true;
  }

  updateQuantity(productId: number, quantity: number): boolean {

    const items = [...this.getCartItems()];

    const item = items.find(
      cartItem => cartItem.product.productId === productId
    );

    if (!item || !Number.isInteger(quantity)) {
      return false;
    }

    if (
      quantity < 1 ||
      quantity > item.product.stockQuantity
    ) {
      return false;
    }

    item.quantity = quantity;

    this.saveCart(items);

    return true;
  }

  removeFromCart(productId: number): void {

    const items = this.getCartItems().filter(
      item => item.product.productId !== productId
    );

    this.saveCart(items);
  }

  clearCart(): void {
    this.saveCart([]);
  }

  getCartCount(): number {
    return this.getCartItems().reduce(
      (total, item) => total + item.quantity,
      0
    );
  }

  getSubtotal(): number {
    return this.getCartItems().reduce(
      (total, item) =>
        total + item.product.price * item.quantity,
      0
    );
  }
}