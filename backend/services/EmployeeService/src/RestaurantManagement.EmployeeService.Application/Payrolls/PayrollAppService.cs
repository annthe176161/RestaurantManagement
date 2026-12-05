using RestaurantManagement.EmployeeService.Common;
using RestaurantManagement.EmployeeService.Entities;
using RestaurantManagement.Shared.Contracts.Enums;
using RestaurantManagement.Shared.Contracts.Responses;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace RestaurantManagement.EmployeeService.Payrolls;

/// <summary>
/// Xử lý nghiệp vụ tổng hợp bảng lương tháng, công nợ/phụ cấp và phiếu lương chi tiết.
/// </summary>
public class PayrollAppService : ApplicationService, IPayrollAppService
{
    private readonly IRepository<Employee, Guid> _employeeRepo;
    private readonly IRepository<WeeklySchedule, Guid> _scheduleRepo;
    private readonly IRepository<Attendance, Guid> _attendanceRepo;
    private readonly IRepository<Payroll, Guid> _payrollRepo;

    public PayrollAppService(
        IRepository<Employee, Guid> employeeRepo,
        IRepository<WeeklySchedule, Guid> scheduleRepo,
        IRepository<Attendance, Guid> attendanceRepo,
        IRepository<Payroll, Guid> payrollRepo)
    {
        _employeeRepo = employeeRepo;
        _scheduleRepo = scheduleRepo;
        _attendanceRepo = attendanceRepo;
        _payrollRepo = payrollRepo;
    }

    // Lấy bảng lương tổng hợp theo tháng (lọc theo cơ sở nếu có)
    public async Task<List<MonthlyPayrollItemDto>> GetMonthlyPayrollAsync(int? year, int? month, Guid? branchId = null)
    {
        try
        {
            var targetYear = year is >= 2000 and <= 2100 ? year.Value : DateTime.Today.Year;
            var targetMonth = month is >= 1 and <= 12 ? month.Value : DateTime.Today.Month;
            var monthStart = new DateTime(targetYear, targetMonth, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);
            var standardWorkDays = Math.Max(1, DateTime.DaysInMonth(targetYear, targetMonth) - 4);

            var employees = (await _employeeRepo.GetListAsync(e =>
                e.IsActive && (!branchId.HasValue || e.BranchId == branchId.Value)))
                .OrderBy(e => e.Position)
                .ThenBy(e => e.EmployeeCode)
                .ToList();

            var monthSchedules = await _scheduleRepo.GetListAsync(s => s.WorkDate >= monthStart && s.WorkDate <= monthEnd);
            var monthAttendances = await _attendanceRepo.GetListAsync(a => a.WorkDate >= monthStart && a.WorkDate <= monthEnd);
            var savedPayrolls = (await _payrollRepo.GetListAsync(p => p.Year == targetYear && p.Month == targetMonth))
                .ToDictionary(p => p.EmployeeId);

            var schedulesByEmp = monthSchedules.GroupBy(s => s.EmployeeId).ToDictionary(g => g.Key, g => g.ToList());
            var attendancesByEmp = monthAttendances.GroupBy(a => a.EmployeeId).ToDictionary(g => g.Key, g => g.ToList());

            var result = new List<MonthlyPayrollItemDto>();
            for (var i = 0; i < employees.Count; i++)
            {
                var emp = employees[i];
                schedulesByEmp.TryGetValue(emp.Id, out var empSchedules);
                attendancesByEmp.TryGetValue(emp.Id, out var empAttendances);
                savedPayrolls.TryGetValue(emp.Id, out var saved);

                result.Add(BuildMonthlyItem(emp, empSchedules ?? [], empAttendances ?? [], saved, standardWorkDays));
            }

            return result;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00029", $"Không tải được bảng lương tháng: {ex.Message}");
        }
    }

