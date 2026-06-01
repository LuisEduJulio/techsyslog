import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Subject } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';
import { OrderSelectItem } from '../../../core/models/app.models';
import { OrdersApiService } from '../../../core/services/orders-api.service';

const PAGE_SIZE = 25;

@Component({
  selector: 'app-delivery-register',
  imports: [ReactiveFormsModule, FormsModule, DatePipe],
  templateUrl: './delivery-register.component.html',
  styleUrl: './delivery-register.component.scss',
})
export class DeliveryRegisterComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly ordersApi = inject(OrdersApiService);
  private readonly router = inject(Router);

  readonly message = signal('');
  readonly error = signal('');

  readonly form = this.fb.nonNullable.group({
    deliveredAtUtc: [this.toLocalInputValue(new Date()), Validators.required],
  });

  readonly dropdownOpen = signal(false);
  readonly orderSearch = signal('');
  readonly orderItems = signal<OrderSelectItem[]>([]);
  readonly orderTotal = signal(0);
  readonly orderLoading = signal(false);
  readonly selectedOrder = signal<OrderSelectItem | null>(null);

  private readonly search$ = new Subject<string>();
  private orderSkip = 0;

  ngOnInit(): void {
    this.search$.pipe(debounceTime(300), distinctUntilChanged()).subscribe((q) => {
      this.orderSkip = 0;
      this.orderItems.set([]);
      this.loadOrders(q);
    });
    this.loadOrders('');
  }

  openDropdown(event: MouseEvent): void {
    this.dropdownOpen.set(true);
    (event.currentTarget as HTMLElement)?.focus();
  }

  closeDropdown(event: FocusEvent): void {
    const wrap = event.currentTarget as HTMLElement;
    setTimeout(() => {
      if (!wrap.contains(document.activeElement)) {
        this.dropdownOpen.set(false);
      }
    }, 0);
  }

  onOrderSearch(q: string): void {
    this.orderSearch.set(q);
    this.search$.next(q);
  }

  loadOrders(q: string, append = false): void {
    if (this.orderLoading()) return;
    this.orderLoading.set(true);
    this.ordersApi.listOrdersForDeliverySelect(q, this.orderSkip, PAGE_SIZE).subscribe({
      next: (r) => {
        this.orderLoading.set(false);
        if (r.success && r.data) {
          this.orderTotal.set(r.data.total);
          this.orderItems.update((prev) => (append ? [...prev, ...r.data!.items] : r.data!.items));
          this.orderSkip += r.data.items.length;
        }
      },
      error: () => this.orderLoading.set(false),
    });
  }

  onDropdownScroll(event: Event): void {
    const el = event.target as HTMLElement;
    if (el.scrollTop + el.clientHeight >= el.scrollHeight - 40)
      if (this.orderItems().length < this.orderTotal() && !this.orderLoading())
        this.loadOrders(this.orderSearch(), true);
  }

  selectOrder(o: OrderSelectItem): void {
    this.selectedOrder.set(o);
    this.dropdownOpen.set(false);
  }

  clearOrder(): void {
    this.selectedOrder.set(null);
    this.orderSearch.set('');
  }

  submit(): void {
    const order = this.selectedOrder();
    if (!order || this.form.invalid) return;
    this.error.set('');
    this.message.set('');
    const form = this.form.getRawValue();
    const deliveredAtUtc = new Date(form.deliveredAtUtc).toISOString();
    this.ordersApi.registerDelivery(order.orderNumber, deliveredAtUtc).subscribe({
      next: (r) => {
        if (!r.success) {
          this.error.set(r.message);
          return;
        }
        this.message.set(r.message);
        this.selectedOrder.set(null);
        this.orderItems.set([]);
        this.orderSkip = 0;
        this.loadOrders('');
        this.form.reset({ deliveredAtUtc: this.toLocalInputValue(new Date()) });
        setTimeout(() => void this.router.navigate(['/pedidos']), 1000);
      },
      error: () => this.error.set('Erro ao registrar entrega.'),
    });
  }

  private toLocalInputValue(date: Date): string {
    const offset = date.getTimezoneOffset();
    return new Date(date.getTime() - offset * 60000).toISOString().slice(0, 16);
  }
}