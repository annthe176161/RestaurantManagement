// Mô hình báo cáo chi nhánh và cấu hình hệ thống

export interface BranchReportRow {
  branchId: string;
  branchCode: string;
  branchName: string;
  totalTables: number;
  staffCount: number;
  managerCount: number;
  totalWorkedHours: number;
  totalPayroll: number;
}

export interface SystemConfigModel {
  brandName: string;
  hotline: string;
  contactEmail: string;
  defaultOpenTime: string;
  defaultCloseTime: string;
  monthlyPaidOffDays: number;
  attendanceRoundingMinutes: number;
}
