import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../auth/auth.service';
import { environment } from '../../../environments/environment';

export interface BranchOption {
  id: string;
  code: string;
  name: string;
  address: string;
  phone: string;
  totalTables: number;
}

@Injectable({
  providedIn: 'root'
})
export class BranchContextService {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);

  readonly branches = signal<BranchOption[]>([]);
  readonly selectedBranchId = signal<string | null>(null);

  readonly isSuperAdmin = computed(() => this.auth.hasRole('SuperAdmin'));

  // Khóa chặt branchId theo tài khoản nếu không phải SuperAdmin
  readonly effectiveBranchId = computed<string | null>(() => {
    if (this.isSuperAdmin()) {
      return this.selectedBranchId();
    }
    return this.auth.currentUser()?.branchId ?? null;
  });

  readonly activeBranchName = computed<string>(() => {
    const id = this.effectiveBranchId();
    if (!id) {
      return this.isSuperAdmin() ? 'Tất cả cơ sở' : 'Chưa phân bổ cơ sở';
    }
    return this.branches().find((b) => b.id === id)?.name ?? 'Cơ sở đã gán';
  });

  loadBranches(): void {
    this.http
      .get<{ items?: BranchOption[] } | BranchOption[]>(
        `${environment.apiUrl}/api/branches?MaxResultCount=100`
      )
      .subscribe({
        next: (res) => {
          const list = Array.isArray(res) ? res : (res?.items ?? []);
          this.branches.set(list);
        }
      });
  }

  setSelectedBranch(branchId: string | null): void {
    if (!this.isSuperAdmin()) {
      return;
    }
    this.selectedBranchId.set(branchId || null);
  }
}
