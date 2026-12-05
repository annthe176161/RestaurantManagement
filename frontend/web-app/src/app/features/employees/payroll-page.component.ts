import { Component, OnInit, computed, effect, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzAvatarModule } from 'ng-zorro-antd/avatar';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzPaginationModule } from 'ng-zorro-antd/pagination';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AuthService } from '../../core/auth/auth.service';
import { BranchContextService } from '../../core/branch/branch-context.service';
import {
  MonthlyPayrollDetail,
  PayrollItemView
} from '../../core/models/employee.model';
import { EmployeeApiService } from '../../core/services/employee-api.service';

@Component({
  selector: 'app-payroll-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzButtonModule,
    NzInputModule,
    NzSelectModule,
    NzTagModule,
    NzAvatarModule,
    NzModalModule,
    NzPaginationModule,
    NzToolTipModule
  ],
  templateUrl: './payroll-page.component.html',
  styleUrl: './payroll-page.component.scss'
})
export class PayrollPageComponent implements OnInit {
  private readonly employeeApi = inject(EmployeeApiService);
  private readonly message = inject(NzMessageService);
  readonly auth = inject(AuthService);
  readonly branchCtx = inject(BranchContextService);

  constructor() {
    effect(() => {
      this.branchCtx.effectiveBranchId();
      this.loadPayroll();
    });
  }

  readonly canManagePayroll = computed(() =>
    this.auth.hasRole('SuperAdmin') || this.auth.hasRole('BranchManager')
  );

  readonly items = signal<PayrollItemView[]>([]);
  payrollYear = new Date().getFullYear();
  payrollMonth = new Date().getMonth() + 1;
  searchKeyword = '';
  selectedPosition = 'ALL';
  pageIndex = 1;
  pageSize = 10;
  readonly pageSizeOptions = [5, 10, 20, 50];
  isLoading = false;

  // Adjustment modal
  isAdjustModalOpen = false;
  isSavingAdjust = false;
  adjustItem: PayrollItemView | null = null;
  formAllowance = 0;
  formBonus = 0;
  formManualDeduction = 0;
  formStatus = 1;

  // Detail modal
  isDetailModalOpen = false;
  readonly detailData = signal<MonthlyPayrollDetail | null>(null);

  readonly totalNetSalary = computed(() =>
    this.filteredItems.reduce((sum, i) => sum + i.netSalary, 0)
  );

  readonly totalAllowanceBonus = computed(() =>
    this.filteredItems.reduce((sum, i) => sum + (i.allowance || 0) + (i.bonus || 0), 0)
  );

  readonly totalDebtDeduction = computed(() =>
    this.filteredItems.reduce(
      (sum, i) => sum + (i.deductionAmount || 0) + (i.manualDeduction || 0),
      0
    )
  );

  ngOnInit(): void {
    this.loadPayroll();
  }

  get filteredItems(): PayrollItemView[] {
    const kw = this.searchKeyword.trim().toLowerCase();
    const user = this.auth.currentUser();
    const isManager = this.canManagePayroll();

    return this.items().filter((i) => {
      if (!isManager) {
        const userName = (user?.name ?? '').trim().toLowerCase();
        const loginName = (user?.userName ?? '').trim().toLowerCase();
        return (
          i.employeeId === user?.userId ||
          (userName !== '' && i.fullName.trim().toLowerCase() === userName) ||
          (loginName !== '' && i.employeeCode.trim().toLowerCase() === loginName)
        );
      }

      const matchPos =
        this.selectedPosition === 'ALL' || i.positionLabel === this.selectedPosition;
      const matchKw =
        !kw ||
        i.fullName.toLowerCase().includes(kw) ||
        i.employeeCode.toLowerCase().includes(kw);
      return matchPos && matchKw;
    });
  }

  get pagedItems(): PayrollItemView[] {
    const filtered = this.filteredItems;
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

  loadPayroll(): void {
    this.isLoading = true;
    const branchId = this.branchCtx.effectiveBranchId();
    this.employeeApi.getMonthlyPayroll(this.payrollYear, this.payrollMonth, branchId).subscribe({
      next: (list) => {
        this.items.set(list);
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
        this.message.error('Không tải được bảng lương tháng.');
      }
    });
  }

  openAdjustModal(item: PayrollItemView): void {
    this.adjustItem = item;
    this.formAllowance = item.allowance ?? 0;
    this.formBonus = item.bonus ?? 0;
    this.formManualDeduction = item.manualDeduction ?? 0;
    this.formStatus = item.status ?? 1;
    this.isAdjustModalOpen = true;
  }

  saveAdjustment(): void {
    if (!this.adjustItem) {
      return;
    }

    this.isSavingAdjust = true;
    this.employeeApi
      .savePayrollAdjustment({
        employeeId: this.adjustItem.employeeId,
        year: this.payrollYear,
        month: this.payrollMonth,
        allowance: Number(this.formAllowance) || 0,
        bonus: Number(this.formBonus) || 0,
        manualDeduction: Number(this.formManualDeduction) || 0,
        status: this.formStatus
      })
      .subscribe({
        next: () => {
          this.isSavingAdjust = false;
          this.isAdjustModalOpen = false;
          this.message.success(`Đã cập nhật bảng lương cho ${this.adjustItem?.fullName}!`);
          this.loadPayroll();
        },
        error: () => {
          this.isSavingAdjust = false;
          this.message.error('Không thể lưu điều chỉnh lương.');
        }
      });
  }

  openDetailModal(item: PayrollItemView): void {
    this.isDetailModalOpen = true;
    this.detailData.set(null);
    this.employeeApi
      .getMonthlyPayrollDetail(item.employeeId, this.payrollYear, this.payrollMonth)
      .subscribe({
        next: (detail) => this.detailData.set(detail),
        error: () => this.message.error('Không tải được chi tiết phiếu lương.')
      });
  }

  getStatusLabel(status: number): string {
    if (status === 2) {
      return 'Đã chốt';
    }
    if (status === 3) {
      return 'Đã trả';
    }
    return 'Nháp';
  }
}
