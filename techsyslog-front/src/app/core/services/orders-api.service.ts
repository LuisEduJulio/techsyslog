import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ApiResult,
  CepAddress,
  DeliveryAddress,
  NotificationItem,
  Order,
  OrderSelectItem,
  PagedResult,
} from '../models/app.models';

@Injectable({ providedIn: 'root' })
export class OrdersApiService {
  constructor(private readonly http: HttpClient) {}

  getOrders(): Observable<ApiResult<Order[]>> {
    return this.http.get<ApiResult<Order[]>>(`${environment.apiUrl}/orders`);
  }

  searchOrders(q: string, skip: number, take: number): Observable<ApiResult<PagedResult<Order>>> {
    return this.http.get<ApiResult<PagedResult<Order>>>(
      `${environment.apiUrl}/orders/search?q=${encodeURIComponent(q)}&skip=${skip}&take=${take}`,
    );
  }

  listOrdersForDeliverySelect(
    search: string,
    skip: number,
    take: number,
  ): Observable<ApiResult<PagedResult<OrderSelectItem>>> {
    return this.http.get<ApiResult<PagedResult<OrderSelectItem>>>(
      `${environment.apiUrl}/orders/delivery-select?q=${encodeURIComponent(search)}&skip=${skip}&take=${take}`,
    );
  }

  getOrderById(id: string): Observable<ApiResult<Order>> {
    return this.http.get<ApiResult<Order>>(`${environment.apiUrl}/orders/${id}`);
  }

  createOrder(payload: {
    customerName: string;
    whatsAppPhone: string;
    description: string;
    deliveryAddress: DeliveryAddress;
    items: { productId: string; quantity: number }[];
  }): Observable<ApiResult<Order>> {
    return this.http.post<ApiResult<Order>>(`${environment.apiUrl}/orders`, payload);
  }

  updateOrder(
    id: string,
    payload: {
      customerName: string;
      whatsAppPhone: string;
      description: string;
      deliveryAddress: DeliveryAddress;
      items: { productId: string; quantity: number }[];
    },
  ): Observable<ApiResult<Order>> {
    return this.http.put<ApiResult<Order>>(`${environment.apiUrl}/orders/${id}`, payload);
  }

  startAttendance(id: string): Observable<ApiResult<Order>> {
    return this.http.post<ApiResult<Order>>(
      `${environment.apiUrl}/orders/${id}/start-attendance`,
      {},
    );
  }

  cancelOrder(id: string): Observable<ApiResult<Order>> {
    return this.http.post<ApiResult<Order>>(`${environment.apiUrl}/orders/${id}/cancel`, {});
  }

  registerDelivery(orderNumber: string, deliveredAtUtc: string): Observable<ApiResult<Order>> {
    return this.http.post<ApiResult<Order>>(`${environment.apiUrl}/orders/deliveries`, {
      orderNumber,
      deliveredAtUtc,
    });
  }

  getAddressByCep(zipCode: string): Observable<ApiResult<CepAddress>> {
    const digits = zipCode.replace(/\D/g, '');
    return this.http.get<ApiResult<CepAddress>>(`${environment.apiUrl}/addresses/cep/${digits}`);
  }

  getNotifications(): Observable<ApiResult<NotificationItem[]>> {
    return this.http.get<ApiResult<NotificationItem[]>>(`${environment.apiUrl}/notifications`);
  }

  markNotificationAsRead(id: string): Observable<ApiResult<boolean>> {
    return this.http.post<ApiResult<boolean>>(`${environment.apiUrl}/notifications/${id}/read`, {});
  }
}
