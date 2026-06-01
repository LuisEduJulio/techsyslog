import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResult, AuthToken, User } from '../models/app.models';

@Injectable({ providedIn: 'root' })
export class AuthApiService {
  constructor(private readonly http: HttpClient) {}

  register(name: string, email: string, password: string): Observable<ApiResult<User>> {
    return this.http.post<ApiResult<User>>(`${environment.apiUrl}/auth/register`, {
      name,
      email,
      password,
    });
  }

  login(email: string, password: string): Observable<ApiResult<AuthToken>> {
    return this.http.post<ApiResult<AuthToken>>(`${environment.apiUrl}/auth/login`, {
      email,
      password,
    });
  }
}
