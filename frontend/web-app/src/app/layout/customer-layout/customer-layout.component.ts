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
import { AuthService } from '../../core/auth/auth.service';
import { AccountMenuComponent } from '../../shared/components/account-menu/account-menu.component';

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
    AccountMenuComponent
  ],
  templateUrl: './customer-layout.component.html',
  styleUrl: './customer-layout.component.scss'
})
export class CustomerLayoutComponent {
  isLoginModalOpen = false;
  isLoggingIn = false;

  showBackToTop = false;
  selectedLang = 'vi';
  loginUsername = '';
  loginPassword = '';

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

        const targetRoute = this.auth.getDefaultRouteForRoles(res.roles);
        if (targetRoute !== '/') {
          this.router.navigateByUrl(targetRoute);
        }
      },
      error: (err) => {
        this.isLoggingIn = false;
        const msg =
          err?.error?.message ?? 'Đăng nhập thất bại. Vui lòng kiểm tra lại tài khoản.';
        this.message.error(msg);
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
