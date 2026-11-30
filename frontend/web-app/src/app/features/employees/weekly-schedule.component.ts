import { Component, ElementRef, OnInit, ViewChild, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzAvatarModule } from 'ng-zorro-antd/avatar';
import html2canvas from 'html2canvas';
import { jsPDF } from 'jspdf';
import { AuthService } from '../../core/auth/auth.service';
import { environment } from '../../../environments/environment';

export interface EmployeeItem {
  id: string;
  employeeCode: string;
  fullName: string;
  position: number;
  positionLabel: string;
  isActive: boolean;
}

export interface ShiftTemplateItem {
  id: string;
  name: string;
  startTime: string;
  endTime: string;
  isDayOff: boolean;
}

export interface WeeklyScheduleItem {
  id: string;
  employeeId: string;
  employeeName: string;
  employeeCode: string;
  positionLabel: string;
  shiftTemplateId: string;
  shiftName: string;
  workDate: string;
  startTime: string;
  endTime: string;
  isDayOff: boolean;
  status: number;
  note?: string;
}

export interface WeekDayColumn {
  dateStr: string;
  dayLabel: string;
  shortDate: string;
  isToday: boolean;
}

@Component({
  selector: 'app-weekly-schedule',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzButtonModule,
    NzInputModule,
    NzModalModule,
    NzSelectModule,
    NzTagModule,
    NzSwitchModule,
    NzAvatarModule
  ],
  templateUrl: './weekly-schedule.component.html',
  styleUrl: './weekly-schedule.component.scss'
})
export class WeeklyScheduleComponent implements OnInit {
  @ViewChild('scheduleExportArea') scheduleExportArea?: ElementRef<HTMLElement>;

  private readonly http = inject(HttpClient);
  private readonly message = inject(NzMessageService);
  readonly auth = inject(AuthService);

  readonly employees = signal<EmployeeItem[]>([]);
  readonly shiftTemplates = signal<ShiftTemplateItem[]>([]);
  readonly schedules = signal<WeeklyScheduleItem[]>([]);
  readonly weekStart = signal<Date>(this.getMonday(new Date()));

  readonly startTimePresets = ['09:30', '10:00', '10:30', '16:30', '17:00', '17:30'];
  readonly endTimePresets = ['14:30', '15:00', '20:00', '21:00', '22:00', '22:30'];

  searchKeyword = '';
  selectedPosition = 'ALL';
  isLoading = false;
  isExporting = false;

  // Shift assignment modal state
  isShiftModalOpen = false;
  isSavingShift = false;
  editingScheduleId: string | null = null;
  modalEmployee: EmployeeItem | null = null;
  modalDay: WeekDayColumn | null = null;
  modalShiftTemplateId = '';
  modalStartTime = '10:00';
  modalEndTime = '15:00';
  modalIsEndOfShift = false;
  modalIsDayOff = false;
  modalNote = '';

  // Add employee modal state
  isEmployeeModalOpen = false;
  isSavingEmployee = false;
  newEmpCode = '';
  newEmpName = '';
  newEmpPosition = 2;

  readonly canEdit = computed(() =>
    this.auth.hasRole('SuperAdmin') || this.auth.hasRole('BranchManager')
  );

  readonly weekDays = computed<WeekDayColumn[]>(() => {
    const monday = this.weekStart();
    const todayStr = this.toIsoDate(new Date());
    const labels = ['Thứ 2', 'Thứ 3', 'Thứ 4', 'Thứ 5', 'Thứ 6', 'Thứ 7', 'Chủ nhật'];

    return labels.map((dayLabel, idx) => {
      const d = new Date(monday);
      d.setDate(monday.getDate() + idx);
      const dateStr = this.toIsoDate(d);
      const dd = String(d.getDate()).padStart(2, '0');
      const mm = String(d.getMonth() + 1).padStart(2, '0');
      return {
        dateStr,
        dayLabel,
        shortDate: `${dd}/${mm}`,
        isToday: dateStr === todayStr
      };
    });
  });

  readonly weekRangeLabel = computed(() => {
    const days = this.weekDays();
    const year = this.weekStart().getFullYear();
    return `${days[0].shortDate} – ${days[6].shortDate}/${year}`;
  });

  readonly workShiftTemplates = computed(() =>
    this.shiftTemplates().filter((t) => !t.isDayOff)
  );

