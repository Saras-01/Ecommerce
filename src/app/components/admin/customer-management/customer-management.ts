import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { finalize } from 'rxjs';

import {
  Customer,
  CustomerApprovalService
} from '../../../services/customer-approval';

@Component({
  selector: 'app-customer-management',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './customer-management.html',
  styleUrl: './customer-management.css'
})
export class CustomerManagement implements OnInit {

  customers: Customer[] = [];
  pendingCustomers: Customer[] = [];

  activeTab: 'all' | 'pending' = 'all';

  isLoading = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private customerService: CustomerApprovalService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadCustomers();
  }

  loadCustomers(): void {
    this.activeTab = 'all';
    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.customerService.getAllCustomers()
      .pipe(
        finalize(() => {
          this.isLoading = false;
          this.cdr.detectChanges();
        })
      )
      .subscribe({
        next: (data) => {
          console.log('All customers response:', data);
          this.customers = data;
          this.cdr.detectChanges();
        },
        error: (error) => {
          console.error('All customers error:', error);
          this.errorMessage = 'Unable to load customers.';
        }
      });
  }

  loadPendingCustomers(): void {
    this.activeTab = 'pending';
    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.customerService.getPendingCustomers()
      .pipe(
        finalize(() => {
          this.isLoading = false;
          this.cdr.detectChanges();
        })
      )
      .subscribe({
        next: (data) => {
          console.log('Pending customers response:', data);

          this.pendingCustomers = data;

          console.log('Loading:', this.isLoading);
          console.log('Pending list:', this.pendingCustomers);

          this.cdr.detectChanges();
        },
        error: (error) => {
          console.error('Pending customers error:', error);
          this.errorMessage = 'Unable to load pending customers.';
        }
      });
  }

  approveCustomer(userId: number): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.customerService.approveCustomer(userId).subscribe({
      next: (response) => {
        this.successMessage = response.message;

        if (this.activeTab === 'pending') {
          this.loadPendingCustomers();
        } else {
          this.loadCustomers();
        }
      },
      error: (error) => {
        console.error('Approval error:', error);
        this.errorMessage = 'Customer approval failed.';
      }
    });
  }
}