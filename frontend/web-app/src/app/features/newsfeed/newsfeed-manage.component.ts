import { Component, OnInit, computed, effect, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { NzMessageService } from 'ng-zorro-antd/message';
import { AuthService } from '../../core/auth/auth.service';
import { BranchContextService } from '../../core/branch/branch-context.service';
import { NewsfeedPostDto } from '../../core/models/newsfeed.model';
import { NewsfeedApiService } from '../../core/services/newsfeed-api.service';

@Component({
  selector: 'app-newsfeed-manage',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    NzButtonModule,
    NzInputModule,
    NzModalModule,
    NzSelectModule,
    NzTagModule,
    NzPopconfirmModule,
    NzToolTipModule
  ],
  templateUrl: './newsfeed-manage.component.html',
  styleUrl: './newsfeed-manage.component.scss'
})
export class NewsfeedManageComponent implements OnInit {
  private readonly newsfeedApi = inject(NewsfeedApiService);
  private readonly message = inject(NzMessageService);
  readonly auth = inject(AuthService);
  readonly branchCtx = inject(BranchContextService);

  readonly posts = signal<NewsfeedPostDto[]>([]);
  readonly categories = ['Khuyến mãi', 'Món mới', 'Sự kiện'];
  readonly sampleImages = [
    { label: 'BBQ Thịt nướng', url: 'images/bbq-hero.jpg' },
    { label: 'Phòng VIP', url: 'images/vip-dining.jpg' },
    { label: 'Lẩu Kimchi', url: 'images/kimchi-hotpot.jpg' }
  ];

  readonly isSuperAdmin = computed(() => this.auth.hasRole('SuperAdmin'));

  isModalOpen = false;
  isSaving = false;
  isUploading = false;
  editingId: string | null = null;
  formBranchId: string | null = null;
  formCategory = 'Khuyến mãi';
  formTitle = '';
  formContent = '';
  formMediaType: 'image' | 'video' = 'image';
  formMediaUrl = 'images/bbq-hero.jpg';

  constructor() {
    effect(() => {
      this.branchCtx.effectiveBranchId();
      this.loadPosts();
    });
  }

  ngOnInit(): void {
    this.loadPosts();
  }

  loadPosts(): void {
    const branchId = this.branchCtx.effectiveBranchId();
    this.newsfeedApi.getPosts(branchId).subscribe({
      next: (list) => this.posts.set(list || []),
      error: () => this.message.error('Không tải được danh sách bài viết.')
    });
  }

  openCreateModal(): void {
    this.editingId = null;
    this.formBranchId = this.isSuperAdmin()
      ? this.branchCtx.effectiveBranchId()
      : this.branchCtx.effectiveBranchId();
    this.formCategory = 'Khuyến mãi';
    this.formTitle = '';
    this.formContent = '';
    this.formMediaType = 'image';
    this.formMediaUrl = 'images/bbq-hero.jpg';
    this.isModalOpen = true;
  }

  openEditModal(p: NewsfeedPostDto): void {
    this.editingId = p.id;
    this.formBranchId = p.branchId ?? null;
    this.formCategory = p.category;
    this.formTitle = p.title;
    this.formContent = p.content;
    this.formMediaType = (p.mediaType as 'image' | 'video') || 'image';
    this.formMediaUrl = p.mediaUrl ?? '';
    this.isModalOpen = true;
  }

  onImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) {
      return;
    }

    this.isUploading = true;

    this.newsfeedApi.uploadImage(file).subscribe({
      next: (relativePath) => {
        this.isUploading = false;
        this.formMediaType = 'image';
        this.formMediaUrl = relativePath;
        this.message.success('Đã tải ảnh lên!');
      },
      error: (err) => {
        this.isUploading = false;
        this.message.error(err?.error?.message ?? 'Không thể tải ảnh lên.');
      }
    });

    input.value = '';
  }

  resolvePreviewUrl(url: string): string {
    return this.newsfeedApi.resolveMediaUrl(url);
  }

  savePost(): void {
    if (!this.formTitle.trim() || !this.formContent.trim()) {
      this.message.warning('Vui lòng nhập tiêu đề và nội dung bài viết.');
      return;
    }

    const user = this.auth.currentUser();
    const targetBranchId = this.isSuperAdmin()
      ? this.formBranchId
      : this.branchCtx.effectiveBranchId();

    this.isSaving = true;
    const payload = {
      branchId: targetBranchId,
      authorUserId: user?.userId ?? 'admin',
      authorName: user?.name || user?.userName || 'Quản lý',
      category: this.formCategory,
      title: this.formTitle.trim(),
      content: this.formContent.trim(),
      mediaType: this.formMediaUrl.trim() ? this.formMediaType : null,
      mediaUrl: this.formMediaUrl.trim() || null
    };

    const req$ = this.editingId
      ? this.newsfeedApi.updatePost(this.editingId, payload)
      : this.newsfeedApi.createPost(payload);

    req$.subscribe({
      next: () => {
        this.isSaving = false;
        this.isModalOpen = false;
        this.message.success(this.editingId ? 'Đã cập nhật bài viết!' : 'Đã đăng bài lên Newsfeed!');
        this.loadPosts();
      },
      error: (err) => {
        this.isSaving = false;
        this.message.error(err?.error?.message ?? 'Không thể lưu bài viết.');
      }
    });
  }

  deletePost(p: NewsfeedPostDto): void {
    this.newsfeedApi.deletePost(p.id).subscribe({
      next: () => {
        this.posts.update((list) => list.filter((item) => item.id !== p.id));
        this.message.info('Đã xóa bài viết.');
      },
      error: () => this.message.error('Không thể xóa bài viết.')
    });
  }
}
