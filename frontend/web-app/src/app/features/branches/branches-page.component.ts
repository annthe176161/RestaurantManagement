import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AuthService, UserProfile } from '../../core/auth/auth.service';
import { BranchContextService, BranchOption } from '../../core/branch/branch-context.service';
import { EmployeeItem } from '../../core/models/employee.model';
import { BranchApiService } from '../../core/services/branch-api.service';
import { EmployeeApiService } from '../../core/services/employee-api.service';

@Component({
  selector: 'app-branches-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzButtonModule,
    NzInputModule,
    NzModalModule,
    NzSelectModule,
    NzTagModule,
    NzTabsModule,
    NzPopconfirmModule,
    NzToolTipModule
  ],
  templateUrl: './branches-page.component.html',
  styleUrl: './branches-page.component.scss'
})
export class BranchesPageComponent implements OnInit {
  private readonly branchApi = inject(BranchApiService);
  private readonly employeeApi = inject(EmployeeApiService);
  private readonly message = inject(NzMessageService);
  readonly auth = inject(AuthService);
  readonly branchCtx = inject(BranchContextService);

  readonly branches = signal<BranchOption[]>([]);
  readonly users = signal<UserProfile[]>([]);
  readonly allEmployees = signal<(EmployeeItem & { branchId: string })[]>([]);
  staffFilterPos = 'ALL';

  readonly isSuperAdmin = computed(() => this.auth.hasRole('SuperAdmin'));

  // Modal state
  isModalOpen = false;
  isSaving = false;
  editingBranchId: string | null = null;
  formCode = '';
  formName = '';
  formAddress = '';
  formPhone = '';
  formTotalTables = 20;

  ngOnInit(): void {
    this.loadBranches();
    if (this.isSuperAdmin()) {
      this.loadUsers();
      this.loadAllEmployees();
    }
  }

  loadBranches(): void {
    this.branchApi.getBranches(100).subscribe({
      next: (res) => {
        const list = Array.isArray(res) ? res : (res?.items ?? []);
        this.branches.set(list);
        this.branchCtx.branches.set(list);
      },
      error: () => this.message.error('Không tải được danh sách cơ sở.')
    });
  }

  loadUsers(): void {
    this.branchApi.getUsers().subscribe({
      next: (list) => this.users.set(list || []),
      error: () => this.message.error('Không tải được danh sách tài khoản.')
    });
  }

  loadAllEmployees(): void {
    this.employeeApi.getEmployees().subscribe({
      next: (list) => this.allEmployees.set((list || []) as (EmployeeItem & { branchId: string })[]),
      error: () => this.message.error('Không tải được danh sách nhân sự.')
    });
  }

  get filteredStaff(): (EmployeeItem & { branchId: string })[] {
    if (this.staffFilterPos === 'ALL') {
      return this.allEmployees();
    }
    return this.allEmployees().filter((e) => e.positionLabel === this.staffFilterPos);
  }

  getBranchManagerNames(branchId: string): string {
    const managers = this.allEmployees()
      .filter((e) => e.branchId === branchId && e.position === 1)
      .map((e) => e.fullName);
    return managers.length > 0 ? managers.join(', ') : 'Chưa phân công';
  }

  getBranchStaffCount(branchId: string): number {
    return this.allEmployees().filter((e) => e.branchId === branchId).length;
  }

  assignEmployeeBranch(emp: EmployeeItem & { branchId: string }, branchId: string): void {
    if (!branchId) {
      return;
    }
    this.employeeApi.assignEmployeeBranch(emp.id, branchId).subscribe({
      next: (updated) => {
        const mapped = updated as EmployeeItem & { branchId: string };
        this.allEmployees.update((list) =>
          list.map((item) => (item.id === mapped.id ? mapped : item))
        );
        this.message.success(`Đã phân công ${mapped.fullName} sang cơ sở mới!`);
      },
      error: (err) => this.message.error(err?.error?.message ?? 'Không thể phân công cơ sở.')
    });
  }

  openCreateModal(): void {
    this.editingBranchId = null;
    this.formCode = '';
    this.formName = '';
    this.formAddress = '';
    this.formPhone = '';
    this.formTotalTables = 20;
    this.isModalOpen = true;
  }

  openEditModal(b: BranchOption): void {
    this.editingBranchId = b.id;
    this.formCode = b.code;
    this.formName = b.name;
    this.formAddress = b.address;
    this.formPhone = b.phone;
    this.formTotalTables = b.totalTables || 20;
    this.isModalOpen = true;
  }

  saveBranch(): void {
    if (!this.formCode.trim() || !this.formName.trim() || !this.formAddress.trim() || !this.formPhone.trim()) {
      this.message.warning('Vui lòng nhập đầy đủ mã, tên, địa chỉ và số điện thoại cơ sở.');
      return;
    }

    this.isSaving = true;
    const payload = {
      code: this.formCode.trim().toUpperCase(),
      name: this.formName.trim(),
      address: this.formAddress.trim(),
      phone: this.formPhone.trim(),
      totalTables: Number(this.formTotalTables) || 20
    };

    const req$ = this.editingBranchId
      ? this.branchApi.updateBranch(this.editingBranchId, payload)
      : this.branchApi.createBranch(payload);

    req$.subscribe({
      next: () => {
        this.isSaving = false;
        this.isModalOpen = false;
        this.message.success(this.editingBranchId ? 'Đã cập nhật cơ sở!' : 'Đã thêm cơ sở mới!');
        this.loadBranches();
      },
      error: (err) => {
        this.isSaving = false;
        this.message.error(err?.error?.message ?? 'Không thể lưu cơ sở.');
      }
    });
  }

  deleteBranch(b: BranchOption): void {
    this.branchApi.deleteBranch(b.id).subscribe({
      next: () => {
        this.message.info(`Đã xóa cơ sở ${b.name}.`);
        this.loadBranches();
      },
      error: () => this.message.error('Không thể xóa cơ sở.')
    });
  }

  assignUserBranch(user: UserProfile, branchId: string | null): void {
    this.branchApi.assignUserBranch(user.userId, branchId).subscribe({
      next: (updated) => {
        this.users.update((list) =>
          list.map((u) => (u.userId === updated.userId ? updated : u))
        );
        this.message.success(`Đã phân bổ tài khoản ${updated.userName}!`);
      },
      error: () => this.message.error('Không thể phân bổ cơ sở cho tài khoản.')
    });
  }
}
