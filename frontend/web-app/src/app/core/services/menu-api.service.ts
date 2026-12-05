import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { MenuCategoryDto, MenuItemDto } from '../models/menu.model';

/**
 * Service giao tiếp API quản lý Danh mục và Món ăn Thực đơn.
 */
@Injectable({ providedIn: 'root' })
export class MenuApiService {
  private readonly http = inject(HttpClient);
  private readonly categoryUrl = `${environment.apiUrl}/api/menu-categories`;
  private readonly itemUrl = `${environment.apiUrl}/api/menu-items`;

  getCategories(): Observable<MenuCategoryDto[]> {
    return this.http.get<MenuCategoryDto[]>(this.categoryUrl);
  }

  createCategory(payload: {
    nameVi: string;
    nameKo?: string;
    sortOrder?: number;
  }): Observable<MenuCategoryDto> {
    return this.http.post<MenuCategoryDto>(this.categoryUrl, payload);
  }

  deleteCategory(id: string): Observable<void> {
    return this.http.delete<void>(`${this.categoryUrl}/${id}`);
  }

  getItems(): Observable<MenuItemDto[]> {
    return this.http.get<MenuItemDto[]>(this.itemUrl);
  }

  createItem(payload: Record<string, unknown>): Observable<MenuItemDto> {
    return this.http.post<MenuItemDto>(this.itemUrl, payload);
  }

  updateItem(id: string, payload: Record<string, unknown>): Observable<MenuItemDto> {
    return this.http.put<MenuItemDto>(`${this.itemUrl}/${id}`, payload);
  }

  deleteItem(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.itemUrl}/${id}`);
  }

  toggleItemActive(id: string): Observable<MenuItemDto> {
    return this.http.patch<MenuItemDto>(`${this.itemUrl}/${id}/toggle-active`, {});
  }
}
