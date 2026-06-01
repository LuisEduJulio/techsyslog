import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResult, PagedResult, Product } from '../models/app.models';

@Injectable({ providedIn: 'root' })
export class ProductsApiService {
  constructor(private readonly http: HttpClient) {}

  getProducts(): Observable<ApiResult<Product[]>> {
    return this.http.get<ApiResult<Product[]>>(`${environment.apiUrl}/products`);
  }

  searchProducts(
    search: string,
    skip: number,
    take: number,
  ): Observable<ApiResult<PagedResult<Product>>> {
    return this.http.get<ApiResult<PagedResult<Product>>>(
      `${environment.apiUrl}/products/search?q=${encodeURIComponent(search)}&skip=${skip}&take=${take}`,
    );
  }

  getProductById(id: string): Observable<ApiResult<Product>> {
    return this.http.get<ApiResult<Product>>(`${environment.apiUrl}/products/${id}`);
  }

  createProduct(payload: {
    ean: string;
    name: string;
    value: number;
    stock: number;
  }): Observable<ApiResult<Product>> {
    return this.http.post<ApiResult<Product>>(`${environment.apiUrl}/products`, payload);
  }

  updateProduct(
    id: string,
    payload: { ean: string; name: string; value: number; stock: number; status: string },
  ): Observable<ApiResult<Product>> {
    return this.http.put<ApiResult<Product>>(`${environment.apiUrl}/products/${id}`, payload);
  }
}
