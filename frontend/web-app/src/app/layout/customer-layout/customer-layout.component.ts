import { Component, HostListener } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzDropDownModule } from 'ng-zorro-antd/dropdown';
import { NzAvatarModule } from 'ng-zorro-antd/avatar';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-customer-layout',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    RouterOutlet,
    FormsModule,
    NzButtonModule,
    NzModalModule,
    NzInputModule,
    NzSelectModule,
    NzTagModule,
    NzDropDownModule,
    NzAvatarModule,
    NzTabsModule
  ],
  templateUrl: './customer-layout.component.html',
  styleUrl: './customer-layout.component.scss'
})
export class CustomerLayoutComponent {
  isLoginModalOpen = false;
  isLoggingIn = false;
  isAccountModalOpen = false;
  accountModalTabIndex = 0;
  isSavingProfile = false;
  isChangingPassword = false;

  showBackToTop = false;
  selectedLang = 'vi';
  loginUsername = '';
  loginPassword = '';

  profileName = '';
  profileEmail = '';
  profilePhone = '';

  currentPassword = '';
  newPassword = '';
  confirmPassword = '';

  constructor(
    public readonly auth: AuthService,
    private readonly message: NzMessageService,
    private readonly router: Router
  ) {}

  @HostListener('window:scroll')
  onWindowScroll(): void {
    this.showBackToTop = window.scrollY > 320;
  }

  scrollToTop(): void {
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  openLoginModal(): void {
    this.isLoginModalOpen = true;
  }

  closeLoginModal(): void {
    this.isLoginModalOpen = false;
  }

  submitLogin(): void {
    if (!this.loginUsername.trim() || !this.loginPassword.trim()) {
      this.message.warning('Vui lòng nhập tên đăng nhập và mật khẩu.');
      return;
    }

    this.isLoggingIn = true;
    this.auth.login(this.loginUsername.trim(), this.loginPassword).subscribe({
      next: (res) => {
        this.isLoggingIn = false;
        this.isLoginModalOpen = false;
        this.loginPassword = '';
        const roleLabel = this.auth.getRoleLabel(res.roles?.[0]);
        this.message.success(
          `Xin chào ${res.name || res.userName}${roleLabel ? ` (${roleLabel})` : ''}!`
        );
      },
      error: (err) => {
        this.isLoggingIn = false;
        const msg =
          err?.error?.message ?? 'Đăng nhập thất bại. Vui lòng kiểm tra lại tài khoản.';
        this.message.error(msg);
      }
    });
  }

  logout(): void {
    this.auth.logout();
    this.isAccountModalOpen = false;
    this.message.info('Đã đăng xuất.');
  }

  openAccountModal(tabIndex = 0): void {
    const user = this.auth.currentUser();
    if (!user) {
      return;
    }

    this.accountModalTabIndex = tabIndex;
    this.profileName = user.name ?? '';
    this.profileEmail = user.email ?? '';
    this.profilePhone = user.phoneNumber ?? '';
    this.currentPassword = '';
    this.newPassword = '';
    this.confirmPassword = '';
    this.isAccountModalOpen = true;

    this.auth.getProfile().subscribe({
      next: (profile) => {
        this.profileName = profile.name ?? '';
        this.profileEmail = profile.email ?? '';
        this.profilePhone = profile.phoneNumber ?? '';
      },
      error: () => {}
    });
  }

  closeAccountModal(): void {
    this.isAccountModalOpen = false;
  }

  saveProfile(): void {
    if (!this.profileName.trim()) {
      this.message.warning('Vui lòng nhập tên hiển thị.');
      return;
    }

    this.isSavingProfile = true;
    this.auth
      .updateProfile({
        name: this.profileName.trim(),
        email: this.profileEmail.trim(),
        phoneNumber: this.profilePhone.trim()
      })
      .subscribe({
        next: () => {
          this.isSavingProfile = false;
          this.message.success('Cập nhật thông tin tài khoản thành công!');
        },
        error: (err) => {
          this.isSavingProfile = false;
          this.message.error(err?.error?.message ?? 'Không thể cập nhật thông tin tài khoản.');
        }
      });
  }

  submitChangePassword(): void {
    if (!this.currentPassword || !this.newPassword || !this.confirmPassword) {
      this.message.warning('Vui lòng nhập đầy đủ thông tin mật khẩu.');
      return;
    }

    if (this.newPassword.length < 6) {
      this.message.warning('Mật khẩu mới phải có ít nhất 6 ký tự.');
      return;
    }

    if (this.newPassword !== this.confirmPassword) {
      this.message.warning('Mật khẩu xác nhận không khớp.');
      return;
    }

    this.isChangingPassword = true;
    this.auth.changePassword(this.currentPassword, this.newPassword).subscribe({
      next: (res) => {
        this.isChangingPassword = false;
        this.currentPassword = '';
        this.newPassword = '';
        this.confirmPassword = '';
        this.message.success(res?.message ?? 'Đổi mật khẩu thành công!');
      },
      error: (err) => {
        this.isChangingPassword = false;
        this.message.error(err?.error?.message ?? 'Không thể đổi mật khẩu.');
      }
    });
  }

  scrollTo(sectionId: string): void {
    if (this.router.url !== '/') {
      this.router.navigateByUrl('/').then(() => {
        setTimeout(() => {
          document.getElementById(sectionId)?.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }, 80);
      });
      return;
    }
    document.getElementById(sectionId)?.scrollIntoView({ behavior: 'smooth', block: 'start' });
  }
}