    // Lưu điều chỉnh phụ cấp, thưởng, công nợ và trạng thái bảng lương
    public async Task SaveAdjustmentAsync(UpsertPayrollAdjustmentDto input)
    {
        try
        {
            var emp = await _employeeRepo.FindAsync(input.EmployeeId)
                ?? throw new AppBusinessException("EmployeeService:00030", "Không tìm thấy nhân viên.");

            var existing = await _payrollRepo.FindAsync(p =>
                p.EmployeeId == emp.Id && p.Year == input.Year && p.Month == input.Month);

            if (existing == null)
            {
                existing = (Payroll)Activator.CreateInstance(typeof(Payroll), nonPublic: true)!;
                typeof(Payroll).GetProperty(nameof(Payroll.Id))!.SetValue(existing, GuidGenerator.Create());
                existing.EmployeeId = emp.Id;
                existing.BranchId = emp.BranchId;
                existing.Year = input.Year;
                existing.Month = input.Month;
                existing.Allowance = Math.Max(0m, input.Allowance);
                existing.Bonus = Math.Max(0m, input.Bonus);
                existing.Deduction = Math.Max(0m, input.ManualDeduction);
                existing.Status = input.Status;
                await _payrollRepo.InsertAsync(existing, autoSave: true);
            }
            else
            {
                existing.Allowance = Math.Max(0m, input.Allowance);
                existing.Bonus = Math.Max(0m, input.Bonus);
                existing.Deduction = Math.Max(0m, input.ManualDeduction);
                existing.Status = input.Status;
                await _payrollRepo.UpdateAsync(existing, autoSave: true);
            }
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00031", $"Không thể lưu điều chỉnh lương: {ex.Message}");
        }
    }

    // Lấy phiếu lương chi tiết từng ngày trong tháng của nhân viên
    public async Task<MonthlyPayrollDetailDto> GetDetailAsync(Guid employeeId, int? year, int? month)
    {
        try
        {
            var emp = await _employeeRepo.FindAsync(employeeId)
                ?? throw new AppBusinessException("EmployeeService:00032", "Không tìm thấy nhân viên.");

            var targetYear = year is >= 2000 and <= 2100 ? year.Value : DateTime.Today.Year;
            var targetMonth = month is >= 1 and <= 12 ? month.Value : DateTime.Today.Month;
            var monthStart = new DateTime(targetYear, targetMonth, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);
            var standardWorkDays = Math.Max(1, DateTime.DaysInMonth(targetYear, targetMonth) - 4);

            var empSchedules = await _scheduleRepo.GetListAsync(s =>
                s.EmployeeId == emp.Id && s.WorkDate >= monthStart && s.WorkDate <= monthEnd);
            var empAttendances = await _attendanceRepo.GetListAsync(a =>
                a.EmployeeId == emp.Id && a.WorkDate >= monthStart && a.WorkDate <= monthEnd);
            var saved = await _payrollRepo.FindAsync(p =>
                p.EmployeeId == emp.Id && p.Year == targetYear && p.Month == targetMonth);

            var summary = BuildMonthlyItem(emp, empSchedules, empAttendances, saved, standardWorkDays);
            var schMap = empSchedules.ToDictionary(s => s.WorkDate.Date);
            var attMap = empAttendances.ToDictionary(a => a.WorkDate.Date);
            var allDates = schMap.Keys.Union(attMap.Keys).OrderBy(d => d).ToList();

            var days = new List<MonthlyPayrollDetailDayDto>();
            for (var i = 0; i < allDates.Count; i++)
            {
                var d = allDates[i];
                schMap.TryGetValue(d, out var sch);
                attMap.TryGetValue(d, out var att);

                var isFullOff = sch != null && (sch.Status == ScheduleStatus.Cancelled ||
                                                (sch.StartTime == TimeSpan.Zero && sch.EndTime == TimeSpan.Zero));
                var isHalfOff = sch != null && !isFullOff && EmployeeDomainHelper.IsHalfDayOffNote(sch.Note);

                days.Add(new MonthlyPayrollDetailDayDto
                {
                    WorkDate = d.ToString("yyyy-MM-dd"),
                    DayOfWeekLabel = EmployeeDomainHelper.GetDayOfWeekLabel(d.DayOfWeek),
                    ScheduledShift = sch == null
                        ? "—"
                        : isFullOff
                            ? "Nghỉ làm"
                            : $"{EmployeeDomainHelper.FormatTime(sch.StartTime)} – {EmployeeDomainHelper.FormatTime(sch.EndTime)}",
                    CheckInTime = att?.CheckInTime?.ToString("HH:mm"),
                    CheckOutTime = att?.CheckOutTime?.ToString("HH:mm"),
                    WorkedHours = att?.WorkedHours ?? 0m,
                    OffDayCount = isFullOff ? 1m : isHalfOff ? 0.5m : 0m,
                    Note = sch?.Note
                });
            }

            return new MonthlyPayrollDetailDto
            {
                EmployeeId = summary.EmployeeId,
                EmployeeCode = summary.EmployeeCode,
                FullName = summary.FullName,
                Position = summary.Position,
                PositionLabel = summary.PositionLabel,
                IsMonthlySalary = summary.IsMonthlySalary,
                BaseSalary = summary.BaseSalary,
                HourlyRate = summary.HourlyRate,
                TotalWorkedHours = summary.TotalWorkedHours,
                OffDays = summary.OffDays,
                AllowedOffDays = summary.AllowedOffDays,
                ExcessOffDays = summary.ExcessOffDays,
                DeductionAmount = summary.DeductionAmount,
                Allowance = summary.Allowance,
                Bonus = summary.Bonus,
                ManualDeduction = summary.ManualDeduction,
                Status = summary.Status,
                NetSalary = summary.NetSalary,
                Year = targetYear,
                Month = targetMonth,
                Days = days
            };
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00033", $"Không tải được chi tiết phiếu lương: {ex.Message}");
        }
    }

