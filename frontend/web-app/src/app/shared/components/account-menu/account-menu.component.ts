import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { NzAvatarModule } from 'ng-zorro-antd/avatar';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzDropDownModule } from 'ng-zorro-antd/dropdown';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzMessageService } from 'ng-zorro-antd/message';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { AuthService } from '../../../core/auth/auth.service';

@Component({
  selector: 'app-account-menu',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzAvatarModule,
    NzButtonModule,
    NzDropDownModule,
    NzInputModule,
    NzModalModule,
    NzTabsModule,
    NzTagModule
  ],
  templateUrl: './account-menu.component.html',
  styleUrl: './account-menu.component.scss'
})
export class AccountMenuComponent {
  @Input() darkHeader = true;

  isAccountModalOpen = false;
  accountModalTabIndex = 0;
  isSavingProfile = false;
  isChangingPassword = false;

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

  get canAccessWorkspace(): boolean {
    const role = this.auth.currentUser()?.roles?.[0];
    return !!role && role !== 'Customer';
  }

  goToWorkspace(): void {
    const target = this.auth.getDefaultRouteForRoles(this.auth.currentUser()?.roles);
    this.router.navigateByUrl(target);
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

  logout(): void {
    this.auth.logout();
    this.isAccountModalOpen = false;
    this.message.info('Đã đăng xuất.');
    this.router.navigateByUrl('/');
  }
}
