import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ProductsApiService } from '../../../core/services/products-api.service';

@Component({
  selector: 'app-product-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './product-form.component.html',
  styleUrl: './product-form.component.scss',
})
export class ProductFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly productsApi = inject(ProductsApiService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  readonly isEdit = signal(false);
  readonly productId = signal<string | null>(null);
  readonly message = signal('');
  readonly error = signal('');
  readonly loading = signal(false);

  readonly form = this.fb.nonNullable.group({
    ean: ['', [Validators.required, Validators.maxLength(50)]],
    name: ['', [Validators.required, Validators.maxLength(200)]],
    value: [0, [Validators.required, Validators.min(0.01)]],
    stock: [0, [Validators.required, Validators.min(0)]],
    status: ['Active'],
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit.set(true);
      this.productId.set(id);
      this.loadProduct(id);
    }
  }

  private loadProduct(id: string): void {
    this.loading.set(true);
    this.productsApi.getProductById(id).subscribe({
      next: (result) => {
        this.loading.set(false);
        if (!result.success || !result.data) {
          this.error.set('Produto não encontrado.');
          return;
        }
        const p = result.data;
        this.form.patchValue({
          ean: p.ean,
          name: p.name,
          value: p.value,
          stock: p.stock,
          status: p.status,
        });
      },
      error: () => {
        this.loading.set(false);
        this.error.set('Erro ao carregar produto.');
      },
    });
  }

  submit(): void {
    if (this.form.invalid) return;
    this.error.set('');
    this.message.set('');

    const { ean, name, value, stock, status } = this.form.getRawValue();
    const id = this.productId();

    const obs = id
      ? this.productsApi.updateProduct(id, { ean, name, value, stock, status })
      : this.productsApi.createProduct({ ean, name, value, stock });

    obs.subscribe({
      next: (result) => {
        if (!result.success) {
          this.error.set(result.message);
          return;
        }
        this.message.set(result.message);
        setTimeout(() => void this.router.navigate(['/produtos']), 1000);
      },
      error: () => this.error.set('Erro ao salvar produto.'),
    });
  }
}