    private static MonthlyPayrollItemDto BuildMonthlyItem(
        Employee emp,
        List<WeeklySchedule> empSchedules,
        List<Attendance> empAttendances,
        Payroll? saved,
        int standardWorkDays)
    {
        decimal offDays = 0m;
        for (var j = 0; j < empSchedules.Count; j++)
        {
            var s = empSchedules[j];
            var isFullOff = s.Status == ScheduleStatus.Cancelled ||
                            (s.StartTime == TimeSpan.Zero && s.EndTime == TimeSpan.Zero);

            if (isFullOff)
            {
                offDays += 1m;
                continue;
            }

            if (EmployeeDomainHelper.IsHalfDayOffNote(s.Note))
            {
                offDays += 0.5m;
            }
        }

        var totalWorkedHours = Math.Round(empAttendances.Sum(a => a.WorkedHours), 2, MidpointRounding.AwayFromZero);
        var isMonthly = EmployeeDomainHelper.IsMonthlyEmployee(emp);
        var allowedOffDays = isMonthly ? 4 : 0;
        var excessOffDays = isMonthly ? Math.Max(0m, offDays - allowedOffDays) : 0m;
        var deductionAmount = isMonthly
            ? Math.Round(excessOffDays * (emp.BaseSalary / standardWorkDays), 0, MidpointRounding.AwayFromZero)
            : 0m;
        var baseAmount = isMonthly
            ? Math.Max(0m, emp.BaseSalary - deductionAmount)
            : Math.Round(totalWorkedHours * emp.HourlyRate, 0, MidpointRounding.AwayFromZero);

        var allowance = saved?.Allowance ?? 0m;
        var bonus = saved?.Bonus ?? 0m;
        var manualDeduction = saved?.Deduction ?? 0m;

        return new MonthlyPayrollItemDto
        {
            EmployeeId = emp.Id,
            EmployeeCode = emp.EmployeeCode,
            FullName = emp.FullName,
            Position = emp.Position,
            PositionLabel = EmployeeDomainHelper.GetPositionLabel(emp.Position),
            IsMonthlySalary = isMonthly,
            BaseSalary = emp.BaseSalary,
            HourlyRate = emp.HourlyRate,
            TotalWorkedHours = totalWorkedHours,
            OffDays = offDays,
            AllowedOffDays = allowedOffDays,
            ExcessOffDays = excessOffDays,
            DeductionAmount = deductionAmount,
            Allowance = allowance,
            Bonus = bonus,
            ManualDeduction = manualDeduction,
            Status = saved?.Status ?? PayrollStatus.Draft,
            NetSalary = Math.Max(0m, baseAmount + allowance + bonus - manualDeduction)
        };
    }
}
