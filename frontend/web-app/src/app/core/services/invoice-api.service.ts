import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CategoryTotalItem, InvoiceMonthlySummary, PurchaseInvoiceItem } from '../models/invoice.model';

/**
 * Service giao tiếp API quản lý Hóa đơn nhập hàng và AI OCR.
 */
@Injectable({ providedIn: 'root' })
export class InvoiceApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/invoices`;

  getMonthlySummary(year: number, month: number): Observable<InvoiceMonthlySummary> {
    const params = new HttpParams().set('year', year).set('month', month);
    return this.http.get<InvoiceMonthlySummary>(this.baseUrl, { params });
  }

  createCategory(name: string): Observable<CategoryTotalItem> {
    return this.http.post<CategoryTotalItem>(`${this.baseUrl}/categories`, { name });
  }

  deleteCategory(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.baseUrl}/categories/${id}`);
  }

  parseInvoiceImage(file: File): Observable<{
    invoiceDate?: string;
    supplierName?: string;
    items: Array<{
      category: string;
      itemName: string;
      quantity: number;
      unit: string;
      unitPrice: number;
      totalAmount: number;
    }>;
  }> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<{
      invoiceDate?: string;
      supplierName?: string;
      items: Array<{
        category: string;
        itemName: string;
        quantity: number;
        unit: string;
        unitPrice: number;
        totalAmount: number;
      }>;
    }>(`${this.baseUrl}/ocr-parse`, formData);
  }

  createBatch(payload: Record<string, unknown>): Observable<PurchaseInvoiceItem[]> {
    return this.http.post<PurchaseInvoiceItem[]>(this.baseUrl, payload);
  }

  deleteInvoice(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.baseUrl}/${id}`);
  }
}
