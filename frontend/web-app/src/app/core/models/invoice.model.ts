// Mô hình dữ liệu Hóa đơn nhập hàng theo hạng mục và tháng

export interface PurchaseInvoiceItem {
  id: string;
  invoiceDate: string;
  category: string;
  supplierName: string;
  itemName: string;
  quantity: number;
  unit: string;
  unitPrice: number;
  totalAmount: number;
  source: string;
  note?: string;
}

export interface CategoryTotalItem {
  categoryId: string;
  category: string;
  totalAmount: number;
  count: number;
}

export interface InvoiceMonthlySummary {
  year: number;
  month: number;
  monthlyTotal: number;
  categoryTotals: CategoryTotalItem[];
  items: PurchaseInvoiceItem[];
}

export interface DraftInvoiceRow {
  category: string;
  itemName: string;
  quantity: number;
  unit: string;
  unitPrice: number;
  totalAmount: number;
}
