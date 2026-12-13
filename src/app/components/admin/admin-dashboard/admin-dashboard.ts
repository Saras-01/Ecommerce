import {
  Component,
  OnInit,
  signal,
  inject
} from '@angular/core';

import { RouterLink } from '@angular/router';
import { CurrencyPipe } from '@angular/common';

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

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {

    this.loading.set(true);
    this.errorMessage.set('');

    this.dashboardService.getDashboardSummary().subscribe({

      next: (response) => {

        this.dashboard.set(response);
        this.loading.set(false);

      },

      error: (error) => {

        console.error('Dashboard API error:', error);

        this.errorMessage.set(
          'Unable to load dashboard summary.'
        );

        this.loading.set(false);

      }

    });

  }

}