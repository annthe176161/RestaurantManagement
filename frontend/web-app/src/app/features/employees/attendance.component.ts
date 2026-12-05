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
import { NzMessageService } from 'ng-zorro-antd/message';
import { AuthService } from '../../core/auth/auth.service';
import { BranchContextService } from '../../core/branch/branch-context.service';
import { AttendanceItem } from '../../core/models/employee.model';
import { EmployeeApiService } from '../../core/services/employee-api.service';

@Component({
  selector: 'app-attendance',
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
    NzPaginationModule
  ],
  templateUrl: './attendance.component.html',
  styleUrl: './attendance.component.scss'
})
export class AttendanceComponent implements OnInit {
  private readonly employeeApi = inject(EmployeeApiService);
  private readonly message = inject(NzMessageService);
  readonly auth = inject(AuthService);
  readonly branchCtx = inject(BranchContextService);

  constructor() {
    effect(() => {
      this.branchCtx.effectiveBranchId();
      this.loadAttendances();
    });
  }

  readonly items = signal<AttendanceItem[]>([]);
  selectedDate = this.toIsoDate(new Date());
  searchKeyword = '';
  selectedPosition = 'ALL';
  pageIndex = 1;
  pageSize = 10;
  readonly pageSizeOptions = [5, 10, 20, 50];
  readonly timeDropdownOptions: string[] = this.buildTimeOptions();
  isLoading = false;

  // Manual edit modal
  isEditModalOpen = false;
  isSavingEdit = false;
  editingItem: AttendanceItem | null = null;
  editCheckIn = '';
  editCheckOut = '';

  readonly canEdit = computed(() =>
    this.auth.hasRole('SuperAdmin') || this.auth.hasRole('BranchManager')
  );

  ngOnInit(): void {
    this.loadAttendances();
  }

  get filteredItems(): AttendanceItem[] {
    const kw = this.searchKeyword.trim().toLowerCase();
    return this.items().filter((item) => {
      const matchPos =
        this.selectedPosition === 'ALL' || item.positionLabel === this.selectedPosition;
      const matchKw =
        !kw ||
        item.fullName.toLowerCase().includes(kw) ||
        item.employeeCode.toLowerCase().includes(kw);
      return matchPos && matchKw;
    });
  }

  get pagedItems(): AttendanceItem[] {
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

  loadAttendances(): void {
    this.isLoading = true;
    const branchId = this.branchCtx.effectiveBranchId();
    this.employeeApi.getAttendances(this.selectedDate, branchId).subscribe({
      next: (list) => {
        this.items.set(list);
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
        this.message.error('Không tải được dữ liệu chấm công.');
      }
    });
  }

  checkIn(item: AttendanceItem): void {
    this.employeeApi
      .checkIn({ employeeId: item.employeeId, workDate: this.selectedDate })
      .subscribe({
        next: (updated) => {
          this.replaceItem(updated);
          this.message.success(`Đã check-in cho ${updated.fullName} lúc ${updated.checkInTime}!`);
        },
        error: (err) => this.message.error(err?.error?.message ?? 'Không thể check-in.')
      });
  }

  checkOut(item: AttendanceItem): void {
    this.employeeApi
      .checkOut({ employeeId: item.employeeId, workDate: this.selectedDate })
      .subscribe({
        next: (updated) => {
          this.replaceItem(updated);
          this.message.success(
            `Đã check-out cho ${updated.fullName} (${updated.workedHours} giờ)!`
          );
        },
        error: (err) => this.message.error(err?.error?.message ?? 'Không thể check-out.')
      });
  }

  openEditModal(item: AttendanceItem): void {
    this.editingItem = item;
    this.editCheckIn = item.checkInTime ?? item.scheduledStart ?? '10:00';
    this.editCheckOut = item.checkOutTime ?? item.scheduledEnd ?? '15:00';
    this.isEditModalOpen = true;
  }

  saveManualAttendance(): void {
    if (!this.editingItem) {
      return;
    }

    if (this.editCheckIn && this.editCheckOut && this.editCheckOut < this.editCheckIn) {
      this.message.warning('Giờ ra phải sau giờ vào.');
      return;
    }

    this.isSavingEdit = true;
    this.employeeApi
      .upsertAttendance({
        employeeId: this.editingItem.employeeId,
        workDate: this.selectedDate,
        checkInTime: this.editCheckIn || null,
        checkOutTime: this.editCheckOut || null
      })
      .subscribe({
        next: (updated) => {
          this.isSavingEdit = false;
          this.isEditModalOpen = false;
          this.replaceItem(updated);
          this.message.success(`Đã cập nhật chấm công cho ${updated.fullName}!`);
        },
        error: (err) => {
          this.isSavingEdit = false;
          this.message.error(err?.error?.message ?? 'Không thể cập nhật chấm công.');
        }
      });
  }

  private replaceItem(updated: AttendanceItem): void {
    this.items.update((list) =>
      list.map((i) => (i.employeeId === updated.employeeId ? updated : i))
    );
  }

  private buildTimeOptions(): string[] {
    const options: string[] = [];
    for (let h = 6; h <= 23; h++) {
      for (const m of [0, 30]) {
        options.push(`${String(h).padStart(2, '0')}:${String(m).padStart(2, '0')}`);
      }
    }
    return options;
  }

  private toIsoDate(date: Date): string {
    const y = date.getFullYear();
    const m = String(date.getMonth() + 1).padStart(2, '0');
    const d = String(date.getDate()).padStart(2, '0');
    return `${y}-${m}-${d}`;
  }
}
