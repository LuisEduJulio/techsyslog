import { DatePipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { NotificationItem } from '../../../core/models/app.models';
import { NotificationStoreService } from '../../../core/services/notification-store.service';

@Component({
  selector: 'app-notification-list',
  imports: [DatePipe],
  templateUrl: './notification-list.component.html',
  styleUrl: './notification-list.component.scss',
})
export class NotificationListComponent {
  readonly notificationStore = inject(NotificationStoreService);

  markAsRead(notification: NotificationItem): void {
    this.notificationStore.markAsRead(notification);
  }
}