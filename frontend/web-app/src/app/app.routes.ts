import { Routes } from '@angular/router';
import { CustomerLayoutComponent } from './layout/customer-layout/customer-layout.component';
import { AdminLayoutComponent } from './layout/admin-layout/admin-layout.component';
import { HomeComponent } from './features/home/home.component';
import { NewsfeedPageComponent } from './features/newsfeed/newsfeed-page.component';
import { WorkspaceModulePageComponent } from './features/workspace/workspace-module-page.component';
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
        component: WorkspaceModulePageComponent,
        canActivate: [roleGuard(['SuperAdmin'])],
        data: {
          title: 'Tổng quan doanh thu toàn chuỗi',
          subtitle: 'Theo dõi doanh thu, chi phí nhập hàng, lợi nhuận và hiệu suất từng chi nhánh theo thời gian thực.',
          moduleKey: 'dashboard',
          highlights: [
            'Doanh thu toàn chuỗi theo ngày / tuần / tháng',
            'So sánh hiệu suất giữa các cơ sở',
            'Báo cáo lãi lỗ & dòng tiền tổng hợp'
          ]
        }
      },
      {
        path: 'branches',
        component: WorkspaceModulePageComponent,
        canActivate: [roleGuard(['SuperAdmin', 'BranchManager'])],
        data: {
          title: 'Quản lý cơ sở & chi nhánh',
          subtitle: 'Quản lý danh sách nhà hàng, giờ mở cửa, hotline, trạng thái hoạt động và điều hành chi nhánh.',
          moduleKey: 'branches',
          apiEndpoint: '/api/branches',
          highlights: [
            'Danh sách cơ sở & cấu hình chi nhánh',
            'Theo dõi tình trạng bàn trống / đang phục vụ',
            'Phân công Quản lý cơ sở'
          ]
        }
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
        component: WorkspaceModulePageComponent,
        canActivate: [roleGuard(['SuperAdmin', 'BranchManager', 'Kitchen'])],
        data: {
          title: 'Thực đơn & In menu',
          subtitle: 'Quản lý danh mục món ăn, giá bán theo cơ sở, bật/tắt trạng thái còn món và xuất PDF in menu.',
          moduleKey: 'menu',
          apiEndpoint: '/api/menu-categories',
          highlights: [
            'Quản lý món ăn (Thịt nướng, Lẩu, Tokbokki, Combo)',
            'Cập nhật trạng thái Còn món / Hết món',
            'Xuất PDF in menu & QR Menu tại bàn'
          ]
        }
      },
      {
        path: 'employees',
        component: WorkspaceModulePageComponent,
        canActivate: [roleGuard(['SuperAdmin', 'BranchManager', 'Staff', 'Kitchen'])],
        data: {
          title: 'Nhân sự, Lịch làm việc & Tính lương',
          subtitle: 'Xếp lịch ca làm theo tuần, chấm công Check-in/Check-out và tổng hợp bảng công, bảng lương.',
          moduleKey: 'employees',
          highlights: [
            'Lịch làm việc theo tuần (Ca sáng / chiều / tối)',
            'Check-in / Check-out giờ làm thực tế',
            'Bảng công, phụ cấp, thưởng & phiếu lương'
          ]
        }
      },
      {
        path: 'invoices',
        component: WorkspaceModulePageComponent,
        canActivate: [roleGuard(['SuperAdmin', 'BranchManager'])],
        data: {
          title: 'Hóa đơn xuất/nhập & AI OCR',
          subtitle: 'Quản lý hóa đơn bán hàng, hóa đơn nhập hàng và dùng AI bóc tách dữ liệu hóa đơn giấy.',
          moduleKey: 'invoices',
          highlights: [
            'Hóa đơn bán hàng (Xuất) & chi phí nhập (Mua)',
            'Tải ảnh/PDF để AI OCR đọc bảng mặt hàng',
            'Đối soát & lưu chứng từ kế toán'
          ]
        }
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
        component: WorkspaceModulePageComponent,
        canActivate: [roleGuard(['BranchManager', 'Staff', 'Kitchen'])],
        data: {
          title: 'Chat & Thông báo Realtime',
          subtitle: 'Trao đổi nhanh giữa Bếp – Phục vụ – Quản lý theo chi nhánh và nhận thông báo đặt bàn, đổi ca.',
          moduleKey: 'chat-notifications',
          highlights: [
            'Kênh chat nội bộ theo chi nhánh & bộ phận',
            'Thông báo đơn đặt bàn mới & duyệt đổi ca',
            'Cảnh báo món hoàn thành / hết nguyên liệu'
          ]
        }
      },
      {
        path: 'reports',
        component: WorkspaceModulePageComponent,
        canActivate: [roleGuard(['SuperAdmin'])],
        data: {
          title: 'Báo cáo tài chính & Xuất Excel',
          subtitle: 'Tổng hợp báo cáo cuối tháng toàn chuỗi và xuất file Excel chuẩn kế toán.',
          moduleKey: 'reports',
          highlights: [
            'Bảng kê hóa đơn đầu vào / đầu ra',
            'Báo cáo doanh thu – chi phí – lợi nhuận',
            'Xuất báo cáo tổng hợp ra file .xlsx'
          ]
        }
      },
      {
        path: 'settings',
        component: WorkspaceModulePageComponent,
        canActivate: [roleGuard(['SuperAdmin'])],
        data: {
          title: 'Cài đặt hệ thống',
          subtitle: 'Quản lý phân quyền vai trò, tài khoản quản lý cơ sở và cấu hình vận hành toàn chuỗi.',
          moduleKey: 'settings',
          highlights: [
            'Phân quyền RBAC theo vai trò',
            'Quản lý tài khoản Quản lý cơ sở',
            'Cấu hình thông số chuỗi nhà hàng'
          ]
        }
      }
    ]
  },
  { path: '**', redirectTo: '' }
];
