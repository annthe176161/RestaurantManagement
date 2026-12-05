import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { UserProfile } from '../auth/auth.service';
import { BranchOption } from '../branch/branch-context.service';

/**
 * Service giao tiếp API quản lý Chi nhánh và phân quyền Tài khoản quản lý.
 */
@Injectable({ providedIn: 'root' })
export class BranchApiService {
  private readonly http = inject(HttpClient);
  private readonly branchUrl = `${environment.apiUrl}/api/branches`;
  private readonly authUrl = `${environment.apiUrl}/api/auth`;

  getBranches(maxResultCount = 100): Observable<{ items?: BranchOption[] } | BranchOption[]> {
    return this.http.get<{ items?: BranchOption[] } | BranchOption[]>(
      `${this.branchUrl}?MaxResultCount=${maxResultCount}`
    );
  }

  createBranch(payload: Record<string, unknown>): Observable<BranchOption> {
    return this.http.post<BranchOption>(this.branchUrl, payload);
  }

  updateBranch(id: string, payload: Record<string, unknown>): Observable<BranchOption> {
    return this.http.put<BranchOption>(`${this.branchUrl}/${id}`, payload);
  }

  deleteBranch(id: string): Observable<void> {
    return this.http.delete<void>(`${this.branchUrl}/${id}`);
  }

  getUsers(): Observable<UserProfile[]> {
    return this.http.get<UserProfile[]>(`${this.authUrl}/users`);
  }

  assignUserBranch(userId: string, branchId: string | null): Observable<UserProfile> {
    return this.http.put<UserProfile>(`${this.authUrl}/users/${userId}/branch`, { branchId });
  }
}
