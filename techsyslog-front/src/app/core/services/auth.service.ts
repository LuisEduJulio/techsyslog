import { Injectable, signal } from '@angular/core';
import { AuthToken, User } from '../models/app.models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly storageKey = 'techsyslog.auth';

  readonly currentUser = signal<User | null>(this.loadUser());
  readonly token = signal<string | null>(this.loadToken());

  saveSession(auth: AuthToken): void {
    localStorage.setItem(this.storageKey, JSON.stringify(auth));
    this.currentUser.set(auth.user);
    this.token.set(auth.accessToken);
  }

  logout(): void {
    localStorage.removeItem(this.storageKey);
    this.currentUser.set(null);
    this.token.set(null);
  }

  isAuthenticated(): boolean {
    const token = this.token();
    if (!token) return false;

    const raw = localStorage.getItem(this.storageKey);
    if (!raw) return false;

    const auth = JSON.parse(raw) as AuthToken;
    return new Date(auth.expiresAtUtc) > new Date();
  }

  private loadUser(): User | null {
    const raw = localStorage.getItem(this.storageKey);
    if (!raw) return null;
    return (JSON.parse(raw) as AuthToken).user;
  }

  private loadToken(): string | null {
    const raw = localStorage.getItem(this.storageKey);
    if (!raw) return null;
    return (JSON.parse(raw) as AuthToken).accessToken;
  }
}
