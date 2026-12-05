import { Component, OnInit, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { NzLayoutModule } from 'ng-zorro-antd/layout';
import { NzMenuModule } from 'ng-zorro-antd/menu';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzBadgeModule } from 'ng-zorro-antd/badge';
import { NzDropDownModule } from 'ng-zorro-antd/dropdown';
import { AuthService } from '../../core/auth/auth.service';
import { BranchContextService } from '../../core/branch/branch-context.service';
import { AppNotification, NotificationService } from '../../core/notifications/notification.service';
import { AccountMenuComponent } from '../../shared/components/account-menu/account-menu.component';

export interface WorkspaceMenuItem {
  label: string;
  route: string;
  roles: string[];
  badge?: string;
}

const ALL_MENU_ITEMS: WorkspaceMenuItem[] = [
  {
    label: 'Tổng quan doanh thu',
    route: '/workspace/dashboard',
    roles: ['SuperAdmin']
  },
  {
    label: 'Quản lý cơ sở',
    route: '/workspace/branches',
    roles: ['SuperAdmin', 'BranchManager']
  },
  {
    label: 'Đăng bài Newsfeed',
    route: '/workspace/newsfeed-manage',
    roles: ['SuperAdmin', 'BranchManager']
  },
  {
    label: 'Gọi món tại bàn (POS)',
    route: '/workspace/orders',
    roles: ['Staff', 'BranchManager']
  },
  {
    label: 'Màn hình Bếp (KDS)',
    route: '/workspace/kitchen',
    roles: ['Kitchen', 'BranchManager']
  },
  {
    label: 'Đặt bàn & Sơ đồ bàn',
    route: '/workspace/table-booking',
    roles: ['BranchManager', 'Staff']
  },
  {
    label: 'Thực đơn & In menu',
    route: '/workspace/menu',
    roles: ['SuperAdmin', 'BranchManager', 'Kitchen']
  },
  {
    label: 'Quản lý nhân viên',
    route: '/workspace/staff-management',
    roles: ['SuperAdmin', 'BranchManager']
  },
  {
    label: 'Lịch làm & Bảng lương',
    route: '/workspace/employees',
    roles: ['SuperAdmin', 'BranchManager', 'Staff', 'Kitchen']
  },
  {
    label: 'Chấm công nhân viên',
    route: '/workspace/attendance',
    roles: ['SuperAdmin', 'BranchManager', 'Staff', 'Kitchen']
  },
  {
    label: 'Bảng lương nhân viên',
    route: '/workspace/payroll',
    roles: ['SuperAdmin', 'BranchManager', 'Staff', 'Kitchen']
  },
  {
    label: 'Hóa đơn & AI OCR',
    route: '/workspace/invoices',
    roles: ['SuperAdmin', 'BranchManager']
  },
  {
    label: 'Kho & Nhà cung cấp',
    route: '/workspace/inventory-suppliers',
    roles: ['BranchManager']
  },
  {
    label: 'Chat & Thông báo',
    route: '/workspace/chat-notifications',
    roles: ['SuperAdmin', 'BranchManager', 'Staff', 'Kitchen']
  },
  {
    label: 'Báo cáo & Xuất Excel',
    route: '/workspace/reports',
    roles: ['SuperAdmin']
  },
  {
    label: 'Cài đặt hệ thống',
    route: '/workspace/settings',
    roles: ['SuperAdmin']
  }
];

@Component({
  selector: 'app-admin-layout',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    RouterLinkActive,
    RouterOutlet,
    NzLayoutModule,
    NzMenuModule,
    NzTagModule,
    NzButtonModule,
    NzSelectModule,
    NzBadgeModule,
    NzDropDownModule,
    AccountMenuComponent
  ],
  templateUrl: './admin-layout.component.html',
  styleUrl: './admin-layout.component.scss'
})
export class AdminLayoutComponent implements OnInit {
  readonly branchCtx = inject(BranchContextService);
  readonly notifyService = inject(NotificationService);
  readonly menuItems = computed(() => {
    const roles = this.auth.currentUser()?.roles ?? [];
    return ALL_MENU_ITEMS.filter((item) => item.roles.some((r) => roles.includes(r)));
  });

  readonly currentRoleLabel = computed(() =>
    this.auth.getRoleLabel(this.auth.currentUser()?.roles?.[0])
  );

  constructor(
    public readonly auth: AuthService,
    public readonly router: Router
  ) {}

  ngOnInit(): void {
    this.branchCtx.loadBranches();
    this.notifyService.start();
  }

  onNotificationClick(item: AppNotification): void {
    this.notifyService.markRead(item.id);
    if (item.route) {
      this.router.navigateByUrl(item.route);
    }
  }
}
