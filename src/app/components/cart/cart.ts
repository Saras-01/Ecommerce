import {
  Component,
  OnInit,
  OnDestroy,
  ChangeDetectorRef
} from '@angular/core';

import { RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';

import { CartService } from '../../services/cart';
import { CartItem } from '../../models/cart-item';

@Component({
  selector: 'app-cart',
  imports: [RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css',
})
export class Cart implements OnInit, OnDestroy {

  cartItems: CartItem[] = [];

  private cartSubscription?: Subscription;

  constructor(
    private cartService: CartService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {

    // Fetch the latest cart from backend
    this.cartService.getCart().subscribe({
      error: (error) => {
        console.error('Unable to load cart:', error);
      }
    });

    // Subscribe to cart updates
    this.cartSubscription = this.cartService.cart$.subscribe(cart => {
      this.cartItems = [...cart.cartItems];
      this.cdr.detectChanges();
    });
  }

  ngOnDestroy(): void {
    this.cartSubscription?.unsubscribe();
  }

  // Increase quantity
  increaseQuantity(item: CartItem): void {

    const newQuantity = item.quantity + 1;

    this.cartService.updateQuantity(
      item.cartItemId,
      newQuantity
    ).subscribe({

      next: (cart) => {
        this.cartItems = [...cart.cartItems];
        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Increase quantity failed:', error);
        alert(
          error.error?.message ||
          'Unable to increase quantity.'
        );
      }

    });
  }

  // Decrease quantity
  decreaseQuantity(item: CartItem): void {

    if (item.quantity <= 1) {
      return;
    }

    const newQuantity = item.quantity - 1;

    this.cartService.updateQuantity(
      item.cartItemId,
      newQuantity
    ).subscribe({

      next: (cart) => {
        this.cartItems = [...cart.cartItems];
        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Decrease quantity failed:', error);
        alert(
          error.error?.message ||
          'Unable to decrease quantity.'
        );
      }

    });
  }

  // Remove cart item
  removeItem(cartItemId: number): void {

    this.cartService.removeFromCart(cartItemId).subscribe({

      next: (cart) => {
        this.cartItems = [...cart.cartItems];
        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Remove item failed:', error);
        alert(
          error.error?.message ||
          'Unable to remove item.'
        );
      }

    });
  }

  // Clear cart
  clearCart(): void {

    this.cartService.clearCart().subscribe({

      next: () => {
        this.cartItems = [];
        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Clear cart failed:', error);
        alert(
          error.error?.message ||
          'Unable to clear cart.'
        );
      }

    });
  }

  // Calculate subtotal
  get subtotal(): number {
    return this.cartService.getSubtotal();
  }

  // Calculate total items
  get totalItems(): number {
    return this.cartService.getCartCount();
  }

}