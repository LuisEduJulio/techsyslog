import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { Order } from '../../../core/models/app.models';
import { OrdersApiService } from '../../../core/services/orders-api.service';
import { SignalRService } from '../../../core/services/signalr.service';

@Component({
  selector: 'app-order-list',
  imports: [CurrencyPipe, DatePipe, RouterLink],
  templateUrl: './order-list.component.html',
  styleUrl: './order-list.component.scss',
})
export class OrderListComponent implements OnInit, OnDestroy {
  private readonly ordersApi = inject(OrdersApiService);
  private readonly signalR = inject(SignalRService);
  private subscriptions = new Subscription();

  readonly orders = signal<Order[]>([]);
  readonly loadingId = signal<string | null>(null);
  readonly error = signal('');

  ngOnInit(): void {
    this.loadOrders();

    this.subscriptions.add(
      this.signalR.orderCreated$.subscribe(({ order }) => {
        this.orders.update((items) => [order, ...items.filter((i) => i.id !== order.id)]);
      }),
    );
    this.subscriptions.add(
      this.signalR.deliveryRegistered$.subscribe(({ order }) => {
        this.orders.update((items) => items.map((i) => (i.id === order.id ? order : i)));
      }),
    );
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }

  loadOrders(): void {
    this.ordersApi.getOrders().subscribe({
      next: (r) => {
        if (r.success && r.data) this.orders.set(r.data);
      },
    });
  }

  private updateOrder(updated: Order): void {
    this.orders.update((items) => items.map((i) => (i.id === updated.id ? updated : i)));
  }

  startAttendance(order: Order): void {
    this.loadingId.set(order.id);
    this.ordersApi.startAttendance(order.id).subscribe({
      next: (r) => {
        this.loadingId.set(null);
        if (r.success && r.data) this.updateOrder(r.data);
        else this.error.set(r.message);
      },
      error: () => {
        this.loadingId.set(null);
        this.error.set('Erro ao atualizar pedido.');
      },
    });
  }

  cancel(order: Order): void {
    if (!confirm(`Cancelar o pedido ${order.orderNumber}? O estoque será devolvido.`)) return;
    this.loadingId.set(order.id);
    this.ordersApi.cancelOrder(order.id).subscribe({
      next: (r) => {
        this.loadingId.set(null);
        if (r.success && r.data) this.updateOrder(r.data);
        else this.error.set(r.message);
      },
      error: () => {
        this.loadingId.set(null);
        this.error.set('Erro ao cancelar pedido.');
      },
    });
  }

  isLoading(order: Order): boolean {
    return this.loadingId() === order.id;
  }

  statusLabel(status: string): string {
    const map: Record<string, string> = {
      Pending: 'Pendente',
      InAttendance: 'Em atendimento',
      Finished: 'Finalizado',
      Cancelled: 'Cancelado',
    };
    return map[status] ?? status;
  }

  statusClass(status: string): string {
    const map: Record<string, string> = {
      Pending: 'tag pending',
      InAttendance: 'tag attendance',
      Finished: 'tag delivered',
      Cancelled: 'tag rejected',
    };
    return map[status] ?? 'tag';
  }
}
