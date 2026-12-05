import { Component, OnInit, effect, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzAvatarModule } from 'ng-zorro-antd/avatar';
import { NzPaginationModule } from 'ng-zorro-antd/pagination';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { NzMessageService } from 'ng-zorro-antd/message';
import { BranchContextService } from '../../core/branch/branch-context.service';
import { EmployeeItem } from '../../core/models/employee.model';
import { EmployeeApiService } from '../../core/services/employee-api.service';

@Component({
  selector: 'app-staff-management',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    NzButtonModule,
    NzInputModule,
    NzModalModule,
    NzSelectModule,
    NzTagModule,
    NzAvatarModule,
    NzPaginationModule,
    NzPopconfirmModule,
    NzToolTipModule
  ],
  templateUrl: './staff-management.component.html',
  styleUrl: './staff-management.component.scss'
})
export class StaffManagementComponent implements OnInit {
  private readonly employeeApi = inject(EmployeeApiService);
  private readonly message = inject(NzMessageService);
  readonly branchCtx = inject(BranchContextService);

  readonly employees = signal<EmployeeItem[]>([]);
  isLoading = false;

  searchKeyword = '';
  selectedPosition = 'ALL';
  pageIndex = 1;
  pageSize = 10;
  readonly pageSizeOptions = [5, 10, 20, 50];

  // Add / Edit employee modal state
  isModalOpen = false;
  isSaving = false;
  editingEmployeeId: string | null = null;
  formCode = '';
  formName = '';
  formBranchId: string | null = null;
  formPosition = 2;
  formIsMonthlySalary = false;
  formBaseSalary = 15000000;
  formHourlyRate = 30000;

  constructor() {
    effect(() => {
      this.branchCtx.effectiveBranchId();
      this.loadEmployees();
    });
  }

  ngOnInit(): void {
    this.loadEmployees();
  }

  get filteredEmployees(): EmployeeItem[] {
    const kw = this.searchKeyword.trim().toLowerCase();
    return this.employees().filter((e) => {
      const matchPos =
        this.selectedPosition === 'ALL' || e.positionLabel === this.selectedPosition;
      const matchKw =
        !kw ||
        e.fullName.toLowerCase().includes(kw) ||
        e.employeeCode.toLowerCase().includes(kw);
      return matchPos && matchKw;
    });
  }

  get pagedEmployees(): EmployeeItem[] {
    const filtered = this.filteredEmployees;
    const totalPages = Math.max(1, Math.ceil(filtered.length / this.pageSize));
    const safePage = Math.min(this.pageIndex, totalPages);
    const start = (safePage - 1) * this.pageSize;
    return filtered.slice(start, start + this.pageSize);
  }

  onFilterChange(): void {
    this.pageIndex = 1;
  }

  onPageIndexChange(page: number): void {
    this.pageIndex = page;
  }

  onPageSizeChange(size: number): void {
    this.pageSize = size;
    this.pageIndex = 1;
  }

  loadEmployees(): void {
    this.isLoading = true;
    const branchId = this.branchCtx.effectiveBranchId();
    this.employeeApi.getEmployees(branchId).subscribe({
      next: (list) => {
        this.employees.set(list);
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
        this.message.error('Không tải được danh sách nhân viên.');
      }
    });
  }

  openCreateModal(): void {
    this.editingEmployeeId = null;
    this.formCode = '';
    this.formName = '';
    this.formBranchId = this.branchCtx.effectiveBranchId() ?? this.branchCtx.branches()[0]?.id ?? null;
    this.formPosition = 2;
    this.formIsMonthlySalary = false;
    this.formBaseSalary = 15000000;
    this.formHourlyRate = 30000;
    this.isModalOpen = true;
  }

  openEditModal(emp: EmployeeItem & { branchId?: string }): void {
    this.editingEmployeeId = emp.id;
    this.formCode = emp.employeeCode;
    this.formName = emp.fullName;
    this.formBranchId = emp.branchId ?? this.branchCtx.effectiveBranchId();
    this.formPosition = emp.position;
    this.formIsMonthlySalary = emp.isMonthlySalary;
    this.formBaseSalary = emp.baseSalary > 0 ? emp.baseSalary : 15000000;
    this.formHourlyRate = emp.hourlyRate > 0 ? emp.hourlyRate : 30000;
    this.isModalOpen = true;
  }

  onPositionChange(pos: number): void {
    if (!this.editingEmployeeId) {
      this.formIsMonthlySalary = pos === 1;
    }
  }

  saveEmployee(): void {
    if (!this.formName.trim()) {
      this.message.warning('Vui lòng nhập họ và tên nhân viên.');
      return;
    }

    const isMonthly = this.formIsMonthlySalary;
    if (isMonthly && (!this.formBaseSalary || this.formBaseSalary <= 0)) {
      this.message.warning('Vui lòng nhập mức lương tháng.');
      return;
    }
    if (!isMonthly && (!this.formHourlyRate || this.formHourlyRate <= 0)) {
      this.message.warning('Vui lòng nhập mức lương theo giờ.');
      return;
    }

    this.isSaving = true;
    const payload = {
      branchId: this.branchCtx.isSuperAdmin() ? this.formBranchId : this.branchCtx.effectiveBranchId(),
      employeeCode: this.formCode.trim(),
      fullName: this.formName.trim(),
      position: this.formPosition,
      contractType: isMonthly ? 1 : 2,
      isMonthlySalary: isMonthly,
      baseSalary: isMonthly ? Number(this.formBaseSalary) : 0,
      hourlyRate: isMonthly ? 0 : Number(this.formHourlyRate)
    };

    if (this.editingEmployeeId) {
      this.employeeApi.updateEmployee(this.editingEmployeeId, payload).subscribe({
        next: (updated) => {
          this.isSaving = false;
          this.isModalOpen = false;
          this.employees.update((list) =>
            list.map((item) => (item.id === updated.id ? updated : item))
          );
          this.message.success(`Đã cập nhật nhân viên ${updated.fullName}!`);
        },
        error: (err) => {
          this.isSaving = false;
          this.message.error(err?.error?.message ?? 'Không thể cập nhật nhân viên.');
        }
      });
      return;
    }

    this.employeeApi.createEmployee(payload).subscribe({
      next: (created) => {
        this.isSaving = false;
        this.isModalOpen = false;
        this.employees.update((list) => [...list, created]);
        this.message.success(`Đã thêm nhân viên ${created.fullName}!`);
      },
      error: (err) => {
        this.isSaving = false;
        this.message.error(err?.error?.message ?? 'Không thể thêm nhân viên.');
      }
    });
  }

  deleteEmployee(emp: EmployeeItem): void {
    this.employeeApi.deleteEmployee(emp.id).subscribe({
      next: () => {
        this.employees.update((list) => list.filter((e) => e.id !== emp.id));
        this.message.info(`Đã xóa nhân viên ${emp.fullName}.`);
      },
      error: () => this.message.error('Không thể xóa nhân viên.')
    });
  }
}
