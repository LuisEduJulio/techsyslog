import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Subject } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from './auth.service';
import { NotificationItem, Order } from '../models/app.models';

export interface RealtimeEvent {
  order: Order;
  notification: NotificationItem;
}

@Injectable({ providedIn: 'root' })
export class SignalRService {
  private connection: signalR.HubConnection | null = null;

  readonly orderCreated$ = new Subject<RealtimeEvent>();
  readonly deliveryRegistered$ = new Subject<RealtimeEvent>();

  constructor(private readonly authService: AuthService) {}

  async start(): Promise<void> {
    if (this.connection?.state === signalR.HubConnectionState.Connected) return;

    const token = this.authService.token();
    if (!token) return;

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.hubUrl}?access_token=${token}`)
      .withAutomaticReconnect()
      .build();

    this.connection.on('OrderCreated', (payload: RealtimeEvent) =>
      this.orderCreated$.next(payload),
    );
    this.connection.on('DeliveryRegistered', (payload: RealtimeEvent) =>
      this.deliveryRegistered$.next(payload),
    );

    await this.connection.start();
  }

  async stop(): Promise<void> {
    if (this.connection) {
      await this.connection.stop();
      this.connection = null;
    }
  }
}
