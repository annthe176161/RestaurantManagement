import { Injectable, computed, signal } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface UserProfile {
  userId: string;
  userName: string;
  email?: string;
  name?: string;
  phoneNumber?: string;
  branchId?: string | null;
  roles: string[];
}

export interface LoginResponse extends UserProfile {
  accessToken: string;
}

export interface UpdateProfileRequest {
  name?: string;
  email?: string;
  phoneNumber?: string;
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

  getProfile(): Observable<UserProfile> {
    return this.http
      .get<UserProfile>(`${environment.apiUrl}/api/auth/profile`, {
        headers: this.authHeaders()
      })
      .pipe(tap((profile) => this.mergeStoredProfile(profile)));
  }

  updateProfile(input: UpdateProfileRequest): Observable<UserProfile> {
    return this.http
      .put<UserProfile>(`${environment.apiUrl}/api/auth/profile`, input, {
        headers: this.authHeaders()
      })
      .pipe(tap((profile) => this.mergeStoredProfile(profile)));
  }

  changePassword(currentPassword: string, newPassword: string): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(
      `${environment.apiUrl}/api/auth/change-password`,
      { currentPassword, newPassword },
      { headers: this.authHeaders() }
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

  getDefaultRouteForRoles(roles?: string[]): string {
    const primary = roles?.[0];
    switch (primary) {
      case 'SuperAdmin':
        return '/workspace/dashboard';
      case 'BranchManager':
        return '/workspace/branches';
      case 'Staff':
        return '/workspace/orders';
      case 'Kitchen':
        return '/workspace/kitchen';
      default:
        return '/';
    }
  }

  getInitials(user: UserProfile | null): string {
    const source = (user?.name || user?.userName || 'U').trim();
    return source.charAt(0).toUpperCase();
  }

  private authHeaders(): HttpHeaders {
    const token = this.currentUser()?.accessToken ?? '';
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }

  private mergeStoredProfile(profile: UserProfile): void {
    const current = this.currentUser();
    if (!current) {
      return;
    }
    const updated: LoginResponse = { ...current, ...profile };
    localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(updated));
    this.currentUser.set(updated);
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