  ngOnInit(): void {
    this.loadInitialData();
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

  loadInitialData(): void {
    this.http
      .get<EmployeeItem[]>(`${environment.apiUrl}/api/schedules/employees`)
      .subscribe({
        next: (list) => this.employees.set(list),
        error: () => this.message.error('Không tải được danh sách nhân viên.')
      });

    this.http
      .get<ShiftTemplateItem[]>(`${environment.apiUrl}/api/schedules/shift-templates`)
      .subscribe({
        next: (list) => this.shiftTemplates.set(list),
        error: () => this.message.error('Không tải được danh sách ca làm.')
      });

    this.loadWeeklySchedules();
  }

  loadWeeklySchedules(): void {
    this.isLoading = true;
    const weekStartStr = this.toIsoDate(this.weekStart());
    this.http
      .get<WeeklyScheduleItem[]>(
        `${environment.apiUrl}/api/schedules/weekly?weekStart=${weekStartStr}`
      )
      .subscribe({
        next: (list) => {
          this.schedules.set(list);
          this.isLoading = false;
        },
        error: () => {
          this.isLoading = false;
          this.message.error('Không tải được lịch làm việc tuần.');
        }
      });
  }

  changeWeek(offsetDays: number): void {
    const next = new Date(this.weekStart());
    next.setDate(next.getDate() + offsetDays);
    this.weekStart.set(next);
    this.loadWeeklySchedules();
  }

  goToCurrentWeek(): void {
    this.weekStart.set(this.getMonday(new Date()));
    this.loadWeeklySchedules();
  }

  getScheduleCell(employeeId: string, dateStr: string): WeeklyScheduleItem | undefined {
    return this.schedules().find(
      (s) => s.employeeId === employeeId && s.workDate === dateStr
    );
  }

  openShiftModal(emp: EmployeeItem, day: WeekDayColumn): void {
    if (!this.canEdit()) {
      return;
    }

    const existing = this.getScheduleCell(emp.id, day.dateStr);
    this.modalEmployee = emp;
    this.modalDay = day;
    this.editingScheduleId = existing?.id ?? null;

    if (existing) {
      this.modalIsDayOff = existing.isDayOff;
      this.modalShiftTemplateId = existing.shiftTemplateId;
      this.modalStartTime = existing.startTime || '10:00';
      this.modalEndTime = existing.endTime || '15:00';
      this.modalIsEndOfShift = existing.note === 'Kết ca' || existing.endTime === '23:00';
      this.modalNote = existing.note === 'Kết ca' ? '' : (existing.note ?? '');
    } else {
      const firstWorkShift = this.workShiftTemplates()[0];
      this.modalIsDayOff = false;
      this.modalIsEndOfShift = false;
      this.modalShiftTemplateId = firstWorkShift?.id ?? '';
      this.modalStartTime = firstWorkShift?.startTime ?? '10:00';
      this.modalEndTime = firstWorkShift?.endTime ?? '15:00';
      this.modalNote = '';
    }

    this.isShiftModalOpen = true;
  }

  selectTemplatePreset(tpl: ShiftTemplateItem): void {
    this.modalIsDayOff = false;
    this.modalIsEndOfShift = false;
    this.modalShiftTemplateId = tpl.id;
    this.modalStartTime = tpl.startTime;
    this.modalEndTime = tpl.endTime;
  }

  selectDayOffPreset(): void {
    this.modalIsDayOff = true;
    this.modalIsEndOfShift = false;
  }

  setStartTimePreset(time: string): void {
    this.modalStartTime = time;
  }

  setEndTimePreset(time: string): void {
    this.modalIsEndOfShift = false;
    this.modalEndTime = time;
  }

  setEndOfShiftPreset(): void {
    this.modalIsEndOfShift = true;
    this.modalEndTime = '23:00';
  }

  formatDisplayEndTime(item: WeeklyScheduleItem): string {
    if (item.note === 'Kết ca' || item.endTime === '23:00') {
      return 'Kết ca';
    }
    return item.endTime;
  }

  saveShift(): void {
    if (!this.modalEmployee || !this.modalDay) {
      return;
    }

    const noteToSave = this.modalIsDayOff
      ? this.modalNote.trim() || null
      : this.modalIsEndOfShift
        ? 'Kết ca'
        : this.modalNote.trim() || null;

    this.isSavingShift = true;
    this.http
      .post<WeeklyScheduleItem>(`${environment.apiUrl}/api/schedules/upsert`, {
        employeeId: this.modalEmployee.id,
        shiftTemplateId: this.modalIsDayOff ? null : this.modalShiftTemplateId || null,
        workDate: this.modalDay.dateStr,
        startTime: this.modalIsDayOff ? '00:00' : this.modalStartTime,
        endTime: this.modalIsDayOff ? '00:00' : this.modalEndTime,
        isDayOff: this.modalIsDayOff,
        note: noteToSave
      })
      .subscribe({
        next: (saved) => {
          this.isSavingShift = false;
          this.isShiftModalOpen = false;
          this.schedules.update((list) => {
            const idx = list.findIndex(
              (s) => s.employeeId === saved.employeeId && s.workDate === saved.workDate
            );
            if (idx >= 0) {
              const copy = [...list];
              copy[idx] = saved;
              return copy;
            }
            return [...list, saved];
          });
          this.message.success('Đã lưu lịch làm việc!');
        },
        error: (err) => {
          this.isSavingShift = false;
          this.message.error(err?.error?.message ?? 'Không thể lưu lịch làm việc.');
        }
      });
  }

  deleteShift(): void {
    if (!this.editingScheduleId) {
      return;
    }

    const idToDelete = this.editingScheduleId;
    this.isSavingShift = true;
    this.http.delete(`${environment.apiUrl}/api/schedules/${idToDelete}`).subscribe({
      next: () => {
        this.isSavingShift = false;
        this.isShiftModalOpen = false;
        this.schedules.update((list) => list.filter((s) => s.id !== idToDelete));
        this.message.info('Đã xóa ca làm.');
      },
      error: () => {
        this.isSavingShift = false;
        this.message.error('Không thể xóa ca làm.');
      }
    });
  }

  copyPreviousWeek(): void {
    this.http
      .post<{ copiedCount: number }>(
        `${environment.apiUrl}/api/schedules/copy-previous-week`,
        { targetWeekStart: this.toIsoDate(this.weekStart()) }
      )
      .subscribe({
        next: (res) => {
          this.message.success(`Đã sao chép ${res.copiedCount} ca làm từ tuần trước!`);
          this.loadWeeklySchedules();
        },
        error: (err) => {
          this.message.warning(err?.error?.message ?? 'Không sao chép được lịch tuần trước.');
        }
      });
  }

  async exportAsImage(): Promise<void> {
    if (!this.scheduleExportArea) {
      return;
    }
    this.isExporting = true;
    try {
      const canvas = await html2canvas(this.scheduleExportArea.nativeElement, {
        scale: 2,
        backgroundColor: '#ffffff',
        useCORS: true
      });
      const link = document.createElement('a');
      link.download = `lich-lam-tuan-${this.toIsoDate(this.weekStart())}.png`;
      link.href = canvas.toDataURL('image/png');
      link.click();
      this.message.success('Đã chụp ảnh lịch làm (PNG) để gửi cho nhân viên!');
    } catch {
      this.message.error('Không thể chụp ảnh lịch làm.');
    } finally {
      this.isExporting = false;
    }
  }

  async exportAsPdf(): Promise<void> {
    if (!this.scheduleExportArea) {
      return;
    }
    this.isExporting = true;
    try {
      const canvas = await html2canvas(this.scheduleExportArea.nativeElement, {
        scale: 2,
        backgroundColor: '#ffffff',
        useCORS: true
      });
      const imgData = canvas.toDataURL('image/png');
      const pdf = new jsPDF({
        orientation: 'landscape',
        unit: 'mm',
        format: 'a4'
      });
      const pageWidth = pdf.internal.pageSize.getWidth();
      const pageHeight = pdf.internal.pageSize.getHeight();
      const ratio = Math.min((pageWidth - 16) / canvas.width, (pageHeight - 16) / canvas.height);
      const w = canvas.width * ratio;
      const h = canvas.height * ratio;
      pdf.addImage(imgData, 'PNG', (pageWidth - w) / 2, 8, w, h);
      pdf.save(`lich-lam-tuan-${this.toIsoDate(this.weekStart())}.pdf`);
      this.message.success('Đã xuất file PDF lịch làm việc!');
    } catch {
      this.message.error('Không thể xuất file PDF.');
    } finally {
      this.isExporting = false;
    }
  }

  openEmployeeModal(): void {
    this.newEmpCode = '';
    this.newEmpName = '';
    this.newEmpPosition = 2;
    this.isEmployeeModalOpen = true;
  }

  saveEmployee(): void {
    if (!this.newEmpCode.trim() || !this.newEmpName.trim()) {
      this.message.warning('Vui lòng nhập mã nhân viên và họ tên.');
      return;
    }

    this.isSavingEmployee = true;
    this.http
      .post<EmployeeItem>(`${environment.apiUrl}/api/schedules/employees`, {
        employeeCode: this.newEmpCode.trim(),
        fullName: this.newEmpName.trim(),
        position: this.newEmpPosition,
        contractType: 1
      })
      .subscribe({
        next: (emp) => {
          this.isSavingEmployee = false;
          this.isEmployeeModalOpen = false;
          this.employees.update((list) => [...list, emp]);
          this.message.success(`Đã thêm nhân viên ${emp.fullName}!`);
        },
        error: (err) => {
          this.isSavingEmployee = false;
          this.message.error(err?.error?.message ?? 'Không thể thêm nhân viên.');
        }
      });
  }

  getShiftBadgeClass(item: WeeklyScheduleItem): string {
    if (item.isDayOff) {
      return 'shift-off';
    }
    if (item.shiftName.includes('sáng')) {
      return 'shift-morning';
    }
    if (item.shiftName.includes('chiều')) {
      return 'shift-afternoon';
    }
    if (item.shiftName.includes('Cả ngày') || item.shiftName.includes('Full')) {
      return 'shift-full';
    }
    return 'shift-evening';
  }

  private getMonday(date: Date): Date {
    const d = new Date(date.getFullYear(), date.getMonth(), date.getDate());
    const day = d.getDay();
    const diff = day === 0 ? -6 : 1 - day;
    d.setDate(d.getDate() + diff);
    return d;
  }

  private toIsoDate(date: Date): string {
    const y = date.getFullYear();
    const m = String(date.getMonth() + 1).padStart(2, '0');
    const d = String(date.getDate()).padStart(2, '0');
    return `${y}-${m}-${d}`;
  }
}
