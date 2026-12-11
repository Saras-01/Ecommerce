import { Component, OnInit } from '@angular/core';

import {
  FormGroup,
  FormControl,
  Validators,
  ReactiveFormsModule
} from '@angular/forms';

import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';

import { CartService } from '../../services/cart';
import { CheckoutService } from '../../services/checkout';

import { CartItem } from '../../models/cart-item';
import { CheckoutRequest } from '../../models/checkout';

@Component({
  selector: 'app-checkout',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink
  ],
  templateUrl: './checkout.html',
  styleUrl: './checkout.css'
})
export class Checkout implements OnInit {

  cartItems: CartItem[] = [];

  totalAmount = 0;
  totalItems = 0;

  isSubmitting = false;
  errorMessage = '';

  checkoutForm = new FormGroup({

    deliveryAddress: new FormControl(
      '',
      [
        Validators.required,
        Validators.minLength(5),
        Validators.maxLength(500),
        Validators.pattern(/.*\S.*/)
      ]
    ),

    paymentMethod: new FormControl(
      'UPI',
      Validators.required
    )

  });

  constructor(
    private cartService: CartService,
    private checkoutService: CheckoutService,
    private router: Router
  ) {}

  ngOnInit(): void {

    this.loadCart();

  }

  loadCart(): void {

    this.cartService.getCart().subscribe({

      next: (cart) => {

        this.cartItems = cart.cartItems;

        this.totalAmount = cart.totalAmount;

        this.totalItems = cart.cartItems.reduce(
          (total, item) => total + item.quantity,
          0
        );

      },

      error: (error) => {

        console.error('Unable to load cart:', error);

        this.errorMessage =
          'Unable to load your shopping cart.';

      }

    });

  }

  get deliveryAddress() {
    return this.checkoutForm.get('deliveryAddress');
  }

  get paymentMethod() {
    return this.checkoutForm.get('paymentMethod');
  }

  placeOrder(): void {

    if (this.checkoutForm.invalid) {

      this.checkoutForm.markAllAsTouched();

      return;

    }

    if (this.cartItems.length === 0) {

      this.errorMessage = 'Your cart is empty.';

      return;

    }

    const request: CheckoutRequest = {

      deliveryAddress:
        this.deliveryAddress?.value?.trim() ?? '',

      paymentMethod:
        this.paymentMethod?.value ?? ''

    };

    this.isSubmitting = true;

    this.errorMessage = '';

    this.checkoutService.checkout(request).subscribe({

      next: (response) => {

        this.isSubmitting = false;

        this.router.navigate(
          ['/order-confirmation'],
          {
            state: {
              order: response
            }
          }
        );

      },

      error: (error) => {

        this.isSubmitting = false;

        this.errorMessage =
          error.error?.message ??
          'Checkout failed. Please try again.';

      }

    });

  }

}