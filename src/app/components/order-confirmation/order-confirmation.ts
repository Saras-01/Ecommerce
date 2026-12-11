import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';

import { CheckoutResponse } from '../../models/checkout';

@Component({
  selector: 'app-order-confirmation',
  imports: [CommonModule, RouterLink],
  templateUrl: './order-confirmation.html',
  styleUrl: './order-confirmation.css'
})
export class OrderConfirmation implements OnInit {

  order: CheckoutResponse | null = null;

  constructor(private router: Router) {}

  ngOnInit(): void {

    // Retrieve the checkout response passed during navigation
    const navigation = this.router.getCurrentNavigation();

    this.order =
      navigation?.extras.state?.['order'] ??
      history.state?.order ??
      null;

    // If order details are unavailable, return to checkout
    if (!this.order) {
      this.router.navigate(['/checkout']);
    }

  }

  continueShopping(): void {
    this.router.navigate(['/products']);
  }

  viewOrderHistory(): void {
    this.router.navigate(['/orders']);
  }

}