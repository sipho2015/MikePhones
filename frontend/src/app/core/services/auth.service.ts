import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { BehaviorSubject, map, Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthRequest, AuthResponse, AuthUser } from '../../models/store.models';

const AUTH_STORAGE_KEY = 'mikephones-auth';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly authState$ = new BehaviorSubject<AuthResponse | null>(this.loadFromStorage());

  readonly user$ = this.authState$.pipe(map((state) => state?.user ?? null));
  readonly isAuthenticated$ = this.authState$.pipe(map((state) => !!state?.token));

  login(payload: AuthRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${environment.apiBaseUrl}/auth/login`, payload).pipe(
      tap((response) => this.setAuthState(response))
    );
  }

  register(payload: { fullName: string; email: string; password: string; role: string }): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${environment.apiBaseUrl}/auth/register`, payload);
  }

  logout(): void {
    this.authState$.next(null);
    localStorage.removeItem(AUTH_STORAGE_KEY);
  }

  getCurrentUser(): AuthUser | null {
    return this.authState$.value?.user ?? null;
  }

  getToken(): string | null {
    return this.authState$.value?.token ?? null;
  }

  isAdmin(): boolean {
    return this.authState$.value?.user.role === 'Admin';
  }

  authHeaders(): HttpHeaders {
    const token = this.getToken();
    return token
      ? new HttpHeaders({ Authorization: `Bearer ${token}` })
      : new HttpHeaders();
  }

  private setAuthState(response: AuthResponse): void {
    this.authState$.next(response);
    localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(response));
  }

  private loadFromStorage(): AuthResponse | null {
    const raw = localStorage.getItem(AUTH_STORAGE_KEY);
    if (!raw) {
      return null;
    }

    try {
      const parsed = JSON.parse(raw) as AuthResponse;
      return parsed?.token ? parsed : null;
    } catch {
      return null;
    }
  }
}