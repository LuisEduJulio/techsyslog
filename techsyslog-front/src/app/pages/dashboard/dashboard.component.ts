import { Component, OnInit, inject, signal } from '@angular/core';
import { DashboardSummary } from '../../core/models/app.models';
import { DashboardApiService } from '../../core/services/dashboard-api.service';

@Component({
  selector: 'app-dashboard',
  imports: [],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent implements OnInit {
  private readonly dashboardApi = inject(DashboardApiService);

  readonly summary = signal<DashboardSummary>({
    totalOrders: 0,
    pendingOrders: 0,
    deliveredOrders: 0,
    unreadNotifications: 0,
  });

  ngOnInit(): void {
    this.dashboardApi.getSummary().subscribe({
      next: (result) => {
        if (result.success && result.data) {
          this.summary.set(result.data);
        }
      },
    });
  }
}
