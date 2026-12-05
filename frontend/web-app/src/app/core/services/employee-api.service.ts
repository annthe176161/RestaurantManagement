import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AttendanceItem,
  EmployeeItem,
  MonthlyPayrollDetail,
  PayrollItemView,
  ShiftTemplateItem,
  WeeklyScheduleItem
} from '../models/employee.model';

/**
 * Service giao tiếp API miền Nhân sự, Ca làm, Chấm công và Bảng lương.
 */
@Injectable({ providedIn: 'root' })
export class EmployeeApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/schedules`;

  getEmployees(branchId?: string | null): Observable<EmployeeItem[]> {
    let params = new HttpParams();
    if (branchId) {
      params = params.set('branchId', branchId);
    }
    return this.http.get<EmployeeItem[]>(`${this.baseUrl}/employees`, { params });
  }

  createEmployee(payload: Record<string, unknown>): Observable<EmployeeItem> {
    return this.http.post<EmployeeItem>(`${this.baseUrl}/employees`, payload);
  }

  updateEmployee(id: string, payload: Record<string, unknown>): Observable<EmployeeItem> {
    return this.http.put<EmployeeItem>(`${this.baseUrl}/employees/${id}`, payload);
  }

  assignEmployeeBranch(id: string, branchId: string): Observable<EmployeeItem> {
    return this.http.put<EmployeeItem>(`${this.baseUrl}/employees/${id}/branch`, { branchId });
  }

  deleteEmployee(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.baseUrl}/employees/${id}`);
  }

  getShiftTemplates(): Observable<ShiftTemplateItem[]> {
    return this.http.get<ShiftTemplateItem[]>(`${this.baseUrl}/shift-templates`);
  }

  updateShiftTemplate(
    id: string,
    payload: { name: string; startTime: string; endTime: string }
  ): Observable<ShiftTemplateItem> {
    return this.http.put<ShiftTemplateItem>(`${this.baseUrl}/shift-templates/${id}`, payload);
  }

  getWeeklySchedules(weekStart: string, branchId?: string | null): Observable<WeeklyScheduleItem[]> {
    let params = new HttpParams().set('weekStart', weekStart);
    if (branchId) {
      params = params.set('branchId', branchId);
    }
    return this.http.get<WeeklyScheduleItem[]>(`${this.baseUrl}/weekly`, { params });
  }

  upsertWeeklySchedule(payload: {
    employeeId: string;
    shiftTemplateId?: string | null;
    workDate: string;
    startTime?: string;
    endTime?: string;
    isDayOff?: boolean;
    note?: string | null;
  }): Observable<WeeklyScheduleItem> {
    return this.http.post<WeeklyScheduleItem>(`${this.baseUrl}/upsert`, payload);
  }

  deleteWeeklySchedule(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.baseUrl}/${id}`);
  }

  copyPreviousWeek(payload: {
    targetWeekStart: string;
    branchId?: string | null;
  }): Observable<{ copiedCount: number }> {
    return this.http.post<{ copiedCount: number }>(`${this.baseUrl}/copy-previous-week`, payload);
  }

  getAttendances(date: string, branchId?: string | null): Observable<AttendanceItem[]> {
    let params = new HttpParams().set('date', date);
    if (branchId) {
      params = params.set('branchId', branchId);
    }
    return this.http.get<AttendanceItem[]>(`${this.baseUrl}/attendances`, { params });
  }

  checkIn(payload: { employeeId: string; workDate: string }): Observable<AttendanceItem> {
    return this.http.post<AttendanceItem>(`${this.baseUrl}/attendances/check-in`, payload);
  }

  checkOut(payload: { employeeId: string; workDate: string }): Observable<AttendanceItem> {
    return this.http.post<AttendanceItem>(`${this.baseUrl}/attendances/check-out`, payload);
  }

  upsertAttendance(payload: {
    employeeId: string;
    workDate: string;
    checkInTime?: string | null;
    checkOutTime?: string | null;
  }): Observable<AttendanceItem> {
    return this.http.post<AttendanceItem>(`${this.baseUrl}/attendances/upsert`, payload);
  }

  getMonthlyPayroll(
    year: number,
    month: number,
    branchId?: string | null
  ): Observable<PayrollItemView[]> {
    let params = new HttpParams().set('year', year).set('month', month);
    if (branchId) {
      params = params.set('branchId', branchId);
    }
    return this.http.get<PayrollItemView[]>(`${this.baseUrl}/monthly-payroll`, { params });
  }

  savePayrollAdjustment(payload: {
    employeeId: string;
    year: number;
    month: number;
    allowance: number;
    bonus: number;
    manualDeduction: number;
    status: number;
  }): Observable<boolean> {
    return this.http.post<boolean>(`${this.baseUrl}/monthly-payroll/save`, payload);
  }

  getMonthlyPayrollDetail(
    employeeId: string,
    year: number,
    month: number
  ): Observable<MonthlyPayrollDetail> {
    const params = new HttpParams().set('year', year).set('month', month);
    return this.http.get<MonthlyPayrollDetail>(`${this.baseUrl}/monthly-payroll/${employeeId}`, {
      params
    });
  }
}
