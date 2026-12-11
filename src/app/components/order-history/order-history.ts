import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import {
  CommonModule,
  DatePipe,
  CurrencyPipe
} from '@angular/common';

import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { OrderService } from '../../services/order';
import { Order } from '../../models/order';

@Component({
  selector: 'app-order-history',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    DatePipe,
    CurrencyPipe
  ],
  templateUrl: './order-history.html',
  styleUrl: './order-history.css'
})
export class OrderHistory implements OnInit {

  orders: Order[] = [];

  isLoading = false;
  errorMessage = '';

  constructor(
    private orderService: OrderService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {

    this.isLoading = true;
    this.errorMessage = '';

    this.cdr.markForCheck();

    this.orderService.getMyOrders()
      .pipe(
        finalize(() => {
          this.isLoading = false;
          this.cdr.markForCheck();
        })
      )
      .subscribe({

        next: (response: Order[]) => {

          console.log('Orders API response:', response);

          if (Array.isArray(response)) {

            this.orders = response;

            console.log('Total orders:', this.orders.length);

          } else {

            this.orders = [];

            this.errorMessage =
              'Unexpected response format from the server.';

          }

          this.cdr.markForCheck();

        },

        error: (error) => {

          console.error('Order loading error:', error);

          this.errorMessage =
            error.error?.message ||
            'Unable to load your orders. Please try again.';

          this.cdr.markForCheck();

        }

      });

  }

  viewDetails(orderId: number): void {

    this.router.navigate(['/order-details', orderId]);

  }

  getStatusClass(status: string): string {

    return status.toLowerCase();

  }

}