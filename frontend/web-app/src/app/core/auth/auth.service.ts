import { Injectable, computed, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface LoginResponse {
  accessToken: string;
  userId: string;
  userName: string;
  email?: string;
  name?: string;
  roles: string[];
}

const AUTH_STORAGE_KEY = 'rm_auth_user';

const ROLE_LABELS: Record<string, string> = {
  SuperAdmin: 'Sếp',
  BranchManager: 'Quản lý',
  Staff: 'Nhân viên',
  Kitchen: 'Bếp',
  Customer: 'Khách hàng'
};

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  readonly currentUser = signal<LoginResponse | null>(this.loadStoredUser());
  readonly isLoggedIn = computed(() => this.currentUser() !== null);

  constructor(private readonly http: HttpClient) {}

  login(userNameOrEmail: string, password: string): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/api/auth/login`, {
        userNameOrEmail,
        password
      })
      .pipe(
        tap((res) => {
          localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(res));
          this.currentUser.set(res);
        })
      );
  }

  logout(): void {
    localStorage.removeItem(AUTH_STORAGE_KEY);
    this.currentUser.set(null);
  }

  hasRole(role: string): boolean {
    return this.currentUser()?.roles?.includes(role) ?? false;
  }

  getRoleLabel(role?: string): string {
    if (!role) {
      return '';
    }
    return ROLE_LABELS[role] ?? role;
  }

  private loadStoredUser(): LoginResponse | null {
    try {
      const raw = localStorage.getItem(AUTH_STORAGE_KEY);
      return raw ? (JSON.parse(raw) as LoginResponse) : null;
    } catch {
      return null;
    }
  }
}
