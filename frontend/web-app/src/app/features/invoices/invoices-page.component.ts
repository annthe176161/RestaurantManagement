import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzButtonModule } from 'ng-zorro-antd/button';
import { NzInputModule } from 'ng-zorro-antd/input';
import { NzSelectModule } from 'ng-zorro-antd/select';
import { NzTagModule } from 'ng-zorro-antd/tag';
import { NzModalModule } from 'ng-zorro-antd/modal';
import { NzPaginationModule } from 'ng-zorro-antd/pagination';
import { NzPopconfirmModule } from 'ng-zorro-antd/popconfirm';
import { NzToolTipModule } from 'ng-zorro-antd/tooltip';
import { NzMessageService } from 'ng-zorro-antd/message';
import {
  DraftInvoiceRow,
  InvoiceMonthlySummary,
  PurchaseInvoiceItem
} from '../../core/models/invoice.model';
import { InvoiceApiService } from '../../core/services/invoice-api.service';

@Component({
  selector: 'app-invoices-page',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    NzButtonModule,
    NzInputModule,
    NzSelectModule,
    NzTagModule,
    NzModalModule,
    NzPaginationModule,
    NzPopconfirmModule,
    NzToolTipModule
  ],
  templateUrl: './invoices-page.component.html',
  styleUrl: './invoices-page.component.scss'
})
export class InvoicesPageComponent implements OnInit {
  private readonly invoiceApi = inject(InvoiceApiService);
  private readonly message = inject(NzMessageService);

  readonly units = ['kg', 'g', 'thùng', 'chai', 'lon', 'hộp', 'gói', 'bó', 'lít'];

  get categories(): string[] {
    return this.summary().categoryTotals.map((c) => c.category);
  }

  // Add category modal state
  isCategoryModalOpen = false;
  isSavingCategory = false;
  newCategoryName = '';

  // Two-level view: null = Bảng tổng hợp, string = Chi tiết hạng mục
  activeCategory: string | null = null;
  readonly paidCategories = signal<Record<string, boolean>>({});

  readonly summary = signal<InvoiceMonthlySummary>({
    year: new Date().getFullYear(),
    month: new Date().getMonth() + 1,
    monthlyTotal: 0,
    categoryTotals: [],
    items: []
  });

  selectedYear = new Date().getFullYear();
  selectedMonth = new Date().getMonth() + 1;
  selectedCategory = 'ALL';
  filterDate = '';
  searchKeyword = '';
  pageIndex = 1;
  pageSize = 10;
  readonly pageSizeOptions = [5, 10, 20, 50];
  isLoading = false;

  // Create / OCR modal state
  isModalOpen = false;
  isSaving = false;
  isParsingOcr = false;
  modalMode: 'Manual' | 'AiOcr' = 'Manual';
  draftDate = this.toIsoDate(new Date());
  draftSupplier = '';
  draftRows: DraftInvoiceRow[] = [];

  ngOnInit(): void {
    this.loadInvoices();
  }

  get filteredItems(): PurchaseInvoiceItem[] {
    const kw = this.searchKeyword.trim().toLowerCase();
    return this.summary().items.filter((i) => {
      const matchCat =
        this.selectedCategory === 'ALL' || i.category === this.selectedCategory;
      const matchDate = !this.filterDate || i.invoiceDate === this.filterDate;
      const matchKw =
        !kw ||
        i.itemName.toLowerCase().includes(kw) ||
        i.supplierName.toLowerCase().includes(kw);
      return matchCat && matchDate && matchKw;
    });
  }

  get pagedItems(): PurchaseInvoiceItem[] {
    const filtered = this.filteredItems;
    const totalPages = Math.max(1, Math.ceil(filtered.length / this.pageSize));
    const safePage = Math.min(this.pageIndex, totalPages);
    const start = (safePage - 1) * this.pageSize;
    return filtered.slice(start, start + this.pageSize);
  }

  onFilterChange(): void {
    this.pageIndex = 1;
  }

  onPageIndexChange(page: number): void {
    this.pageIndex = page;
  }

  onPageSizeChange(size: number): void {
    this.pageSize = size;
    this.pageIndex = 1;
  }

  selectCategoryCard(cat: string): void {
    this.activeCategory = cat;
    this.selectedCategory = cat;
    this.pageIndex = 1;
  }

  backToSummary(): void {
    this.activeCategory = null;
    this.selectedCategory = 'ALL';
    this.filterDate = '';
    this.searchKeyword = '';
    this.pageIndex = 1;
  }

  toggleCategoryPaid(cat: string, event: Event): void {
    event.stopPropagation();
    const key = `${this.selectedYear}-${this.selectedMonth}-${cat}`;
    this.paidCategories.update((map) => ({ ...map, [key]: !map[key] }));
  }

