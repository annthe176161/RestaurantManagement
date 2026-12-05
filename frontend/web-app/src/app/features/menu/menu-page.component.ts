import { Component, ElementRef, OnInit, ViewChild, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzTabsModule } from 'ng-zorro-antd/tabs';
import { NzSwitchModule } from 'ng-zorro-antd/switch';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { NzMessageService } from 'ng-zorro-antd/message';
import html2canvas from 'html2canvas';
import { jsPDF } from 'jspdf';
import { MenuCategoryDto, MenuItemDto, PrintableMenuGroup } from '../../core/models/menu.model';
import { MenuApiService } from '../../core/services/menu-api.service';

@Component({
  selector: 'app-menu-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzButtonModule,
    NzInputModule,
    NzModalModule,
    NzSelectModule,
    NzTagModule,
    NzTabsModule,
    NzSwitchModule,
    NzPopconfirmModule,
    NzToolTipModule
  ],
  templateUrl: './menu-page.component.html',
  styleUrl: './menu-page.component.scss'
})
export class MenuPageComponent implements OnInit {
  @ViewChild('menuPrintSheet') menuPrintSheet?: ElementRef<HTMLElement>;

  private readonly menuApi = inject(MenuApiService);
  private readonly message = inject(NzMessageService);

  readonly categories = signal<MenuCategoryDto[]>([]);
  readonly items = signal<MenuItemDto[]>([]);

  selectedCategoryFilter = 'ALL';
  searchKeyword = '';

  // Print settings
  paperSize: 'a4' | 'a3' = 'a4';
  printTheme: 'classic' | 'modern' = 'classic';
  menuTitle = 'THỰC ĐƠN SEOUL GARDEN';
  menuSubtitle = 'Korean BBQ & Hotpot · Tinh hoa ẩm thực Hàn Quốc';
  isExportingPdf = false;

  // Category modal
  isCatModalOpen = false;
  isSavingCat = false;
  catNameVi = '';
  catNameKo = '';

  // Item modal
  isItemModalOpen = false;
  isSavingItem = false;
  editingItemId: string | null = null;
  formCategoryId = '';
  formNameVi = '';
  formNameKo = '';
  formDescription = '';
  formPrice = 150000;
  formUnit = 'Phần';
  formIsCombo = false;
  formIsActive = true;

  readonly printableGroups = computed<PrintableMenuGroup[]>(() => {
    const activeItems = this.items().filter((i) => i.isActive);
    return this.categories()
      .map((cat) => ({
        category: cat,
        items: activeItems.filter((i) => i.categoryId === cat.id)
      }))
      .filter((g) => g.items.length > 0);
  });

  ngOnInit(): void {
    this.loadCategories();
    this.loadItems();
  }

  get filteredItems(): MenuItemDto[] {
    const kw = this.searchKeyword.trim().toLowerCase();
    return this.items().filter((i) => {
      const matchCat =
        this.selectedCategoryFilter === 'ALL' || i.categoryId === this.selectedCategoryFilter;
      const matchKw =
        !kw ||
        i.nameVi.toLowerCase().includes(kw) ||
        (i.nameKo ?? '').toLowerCase().includes(kw) ||
        i.code.toLowerCase().includes(kw);
      return matchCat && matchKw;
    });
  }

  loadCategories(): void {
    this.menuApi.getCategories().subscribe({
      next: (list) => this.categories.set(list || []),
      error: () => this.message.error('Không tải được danh mục thực đơn.')
    });
  }

  loadItems(): void {
    this.menuApi.getItems().subscribe({
      next: (list) => this.items.set(list || []),
      error: () => this.message.error('Không tải được danh sách món ăn.')
    });
  }

  openCatModal(): void {
    this.catNameVi = '';
    this.catNameKo = '';
    this.isCatModalOpen = true;
  }

  saveCategory(): void {
    if (!this.catNameVi.trim()) {
      this.message.warning('Vui lòng nhập tên danh mục.');
      return;
    }

    this.isSavingCat = true;
    this.menuApi
      .createCategory({
        nameVi: this.catNameVi.trim(),
        nameKo: this.catNameKo.trim() || undefined,
        sortOrder: this.categories().length + 1
      })
      .subscribe({
        next: () => {
          this.isSavingCat = false;
          this.isCatModalOpen = false;
          this.message.success('Đã thêm danh mục mới!');
          this.loadCategories();
        },
        error: () => {
          this.isSavingCat = false;
          this.message.error('Không thể thêm danh mục.');
        }
      });
  }

  deleteCategory(cat: MenuCategoryDto): void {
    this.menuApi.deleteCategory(cat.id).subscribe({
      next: () => {
        this.message.info(`Đã xóa danh mục ${cat.nameVi}.`);
        this.loadCategories();
      },
      error: () => this.message.error('Không thể xóa danh mục.')
    });
  }

