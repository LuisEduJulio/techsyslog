import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResult, DashboardSummary } from '../models/app.models';

@Injectable({ providedIn: 'root' })
export class DashboardApiService {
  constructor(private readonly http: HttpClient) {}

  getSummary(): Observable<ApiResult<DashboardSummary>> {
    return this.http.get<ApiResult<DashboardSummary>>(`${environment.apiUrl}/dashboard/summary`);
  }
}
