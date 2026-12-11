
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

import {
  ActivatedRoute,
  RouterLink
} from '@angular/router';

import { finalize } from 'rxjs';

import { OrderService } from '../../services/order';
import { Order } from '../../models/order';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [
    CommonModule,
    DatePipe,
    CurrencyPipe,
    RouterLink
  ],
  templateUrl: './order-details.html',
  styleUrl: './order-details.css'
})
export class OrderDetails implements OnInit {

  order: Order | null = null;

  isLoading = false;
  isCancelling = false;

  errorMessage = '';
  successMessage = '';

  constructor(
    private route: ActivatedRoute,
    private orderService: OrderService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {

    const orderId = Number(
      this.route.snapshot.paramMap.get('id')
    );

    if (!Number.isInteger(orderId) || orderId <= 0) {

      this.errorMessage = 'Invalid order ID.';
      return;

    }

    this.loadOrder(orderId);

  }

  // Load individual order details
  loadOrder(orderId: number): void {

    this.isLoading = true;
    this.errorMessage = '';

    this.cdr.markForCheck();

    this.orderService.getOrderById(orderId)
      .pipe(
        finalize(() => {

          this.isLoading = false;
          this.cdr.markForCheck();

        })
      )
      .subscribe({

        next: (response: Order) => {

          console.log('Order Details API response:', response);

          this.order = response;

          this.cdr.markForCheck();

        },

        error: (error) => {

          console.error('Order Details API error:', error);

          this.errorMessage =
            error.error?.message ||
            'Unable to retrieve order details.';

          this.cdr.markForCheck();

        }

      });

  }

  // Cancel an eligible order
  cancelOrder(): void {

    if (!this.order || this.isCancelling) {
      return;
    }

    if (this.order.orderStatus !== 'Pending') {

      this.errorMessage =
        'Only pending orders can be cancelled.';

      return;

    }

    const confirmed = window.confirm(
      'Are you sure you want to cancel this order?'
    );

    if (!confirmed) {
      return;
    }

    this.isCancelling = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.cdr.markForCheck();

    this.orderService.cancelOrder(this.order.orderId)
      .pipe(
        finalize(() => {

          this.isCancelling = false;
          this.cdr.markForCheck();

        })
      )
      .subscribe({

        next: (response) => {

          this.successMessage =
            response.message || 'Order cancelled successfully.';

          // Reload order to get updated status
          this.loadOrder(this.order!.orderId);

          this.cdr.markForCheck();

        },

        error: (error) => {

          console.error('Order cancellation error:', error);

          this.errorMessage =
            error.error?.message ||
            'Unable to cancel this order.';

          this.cdr.markForCheck();

        }

      });

  }

}