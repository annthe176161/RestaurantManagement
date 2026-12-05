// Mô hình dữ liệu Thực đơn và nhóm món in ấn

export interface MenuCategoryDto {
  id: string;
  nameVi: string;
  nameKo?: string;
  nameEn?: string;
  sortOrder: number;
  isActive: boolean;
}

export interface MenuItemDto {
  id: string;
  categoryId: string;
  categoryName: string;
  code: string;
  nameVi: string;
  nameKo?: string;
  description?: string;
  defaultPrice: number;
  unit: string;
  isCombo: boolean;
  isActive: boolean;
}

export interface PrintableMenuGroup {
  category: MenuCategoryDto;
  items: MenuItemDto[];
}
