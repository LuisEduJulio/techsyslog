import { CurrencyPipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Subject } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';
import { Product } from '../../../core/models/app.models';
import { OrdersApiService } from '../../../core/services/orders-api.service';
import { ProductsApiService } from '../../../core/services/products-api.service';
import { whatsAppPhoneValidator } from '../../../core/validators/whatsapp-phone.validator';
import {
  isProductAvailableForOrder,
  remainingToAdd as calcRemainingToAdd,
} from '../order-stock.util';

interface CartItem {
  product: Product;
  quantity: number;
}
const PAGE_SIZE = 25;

@Component({
  selector: 'app-order-create',
  imports: [ReactiveFormsModule, FormsModule, CurrencyPipe, RouterLink],
  templateUrl: './order-create.component.html',
  styleUrl: './order-create.component.scss',
})
export class OrderCreateComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly ordersApi = inject(OrdersApiService);
  private readonly productsApi = inject(ProductsApiService);
  private readonly router = inject(Router);

  readonly message = signal('');
  readonly error = signal('');

  readonly form = this.fb.nonNullable.group({
    customerName: ['', [Validators.required, Validators.maxLength(120)]],
    whatsAppPhone: ['', [Validators.required, whatsAppPhoneValidator()]],
    description: ['', [Validators.required, Validators.maxLength(500)]],
    zipCode: ['', Validators.required],
    street: [{ value: '', disabled: true }, Validators.required],
    number: ['', Validators.required],
    complement: [''],
    neighborhood: [{ value: '', disabled: true }, Validators.required],
    city: [{ value: '', disabled: true }, Validators.required],
    state: [
      { value: '', disabled: true },
      [Validators.required, Validators.minLength(2), Validators.maxLength(2)],
    ],
  });

  readonly cepStatus = signal<'idle' | 'loading' | 'found' | 'error'>('idle');

  onZipKeyup(): void {
    this.cepStatus.set('idle');
    this.lockAddressFields();
  }

  lookupCep(): void {
    const zip = this.form.controls.zipCode.value.replace(/\D/g, '');
    if (zip.length !== 8) return;
    this.cepStatus.set('loading');
    this.ordersApi.getAddressByCep(zip).subscribe({
      next: (r) => {
        if (!r.success || !r.data) {
          this.cepStatus.set('error');
          this.error.set('CEP não encontrado. Preencha o endereço manualmente.');
          this.unlockAddressFields();
          return;
        }
        this.cepStatus.set('found');
        this.error.set('');
        this.unlockAddressFields();
        this.form.patchValue({
          zipCode: r.data.zipCode,
          street: r.data.street,
          neighborhood: r.data.neighborhood,
          city: r.data.city,
          state: r.data.state,
        });
      },
      error: () => {
        this.cepStatus.set('error');
        this.error.set('Erro ao consultar CEP. Preencha o endereço manualmente.');
        this.unlockAddressFields();
      },
    });
  }

  private lockAddressFields(): void {
    ['street', 'neighborhood', 'city', 'state'].forEach((f) => this.form.get(f)?.disable());
    this.form.patchValue({ street: '', neighborhood: '', city: '', state: '' });
  }

  private unlockAddressFields(): void {
    ['street', 'neighborhood', 'city', 'state'].forEach((f) => this.form.get(f)?.enable());
  }

  readonly dropdownOpen = signal(false);
  readonly productSearch = signal('');
  readonly productItems = signal<Product[]>([]);
  readonly productTotal = signal(0);
  readonly productLoading = signal(false);
  readonly selectedProduct = signal<Product | null>(null);
  readonly selectedQty = signal(1);
  private readonly search$ = new Subject<string>();
  private productSkip = 0;

  ngOnInit(): void {
    this.search$.pipe(debounceTime(300), distinctUntilChanged()).subscribe((q) => {
      this.productSkip = 0;
      this.productItems.set([]);
      this.loadProducts(q);
    });
    this.loadProducts('');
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

  onProductSearch(q: string): void {
    this.productSearch.set(q);
    this.search$.next(q);
  }

  loadProducts(q: string, append = false): void {
    if (this.productLoading()) return;
    this.productLoading.set(true);
    this.productsApi.searchProducts(q, this.productSkip, PAGE_SIZE).subscribe({
      next: (r) => {
        this.productLoading.set(false);
        if (r.success && r.data) {
          this.productTotal.set(r.data.total);
          this.productItems.update((prev) =>
            append ? [...prev, ...r.data!.items] : r.data!.items,
          );
          this.productSkip += r.data.items.length;
        }
      },
      error: () => this.productLoading.set(false),
    });
  }

  onDropdownScroll(event: Event): void {
    const el = event.target as HTMLElement;
    if (el.scrollTop + el.clientHeight >= el.scrollHeight - 40)
      if (this.productItems().length < this.productTotal() && !this.productLoading())
        this.loadProducts(this.productSearch(), true);
  }

  isProductSelectable = isProductAvailableForOrder;

  onSelectProductOption(event: MouseEvent, p: Product): void {
    if (!isProductAvailableForOrder(p)) {
      event.preventDefault();
      event.stopPropagation();
      return;
    }
    this.selectProduct(p);
  }

  selectProduct(p: Product): void {
    if (!isProductAvailableForOrder(p)) return;
    this.selectedProduct.set(p);
    this.selectedQty.set(1);
    this.dropdownOpen.set(false);
  }
  clearProduct(): void {
    this.selectedProduct.set(null);
    this.productSearch.set('');
  }

  readonly cart = signal<CartItem[]>([]);

  cartQty(productId: string): number {
    return this.cart().find((i) => i.product.id === productId)?.quantity ?? 0;
  }

  remainingToAdd(product: Product): number {
    return calcRemainingToAdd(product.stock, this.cartQty(product.id), false);
  }

  maxQtyInput(): number {
    const product = this.selectedProduct();
    if (!product) return 1;
    const remaining = this.remainingToAdd(product);
    return remaining > 0 ? remaining : 1;
  }

  canAddToCart(): boolean {
    const product = this.selectedProduct();
    if (!product || !isProductAvailableForOrder(product)) return false;
    const qty = this.selectedQty();
    const remaining = this.remainingToAdd(product);
    return qty > 0 && qty <= remaining;
  }

  onSelectedQtyChange(value: number | string): void {
    const product = this.selectedProduct();
    if (!product) return;
    const parsed = Number(value);
    const remaining = this.remainingToAdd(product);
    if (!Number.isFinite(parsed) || parsed < 1) {
      this.selectedQty.set(1);
      return;
    }
    this.selectedQty.set(remaining > 0 ? Math.min(parsed, remaining) : 1);
  }

  addToCart(): void {
    const product = this.selectedProduct();
    const qty = this.selectedQty();
    if (!product || qty <= 0) return;

    if (!isProductAvailableForOrder(product)) {
      this.error.set(`O produto "${product.name}" está inativo e não pode ser adicionado ao pedido.`);
      return;
    }

    const remaining = this.remainingToAdd(product);
    if (qty > remaining) {
      this.error.set(
        remaining === 0
          ? `Estoque esgotado para "${product.name}".`
          : `Quantidade máxima disponível: ${remaining} (estoque: ${product.stock}).`,
      );
      return;
    }

    this.error.set('');
    const existing = this.cart().find((i) => i.product.id === product.id);
    if (existing) {
      this.cart.update((items) =>
        items.map((i) => (i.product.id === product.id ? { ...i, quantity: i.quantity + qty } : i)),
      );
    } else {
      this.cart.update((items) => [...items, { product, quantity: qty }]);
    }
    this.selectedProduct.set(null);
    this.selectedQty.set(1);
  }

  removeFromCart(productId: string): void {
    this.cart.update((items) => items.filter((i) => i.product.id !== productId));
  }
  cartTotal(): number {
    return this.cart().reduce((s, i) => s + i.product.value * i.quantity, 0);
  }

  submit(): void {
    if (this.form.invalid || this.cart().length === 0) return;
    this.error.set('');
    this.message.set('');
    const form = this.form.getRawValue();
    this.ordersApi
      .createOrder({
        customerName: form.customerName,
        whatsAppPhone: form.whatsAppPhone,
        description: form.description,
        deliveryAddress: {
          zipCode: form.zipCode,
          street: form.street,
          number: form.number,
          neighborhood: form.neighborhood,
          city: form.city,
          state: form.state,
        },
        items: this.cart().map((i) => ({ productId: i.product.id, quantity: i.quantity })),
      })
      .subscribe({
        next: (r) => {
          if (!r.success) {
            this.error.set(r.message);
            return;
          }
          this.message.set(r.message);
          setTimeout(() => void this.router.navigate(['/pedidos']), 1000);
        },
        error: () => this.error.set('Erro ao cadastrar pedido.'),
      });
  }
}
