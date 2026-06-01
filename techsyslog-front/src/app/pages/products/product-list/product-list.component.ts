import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Product } from '../../../core/models/app.models';
import { ProductsApiService } from '../../../core/services/products-api.service';

@Component({
  selector: 'app-product-list',
  imports: [CurrencyPipe, DatePipe, RouterLink],
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.scss',
})
export class ProductListComponent implements OnInit {
  private readonly productsApi = inject(ProductsApiService);

  readonly products = signal<Product[]>([]);
  readonly error = signal('');

  ngOnInit(): void {
    this.productsApi.getProducts().subscribe({
      next: (result) => {
        if (result.success && result.data) this.products.set(result.data);
      },
      error: () => this.error.set('Erro ao carregar produtos.'),
    });
  }

  statusLabel(status: string): string {
    return status === 'Active' ? 'Ativo' : 'Inativo';
  }
}
