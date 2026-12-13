import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CurrencyPipe } from '@angular/common';

import { RouterLink } from '@angular/router';

import { DashboardService } from '../../../services/dashboard';
import { DashboardSummary } from '../../../models/dashboard-summary';


@Component({
  selector: 'app-admin-dashboard',
  imports: [RouterLink, CurrencyPipe],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css',
})
export class AdminDashboard implements OnInit {

  private dashboardService = inject(DashboardService);

  dashboard = signal<DashboardSummary | null>(null);

  loading = signal<boolean>(true);

  errorMessage = signal<string>('');

  totalOrders = computed(
    () => this.dashboard()?.totalOrders ?? 0
  );

  totalProducts = computed(
    () => this.dashboard()?.totalProducts ?? 0
  );

  totalCustomers = computed(
    () => this.dashboard()?.totalCustomers ?? 0
  );

  totalSales = computed(
    () => this.dashboard()?.totalSales ?? 0
  );

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {

    this.loading.set(true);

    this.dashboardService.getDashboardSummary().subscribe({

      next: (response) => {

        this.dashboard.set(response);

        this.loading.set(false);

      },

      error: (error) => {

        console.error('Dashboard loading failed:', error);

        this.errorMessage.set(
          'Unable to load dashboard information.'
        );

        this.loading.set(false);

      }

    });

  }

}