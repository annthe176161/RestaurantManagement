import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AuthService, UserProfile } from '../../core/auth/auth.service';
import { BranchContextService } from '../../core/branch/branch-context.service';
import { SystemConfigModel } from '../../core/models/branch.model';
import { ShiftTemplateItem } from '../../core/models/employee.model';
import { BranchApiService } from '../../core/services/branch-api.service';
import { EmployeeApiService } from '../../core/services/employee-api.service';

const SETTINGS_STORAGE_KEY = 'rm_system_settings';

@Component({
  selector: 'app-system-settings',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzButtonModule,
    NzInputModule,
    NzSelectModule,
    NzTagModule,
    NzTabsModule
  ],
  templateUrl: './system-settings.component.html',
  styleUrl: './system-settings.component.scss'
})
export class SystemSettingsComponent implements OnInit {
  private readonly branchApi = inject(BranchApiService);
  private readonly employeeApi = inject(EmployeeApiService);
  private readonly message = inject(NzMessageService);
  readonly auth = inject(AuthService);
  readonly branchCtx = inject(BranchContextService);

  readonly users = signal<UserProfile[]>([]);
  readonly templates = signal<ShiftTemplateItem[]>([]);

  config: SystemConfigModel = this.loadSavedConfig();
  isSavingTemplate = false;

  ngOnInit(): void {
    this.branchCtx.loadBranches();
    this.loadUsers();
    this.loadShiftTemplates();
  }

  loadUsers(): void {
    this.branchApi.getUsers().subscribe({
      next: (list) => this.users.set(list || []),
      error: () => this.message.error('Không tải được danh sách tài khoản.')
    });
  }

  loadShiftTemplates(): void {
    this.employeeApi.getShiftTemplates().subscribe({
      next: (list) => this.templates.set((list || []).filter((t) => !t.isDayOff)),
      error: () => this.message.error('Không tải được mẫu ca làm việc.')
    });
  }

  saveGeneralConfig(): void {
    localStorage.setItem(SETTINGS_STORAGE_KEY, JSON.stringify(this.config));
    this.message.success('Đã lưu cấu hình vận hành hệ thống!');
  }

  assignUserBranch(user: UserProfile, branchId: string | null): void {
    this.branchApi.assignUserBranch(user.userId, branchId).subscribe({
      next: (updated) => {
        this.users.update((list) =>
          list.map((u) => (u.userId === updated.userId ? updated : u))
        );
        this.message.success(`Đã cập nhật cơ sở cho tài khoản ${updated.userName}!`);
      },
      error: () => this.message.error('Không thể cập nhật cơ sở cho tài khoản.')
    });
  }

  saveTemplate(tpl: ShiftTemplateItem): void {
    this.isSavingTemplate = true;
    this.employeeApi
      .updateShiftTemplate(tpl.id, {
        name: tpl.name,
        startTime: tpl.startTime,
        endTime: tpl.endTime
      })
      .subscribe({
        next: () => {
          this.isSavingTemplate = false;
          this.message.success(`Đã cập nhật khung giờ ${tpl.name}!`);
        },
        error: (err) => {
          this.isSavingTemplate = false;
          this.message.error(err?.error?.message ?? 'Không thể cập nhật mẫu ca.');
        }
      });
  }

  private loadSavedConfig(): SystemConfigModel {
    try {
      const raw = localStorage.getItem(SETTINGS_STORAGE_KEY);
      if (raw) {
        return JSON.parse(raw) as SystemConfigModel;
      }
    } catch {
      // Ignore parse errors and return defaults
    }

    return {
      brandName: 'Seoul Garden Korean BBQ & Hotpot',
      hotline: '1900 6868',
      contactEmail: 'contact@seoulgarden.vn',
      defaultOpenTime: '10:00',
      defaultCloseTime: '22:30',
      monthlyPaidOffDays: 4,
      attendanceRoundingMinutes: 30
    };
  }
}