  isCategoryPaid(cat: string): boolean {
    const key = `${this.selectedYear}-${this.selectedMonth}-${cat}`;
    return !!this.paidCategories()[key];
  }

  get activeCategoryTotal(): number {
    if (!this.activeCategory) {
      return this.summary().monthlyTotal;
    }
    return (
      this.summary().categoryTotals.find((c) => c.category === this.activeCategory)?.totalAmount ?? 0
    );
  }

  loadInvoices(): void {
    this.isLoading = true;
    this.invoiceApi.getMonthlySummary(this.selectedYear, this.selectedMonth).subscribe({
      next: (res) => {
        this.summary.set(res);
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
        this.message.error('Không tải được danh sách hóa đơn.');
      }
    });
  }

  openCategoryModal(): void {
    this.newCategoryName = '';
    this.isCategoryModalOpen = true;
  }

  saveCategory(): void {
    if (!this.newCategoryName.trim()) {
      this.message.warning('Vui lòng nhập tên hạng mục.');
      return;
    }

    this.isSavingCategory = true;
    this.invoiceApi.createCategory(this.newCategoryName.trim()).subscribe({
      next: () => {
        this.isSavingCategory = false;
        this.isCategoryModalOpen = false;
        this.message.success('Đã thêm hạng mục mới!');
        this.loadInvoices();
      },
      error: (err) => {
        this.isSavingCategory = false;
        this.message.error(err?.error?.message ?? 'Không thể thêm hạng mục.');
      }
    });
  }

  openManualModal(): void {
    this.modalMode = 'Manual';
    this.draftDate = this.toIsoDate(new Date());
    this.draftSupplier = '';
    this.draftRows = [
      {
        category: this.activeCategory ?? this.categories[0],
        itemName: '',
        quantity: 1,
        unit: 'kg',
        unitPrice: 0,
        totalAmount: 0
      }
    ];
    this.isModalOpen = true;
  }

  openOcrModal(): void {
    this.modalMode = 'AiOcr';
    this.draftDate = this.toIsoDate(new Date());
    this.draftSupplier = '';
    this.draftRows = [];
    this.isModalOpen = true;
  }

  onOcrFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) {
      return;
    }

    this.isParsingOcr = true;

    this.invoiceApi.parseInvoiceImage(file).subscribe({
      next: (res) => {
        this.isParsingOcr = false;
        this.draftDate = res.invoiceDate || this.toIsoDate(new Date());
        this.draftSupplier = res.supplierName || '';
        this.draftRows = (res.items || []).map((r) => ({ ...r }));
        this.message.success(`AI đã đọc xong ${this.draftRows.length} mặt hàng từ ảnh!`);
      },
      error: () => {
        this.isParsingOcr = false;
        this.message.error('Không thể đọc ảnh hóa đơn.');
      }
    });

    input.value = '';
  }

  addDraftRow(): void {
    this.draftRows.push({
      category: 'Khác',
      itemName: '',
      quantity: 1,
      unit: 'kg',
      unitPrice: 0,
      totalAmount: 0
    });
  }

  removeDraftRow(index: number): void {
    this.draftRows.splice(index, 1);
  }

  recalcRow(row: DraftInvoiceRow): void {
    row.totalAmount = Math.round((Number(row.quantity) || 0) * (Number(row.unitPrice) || 0));
  }

  saveDraftInvoices(): void {
    const validRows = this.draftRows.filter(
      (r) => r.itemName.trim() && Number(r.quantity) > 0
    );
    if (validRows.length === 0) {
      this.message.warning('Vui lòng nhập ít nhất 1 mặt hàng hợp lệ.');
      return;
    }

    this.isSaving = true;
    this.invoiceApi
      .createBatch({
        invoiceDate: this.draftDate,
        supplierName: this.draftSupplier.trim() || 'Nhà cung cấp lẻ',
        source: this.modalMode,
        items: validRows
      })
      .subscribe({
        next: () => {
          this.isSaving = false;
          this.isModalOpen = false;
          this.message.success(`Đã lưu ${validRows.length} mục hóa đơn!`);
          this.loadInvoices();
        },
        error: () => {
          this.isSaving = false;
          this.message.error('Không thể lưu hóa đơn.');
        }
      });
  }

  deleteInvoice(id: string): void {
    this.invoiceApi.deleteInvoice(id).subscribe({
      next: () => {
        this.message.info('Đã xóa mục hóa đơn.');
        this.loadInvoices();
      },
      error: () => this.message.error('Không thể xóa mục hóa đơn.')
    });
  }

  private toIsoDate(date: Date): string {
    const y = date.getFullYear();
    const m = String(date.getMonth() + 1).padStart(2, '0');
    const d = String(date.getDate()).padStart(2, '0');
    return `${y}-${m}-${d}`;
  }
}
