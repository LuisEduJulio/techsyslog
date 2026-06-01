import { Injectable, computed, inject, signal } from '@angular/core';
import { NotificationItem } from '../models/app.models';
import { OrdersApiService } from './orders-api.service';

@Injectable({ providedIn: 'root' })
export class NotificationStoreService {
  private readonly ordersApi = inject(OrdersApiService);

  readonly notifications = signal<NotificationItem[]>([]);
  readonly unreadCount = computed(
    () => this.notifications().filter((notification) => !notification.isRead).length,
  );

  load(): void {
    this.ordersApi.getNotifications().subscribe({
      next: (result) => {
        if (result.success && result.data) {
          this.notifications.set(result.data);
        }
      },
    });
  }

  prepend(notification: NotificationItem): void {
    this.notifications.update((items) => [
      notification,
      ...items.filter((item) => item.id !== notification.id),
    ]);
  }

  markAsRead(notification: NotificationItem): void {
    if (notification.isRead) return;

    this.ordersApi.markNotificationAsRead(notification.id).subscribe({
      next: (result) => {
        if (result.success) {
          this.notifications.update((items) =>
            items.map((item) => (item.id === notification.id ? { ...item, isRead: true } : item)),
          );
        }
      },
    });
  }
}