  openCreateItemModal(): void {
    this.editingItemId = null;
    this.formCategoryId = this.categories()[0]?.id ?? '';
    this.formNameVi = '';
    this.formNameKo = '';
    this.formDescription = '';
    this.formPrice = 150000;
    this.formUnit = 'Phần';
    this.formIsCombo = false;
    this.formIsActive = true;
    this.isItemModalOpen = true;
  }

  openEditItemModal(item: MenuItemDto): void {
    this.editingItemId = item.id;
    this.formCategoryId = item.categoryId;
    this.formNameVi = item.nameVi;
    this.formNameKo = item.nameKo ?? '';
    this.formDescription = item.description ?? '';
    this.formPrice = item.defaultPrice;
    this.formUnit = item.unit || 'Phần';
    this.formIsCombo = item.isCombo;
    this.formIsActive = item.isActive;
    this.isItemModalOpen = true;
  }

  saveItem(): void {
    if (!this.formCategoryId) {
      this.message.warning('Vui lòng tạo hoặc chọn danh mục món trước.');
      return;
    }
    if (!this.formNameVi.trim()) {
      this.message.warning('Vui lòng nhập tên món ăn.');
      return;
    }

    this.isSavingItem = true;
    const payload = {
      categoryId: this.formCategoryId,
      nameVi: this.formNameVi.trim(),
      nameKo: this.formNameKo.trim() || null,
      description: this.formDescription.trim() || null,
      defaultPrice: Number(this.formPrice) || 0,
      unit: this.formUnit.trim() || 'Phần',
      isCombo: this.formIsCombo,
      isActive: this.formIsActive
    };

    const req$ = this.editingItemId
      ? this.menuApi.updateItem(this.editingItemId, payload)
      : this.menuApi.createItem(payload);

    req$.subscribe({
      next: () => {
        this.isSavingItem = false;
        this.isItemModalOpen = false;
        this.message.success(this.editingItemId ? 'Đã cập nhật món ăn!' : 'Đã thêm món mới!');
        this.loadItems();
      },
      error: (err) => {
        this.isSavingItem = false;
        this.message.error(err?.error?.message ?? 'Không thể lưu món ăn.');
      }
    });
  }

  deleteItem(item: MenuItemDto): void {
    this.menuApi.deleteItem(item.id).subscribe({
      next: () => {
        this.items.update((list) => list.filter((i) => i.id !== item.id));
        this.message.info(`Đã xóa món ${item.nameVi}.`);
      },
      error: () => this.message.error('Không thể xóa món ăn.')
    });
  }

  toggleItemActive(item: MenuItemDto): void {
    this.menuApi.toggleItemActive(item.id).subscribe({
      next: (updated) => {
        this.items.update((list) =>
          list.map((i) => (i.id === updated.id ? updated : i))
        );
      },
      error: () => this.message.error('Không thể cập nhật trạng thái món.')
    });
  }

  async exportMenuPdf(): Promise<void> {
    if (!this.menuPrintSheet) {
      return;
    }

    this.isExportingPdf = true;
    try {
      const canvas = await html2canvas(this.menuPrintSheet.nativeElement, {
        scale: 2,
        backgroundColor: '#ffffff',
        useCORS: true
      });
      const imgData = canvas.toDataURL('image/png');
      const pdf = new jsPDF({
        orientation: 'portrait',
        unit: 'mm',
        format: this.paperSize
      });

      const pageWidth = pdf.internal.pageSize.getWidth();
      const pageHeight = pdf.internal.pageSize.getHeight();
      const imgWidth = pageWidth - 16;
      const imgHeight = (canvas.height * imgWidth) / canvas.width;

      let heightLeft = imgHeight;
      let position = 8;

      pdf.addImage(imgData, 'PNG', 8, position, imgWidth, imgHeight);
      heightLeft -= pageHeight - 16;

      while (heightLeft > 0) {
        position = heightLeft - imgHeight + 8;
        pdf.addPage();
        pdf.addImage(imgData, 'PNG', 8, position, imgWidth, imgHeight);
        heightLeft -= pageHeight - 16;
      }

      pdf.save(`thuc-don-seoul-garden-${this.paperSize.toUpperCase()}.pdf`);
      this.message.success(`Đã xuất file PDF khổ ${this.paperSize.toUpperCase()} để mang đi in ấn!`);
    } catch {
      this.message.error('Không thể xuất file PDF thực đơn.');
    } finally {
      this.isExportingPdf = false;
    }
  }

  printNow(): void {
    window.print();
  }
}
