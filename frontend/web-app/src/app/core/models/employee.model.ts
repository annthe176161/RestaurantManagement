// Mô hình dữ liệu miền Nhân sự, Lịch làm việc, Chấm công và Bảng lương

export interface EmployeeItem {
  id: string;
  branchId?: string;
  employeeCode: string;
  fullName: string;
  position: number;
  positionLabel: string;
  baseSalary: number;
  hourlyRate: number;
  isMonthlySalary: boolean;
  monthlyPaidOffDays: number;
  isActive: boolean;
}

export interface MonthlyPayrollItem {
  employeeId: string;
  employeeCode: string;
  fullName: string;
  position: number;
  positionLabel: string;
  isMonthlySalary: boolean;
  baseSalary: number;
  hourlyRate: number;
  totalWorkedHours: number;
  offDays: number;
  allowedOffDays: number;
  excessOffDays: number;
  deductionAmount: number;
  netSalary: number;
}

export interface PayrollItemView extends MonthlyPayrollItem {
  allowance: number;
  bonus: number;
  manualDeduction: number;
  status: number;
}

export interface MonthlyPayrollDetailDay {
  workDate: string;
  dayOfWeekLabel: string;
  scheduledShift: string;
  checkInTime?: string;
  checkOutTime?: string;
  workedHours: number;
  offDayCount: number;
  note?: string;
}

export interface MonthlyPayrollDetail extends MonthlyPayrollItem {
  year: number;
  month: number;
  days: MonthlyPayrollDetailDay[];
}

export interface ShiftTemplateItem {
  id: string;
  name: string;
  startTime: string;
  endTime: string;
  isDayOff: boolean;
}

export interface WeeklyScheduleItem {
  id: string;
  employeeId: string;
  employeeName: string;
  employeeCode: string;
  positionLabel: string;
  shiftTemplateId: string;
  shiftName: string;
  workDate: string;
  startTime: string;
  endTime: string;
  isDayOff: boolean;
  status: number;
  note?: string;
}

export interface WeekDayColumn {
  dateStr: string;
  dayLabel: string;
  shortDate: string;
  isToday: boolean;
}

export interface AttendanceItem {
  id?: string;
  employeeId: string;
  employeeCode: string;
  fullName: string;
  positionLabel: string;
  isMonthlySalary: boolean;
  workDate: string;
  scheduledStart?: string;
  scheduledEnd?: string;
  isScheduledOff: boolean;
  checkInTime?: string;
  checkOutTime?: string;
  workedHours: number;
  lateMinutes: number;
  earlyLeaveMinutes: number;
  overtimeMinutes: number;
  statusLabel: string;
}
