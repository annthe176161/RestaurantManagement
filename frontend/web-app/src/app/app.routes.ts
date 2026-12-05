import { Routes } from '@angular/router';
import { CustomerLayoutComponent } from './layout/customer-layout/customer-layout.component';
import { AdminLayoutComponent } from './layout/admin-layout/admin-layout.component';
import { HomeComponent } from './features/home/home.component';
import { NewsfeedPageComponent } from './features/newsfeed/newsfeed-page.component';
import { WorkspaceModulePageComponent } from './features/workspace/workspace-module-page.component';
import { WeeklyScheduleComponent } from './features/employees/weekly-schedule.component';
import { StaffManagementComponent } from './features/employees/staff-management.component';
import { AttendanceComponent } from './features/employees/attendance.component';
import { PayrollPageComponent } from './features/employees/payroll-page.component';
import { InvoicesPageComponent } from './features/invoices/invoices-page.component';
import { ChatPageComponent } from './features/chat/chat-page.component';
import { BranchesPageComponent } from './features/branches/branches-page.component';
import { NewsfeedManageComponent } from './features/newsfeed/newsfeed-manage.component';
import { CompanyDashboardComponent } from './features/dashboard/company-dashboard.component';
import { SystemSettingsComponent } from './features/settings/system-settings.component';
import { MenuPageComponent } from './features/menu/menu-page.component';
import { authGuard, roleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  {
    path: '',
    component: CustomerLayoutComponent,
    children: [
      { path: '', component: HomeComponent },
      { path: 'newsfeed', component: NewsfeedPageComponent }
    ]
  },
  {
    path: 'workspace',
    component: AdminLayoutComponent,
    canActivate: [authGuard],
    children: [
      {
        path: 'dashboard',
        component: CompanyDashboardComponent,
        canActivate: [roleGuard(['SuperAdmin'])]
      },
      {
        path: 'branches',
        component: BranchesPageComponent,
        canActivate: [roleGuard(['SuperAdmin', 'BranchManager'])]
      },
      {
        path: 'newsfeed-manage',
        component: NewsfeedManageComponent,
        canActivate: [roleGuard(['SuperAdmin', 'BranchManager'])]
      },
      {
        path: 'orders',
        component: WorkspaceModulePageComponent,
        canActivate: [roleGuard(['Staff', 'BranchManager'])],
        data: {
          title: 'Gọi món tại bàn (POS)',
          subtitle: 'Tiếp nhận order từ khách tại bàn, gửi phiếu xuống bếp realtime và xử lý thanh toán thu ngân.',
          moduleKey: 'orders',
          highlights: [
            'Tạo order theo sơ đồ bàn',
            'Đẩy món trực tiếp xuống màn hình Bếp (KDS)',
            'Tính tiền, áp mã giảm giá & in hóa đơn'
          ]
        }
      },
      {
        path: 'kitchen',
        component: WorkspaceModulePageComponent,
        canActivate: [roleGuard(['Kitchen', 'BranchManager'])],
        data: {
          title: 'Màn hình Bếp / Bar (KDS)',
          subtitle: 'Nhận phiếu gọi món theo thứ tự thời gian thực, cập nhật trạng thái đang nấu / đã xong / hết món.',
          moduleKey: 'kitchen',
          highlights: [
            'Danh sách phiếu món chờ chế biến theo bàn',
            'Cập nhật trạng thái: Đang làm → Hoàn thành',
            'Báo hết nguyên liệu tức thời cho phục vụ'
          ]
        }
      },
      {
        path: 'table-booking',
        component: WorkspaceModulePageComponent,
        canActivate: [roleGuard(['BranchManager', 'Staff'])],
        data: {
          title: 'Đặt bàn & Sơ đồ bàn',
          subtitle: 'Duyệt yêu cầu đặt bàn trực tuyến của khách và quản lý sơ đồ bàn BBQ/VIP trực quan.',
          moduleKey: 'table-booking',
          highlights: [
            'Xác nhận / hủy yêu cầu đặt bàn online',
            'Sơ đồ bàn theo khu vực (VIP, BBQ, ngoài trời)',
            'Gộp bàn, chuyển bàn & check-in khách'
          ]
        }
      },
      {
        path: 'menu',
        component: MenuPageComponent,
        canActivate: [roleGuard(['SuperAdmin', 'BranchManager', 'Kitchen'])]
      },
      {
        path: 'staff-management',
        component: StaffManagementComponent,
        canActivate: [roleGuard(['SuperAdmin', 'BranchManager'])]
      },
      {
        path: 'employees',
        component: WeeklyScheduleComponent,
        canActivate: [roleGuard(['SuperAdmin', 'BranchManager', 'Staff', 'Kitchen'])]
      },
      {
        path: 'attendance',
        component: AttendanceComponent,
        canActivate: [roleGuard(['SuperAdmin', 'BranchManager', 'Staff', 'Kitchen'])]
      },
      {
        path: 'payroll',
        component: PayrollPageComponent,
        canActivate: [roleGuard(['SuperAdmin', 'BranchManager', 'Staff', 'Kitchen'])]
      },
      {
        path: 'invoices',
        component: InvoicesPageComponent,
        canActivate: [roleGuard(['SuperAdmin', 'BranchManager'])]
      },
      {
        path: 'inventory-suppliers',
        component: WorkspaceModulePageComponent,
        canActivate: [roleGuard(['BranchManager'])],
        data: {
          title: 'Kho & Nhà cung cấp',
          subtitle: 'Theo dõi tồn kho nguyên liệu (thịt, rau củ, gia vị Hàn Quốc), cảnh báo sắp hết và quản lý nhà cung cấp.',
          moduleKey: 'inventory-suppliers',
          highlights: [
            'Tồn kho nguyên liệu tại chi nhánh',
            'Cảnh báo sắp hết / sắp hết hạn',
            'Danh mục nhà cung cấp & phiếu nhập kho'
          ]
        }
      },
      {
        path: 'chat-notifications',
        component: ChatPageComponent,
        canActivate: [roleGuard(['SuperAdmin', 'BranchManager', 'Staff', 'Kitchen'])]
      },
      {
        path: 'reports',
        component: CompanyDashboardComponent,
        canActivate: [roleGuard(['SuperAdmin'])]
      },
      {
        path: 'settings',
        component: SystemSettingsComponent,
        canActivate: [roleGuard(['SuperAdmin'])]
      }
    ]
  },
  { path: '**', redirectTo: '' }
];
