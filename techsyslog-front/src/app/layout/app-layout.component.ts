import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Subscription } from 'rxjs';
import { AuthService } from '../core/services/auth.service';
import { NotificationStoreService } from '../core/services/notification-store.service';
import { SignalRService } from '../core/services/signalr.service';

@Component({
  selector: 'app-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app-layout.component.html',
  styleUrl: './app-layout.component.scss',
})
export class AppLayoutComponent implements OnInit, OnDestroy {
  readonly authService = inject(AuthService);
  readonly notificationStore = inject(NotificationStoreService);

  private readonly signalR = inject(SignalRService);
  private readonly router = inject(Router);
  private subscriptions = new Subscription();

  ngOnInit(): void {
    this.notificationStore.load();
    void this.signalR.start();

    this.subscriptions.add(
      this.signalR.orderCreated$.subscribe(({ notification }) => {
        this.notificationStore.prepend(notification);
      }),
    );

    this.subscriptions.add(
      this.signalR.deliveryRegistered$.subscribe(({ notification }) => {
        this.notificationStore.prepend(notification);
      }),
    );
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
    void this.signalR.stop();
  }

  logout(): void {
    this.authService.logout();
    void this.router.navigate(['/login']);
  }
}
