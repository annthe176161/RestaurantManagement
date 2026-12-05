import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzMessageService } from 'ng-zorro-antd/message';
import { BranchOption } from '../../core/branch/branch-context.service';
import { BranchReportRow } from '../../core/models/branch.model';
import { EmployeeItem, PayrollItemView } from '../../core/models/employee.model';
import { InvoiceMonthlySummary } from '../../core/models/invoice.model';
import { BranchApiService } from '../../core/services/branch-api.service';
import { EmployeeApiService } from '../../core/services/employee-api.service';
import { InvoiceApiService } from '../../core/services/invoice-api.service';

@Component({
  selector: 'app-company-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzButtonModule,
    NzSelectModule,
    NzTagModule
  ],
  templateUrl: './company-dashboard.component.html',
  styleUrl: './company-dashboard.component.scss'
})
export class CompanyDashboardComponent implements OnInit {
  private readonly branchApi = inject(BranchApiService);
  private readonly employeeApi = inject(EmployeeApiService);
  private readonly invoiceApi = inject(InvoiceApiService);
  private readonly message = inject(NzMessageService);

  selectedYear = new Date().getFullYear();
  selectedMonth = new Date().getMonth() + 1;
  isLoading = false;

  readonly branches = signal<BranchOption[]>([]);
  readonly employees = signal<EmployeeItem[]>([]);
  readonly payrolls = signal<PayrollItemView[]>([]);
  readonly invoiceSummary = signal<InvoiceMonthlySummary>({
    year: this.selectedYear,
    month: this.selectedMonth,
    monthlyTotal: 0,
    categoryTotals: [],
    items: []
  });

  readonly totalTables = computed(() =>
    this.branches().reduce((sum, b) => sum + (b.totalTables || 0), 0)
  );

  readonly totalPayrollCost = computed(() =>
    this.payrolls().reduce((sum, p) => sum + (p.netSalary || 0), 0)
  );

  readonly totalInvoiceCost = computed(() => this.invoiceSummary().monthlyTotal || 0);

  readonly totalCompanyOperatingCost = computed(
    () => this.totalPayrollCost() + this.totalInvoiceCost()
  );

  readonly branchReports = computed<BranchReportRow[]>(() => {
    const emps = this.employees();
    const payrollMap = new Map(this.payrolls().map((p) => [p.employeeId, p]));

    return this.branches().map((b) => {
      const branchEmps = emps.filter((e) => e.branchId === b.id);
      let hours = 0;
      let payroll = 0;
      let managers = 0;

      for (const e of branchEmps) {
        if (e.position === 1) {
          managers++;
        }
        const p = payrollMap.get(e.id);
        if (p) {
          hours += p.totalWorkedHours || 0;
          payroll += p.netSalary || 0;
        }
      }

      return {
        branchId: b.id,
        branchCode: b.code,
        branchName: b.name,
        totalTables: b.totalTables || 0,
        staffCount: branchEmps.length,
        managerCount: managers,
        totalWorkedHours: Math.round(hours * 100) / 100,
        totalPayroll: payroll
      };
    });
  });

  ngOnInit(): void {
    this.loadReportData();
  }

  loadReportData(): void {
    this.isLoading = true;
    forkJoin({
      branchesRes: this.branchApi.getBranches(100),
      employees: this.employeeApi.getEmployees(),
      payrolls: this.employeeApi.getMonthlyPayroll(this.selectedYear, this.selectedMonth),
      invoices: this.invoiceApi.getMonthlySummary(this.selectedYear, this.selectedMonth)
    }).subscribe({
      next: ({ branchesRes, employees, payrolls, invoices }) => {
        const branchList = Array.isArray(branchesRes)
          ? branchesRes
          : (branchesRes?.items ?? []);
        this.branches.set(branchList);
        this.employees.set(employees || []);
        this.payrolls.set(payrolls || []);
        this.invoiceSummary.set(invoices);
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
        this.message.error('Không tải được dữ liệu thống kê toàn công ty.');
      }
    });
  }

  getCategoryPercent(amount: number): number {
    const total = this.totalInvoiceCost();
    if (total <= 0) {
      return 0;
    }
    return Math.round((amount / total) * 1000) / 10;
  }

  exportExcelCsv(): void {
    const lines: string[] = [];
    lines.push(`BAO CAO THONG KE TOAN CONG TY - THANG ${this.selectedMonth}/${this.selectedYear}`);
    lines.push('');
    lines.push('1. THONG KE NHAN SU & QUY LUONG THEO CO SO');
    lines.push('Ma co so,Ten co so,So ban,Tong nhan su,Quan ly,Tong gio cong,Quy luong (VND)');
    for (const r of this.branchReports()) {
      lines.push(
        `"${r.branchCode}","${r.branchName}",${r.totalTables},${r.staffCount},${r.managerCount},${r.totalWorkedHours},${r.totalPayroll}`
      );
    }
    lines.push('');
    lines.push('2. THONG KE CHI PHI HOA DON NHAP HANG THEO HANG MUC');
    lines.push('Hang muc,So hoa don,Tong tien (VND),Ty trong (%)');
    for (const c of this.invoiceSummary().categoryTotals) {
      lines.push(
        `"${c.category}",${c.count},${c.totalAmount},${this.getCategoryPercent(c.totalAmount)}`
      );
    }
    lines.push('');
    lines.push(`Tong quy luong,${this.totalPayrollCost()}`);
    lines.push(`Tong chi phi hoa don,${this.totalInvoiceCost()}`);
    lines.push(`Tong chi phi van hanh,${this.totalCompanyOperatingCost()}`);

    const blob = new Blob(['\uFEFF' + lines.join('\r\n')], {
      type: 'text/csv;charset=utf-8;'
    });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `bao-cao-cong-ty-T${this.selectedMonth}-${this.selectedYear}.csv`;
    a.click();
    URL.revokeObjectURL(url);
    this.message.success('Đã xuất file báo cáo Excel (.csv)!');
  }
}
