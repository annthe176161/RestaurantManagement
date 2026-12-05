using RestaurantManagement.EmployeeService.Common;
using RestaurantManagement.EmployeeService.Entities;
using RestaurantManagement.Shared.Contracts.Enums;
using RestaurantManagement.Shared.Contracts.Responses;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace RestaurantManagement.EmployeeService.Attendances;

/// <summary>
/// Xử lý nghiệp vụ chấm công vào/ra hàng ngày cho nhân viên.
/// </summary>
public class AttendanceAppService : ApplicationService, IAttendanceAppService
{
    private readonly IRepository<Employee, Guid> _employeeRepo;
    private readonly IRepository<WeeklySchedule, Guid> _scheduleRepo;
    private readonly IRepository<Attendance, Guid> _attendanceRepo;

    public AttendanceAppService(
        IRepository<Employee, Guid> employeeRepo,
        IRepository<WeeklySchedule, Guid> scheduleRepo,
        IRepository<Attendance, Guid> attendanceRepo)
    {
        _employeeRepo = employeeRepo;
        _scheduleRepo = scheduleRepo;
        _attendanceRepo = attendanceRepo;
    }

    // Lấy danh sách chấm công theo ngày (lọc theo cơ sở nếu có)
    public async Task<List<AttendanceItemDto>> GetListAsync(string? date, Guid? branchId = null)
    {
        try
        {
            var workDate = DateTime.TryParse(date, out var parsed) ? parsed.Date : DateTime.Today;
            var employees = (await _employeeRepo.GetListAsync(e =>
                e.IsActive && (!branchId.HasValue || e.BranchId == branchId.Value)))
                .OrderBy(e => e.Position)
                .ThenBy(e => e.EmployeeCode)
                .ToList();

            var schedules = (await _scheduleRepo.GetListAsync(s => s.WorkDate == workDate))
                .ToDictionary(s => s.EmployeeId);
            var attendances = (await _attendanceRepo.GetListAsync(a => a.WorkDate == workDate))
                .ToDictionary(a => a.EmployeeId);

            var result = new List<AttendanceItemDto>();
            for (var i = 0; i < employees.Count; i++)
            {
                var emp = employees[i];
                schedules.TryGetValue(emp.Id, out var sch);
                attendances.TryGetValue(emp.Id, out var att);
                result.Add(MapAttendance(emp, workDate, sch, att));
            }

            return result;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00034", $"Không tải được dữ liệu chấm công: {ex.Message}");
        }
    }

    // Ghi nhận check-in theo ngày (làm tròn giờ chẵn/rưỡi)
    public async Task<AttendanceItemDto> CheckInAsync(AttendanceActionDto input)
    {
        try
        {
            var emp = await _employeeRepo.FindAsync(input.EmployeeId)
                ?? throw new AppBusinessException("EmployeeService:00035", "Không tìm thấy nhân viên.");

            var workDate = DateTime.TryParse(input.WorkDate, out var parsed) ? parsed.Date : DateTime.Today;
            var now = workDate.Add(EmployeeDomainHelper.RoundToHalfHour(DateTime.Now.TimeOfDay));
            var sch = await _scheduleRepo.FindAsync(s => s.EmployeeId == emp.Id && s.WorkDate == workDate);
            var att = await _attendanceRepo.FindAsync(a => a.EmployeeId == emp.Id && a.WorkDate == workDate);

            if (att == null)
            {
                att = CreateAttendanceEntity(emp, sch, workDate, now, null);
                att.LateMinutes = CalculateLateMinutes(sch, now);
                await _attendanceRepo.InsertAsync(att, autoSave: true);
            }
            else
            {
                att.CheckInTime ??= now;
                att.LateMinutes = CalculateLateMinutes(sch, att.CheckInTime.Value);
                await _attendanceRepo.UpdateAsync(att, autoSave: true);
            }

            return MapAttendance(emp, workDate, sch, att);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00036", $"Không thể check-in: {ex.Message}");
        }
    }

    // Ghi nhận check-out theo ngày (làm tròn giờ chẵn/rưỡi)
    public async Task<AttendanceItemDto> CheckOutAsync(AttendanceActionDto input)
    {
        try
        {
            var emp = await _employeeRepo.FindAsync(input.EmployeeId)
                ?? throw new AppBusinessException("EmployeeService:00037", "Không tìm thấy nhân viên.");

            var workDate = DateTime.TryParse(input.WorkDate, out var parsed) ? parsed.Date : DateTime.Today;
            var att = await _attendanceRepo.FindAsync(a => a.EmployeeId == emp.Id && a.WorkDate == workDate);
            if (att == null || !att.CheckInTime.HasValue)
            {
                throw new AppBusinessException("EmployeeService:00038", "Nhân viên chưa check-in hôm nay.");
            }

            var sch = await _scheduleRepo.FindAsync(s => s.EmployeeId == emp.Id && s.WorkDate == workDate);
            var now = workDate.Add(EmployeeDomainHelper.RoundToHalfHour(DateTime.Now.TimeOfDay));
            att.CheckOutTime = now < att.CheckInTime.Value ? att.CheckInTime.Value : now;
            UpdateAttendanceMetrics(att, sch);
            await _attendanceRepo.UpdateAsync(att, autoSave: true);

            return MapAttendance(emp, workDate, sch, att);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00039", $"Không thể check-out: {ex.Message}");
        }
    }

    // Chỉnh sửa giờ chấm công thủ công
    public async Task<AttendanceItemDto> UpsertAsync(UpsertAttendanceDto input)
    {
        try
        {
            var emp = await _employeeRepo.FindAsync(input.EmployeeId)
                ?? throw new AppBusinessException("EmployeeService:00040", "Không tìm thấy nhân viên.");

            var workDate = DateTime.TryParse(input.WorkDate, out var parsed) ? parsed.Date : DateTime.Today;
            DateTime? checkIn = TimeSpan.TryParse(input.CheckInTime, out var inTs) ? workDate.Add(inTs) : null;
            DateTime? checkOut = TimeSpan.TryParse(input.CheckOutTime, out var outTs) ? workDate.Add(outTs) : null;

            if (checkIn.HasValue && checkOut.HasValue && checkOut.Value < checkIn.Value)
            {
                throw new AppBusinessException("EmployeeService:00041", "Giờ ra phải sau giờ vào.");
            }

            var sch = await _scheduleRepo.FindAsync(s => s.EmployeeId == emp.Id && s.WorkDate == workDate);
            var att = await _attendanceRepo.FindAsync(a => a.EmployeeId == emp.Id && a.WorkDate == workDate);

            if (att == null)
            {
                att = CreateAttendanceEntity(emp, sch, workDate, checkIn, checkOut);
                UpdateAttendanceMetrics(att, sch);
                await _attendanceRepo.InsertAsync(att, autoSave: true);
            }
            else
            {
                att.CheckInTime = checkIn;
                att.CheckOutTime = checkOut;
                UpdateAttendanceMetrics(att, sch);
                await _attendanceRepo.UpdateAsync(att, autoSave: true);
            }

            return MapAttendance(emp, workDate, sch, att);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00042", $"Không thể cập nhật chấm công: {ex.Message}");
        }
    }

    private Attendance CreateAttendanceEntity(
        Employee emp,
        WeeklySchedule? sch,
        DateTime workDate,
        DateTime? checkIn,
        DateTime? checkOut)
    {
        var att = (Attendance)Activator.CreateInstance(typeof(Attendance), nonPublic: true)!;
        typeof(Attendance).GetProperty(nameof(Attendance.Id))!.SetValue(att, GuidGenerator.Create());
        att.EmployeeId = emp.Id;
        att.BranchId = emp.BranchId;
        att.ScheduleId = sch?.Id;
        att.WorkDate = workDate;
        att.CheckInMethod = CheckInMethod.Manual;
        att.CheckInTime = checkIn;
        att.CheckOutTime = checkOut;
        return att;
    }

    private static int CalculateLateMinutes(WeeklySchedule? sch, DateTime checkIn)
    {
        if (sch == null || sch.Status == ScheduleStatus.Cancelled || sch.StartTime == TimeSpan.Zero)
        {
            return 0;
        }

        var diff = (int)Math.Floor((checkIn.TimeOfDay - sch.StartTime).TotalMinutes);
        return Math.Max(0, diff);
    }

    private static void UpdateAttendanceMetrics(Attendance att, WeeklySchedule? sch)
    {
        att.LateMinutes = att.CheckInTime.HasValue ? CalculateLateMinutes(sch, att.CheckInTime.Value) : 0;

        if (att.CheckInTime.HasValue && att.CheckOutTime.HasValue && att.CheckOutTime.Value >= att.CheckInTime.Value)
        {
            var rawHours = (decimal)(att.CheckOutTime.Value - att.CheckInTime.Value).TotalHours;
            att.WorkedHours = Math.Round(rawHours * 2m, 0, MidpointRounding.AwayFromZero) / 2m;

            if (sch != null && sch.Status != ScheduleStatus.Cancelled && sch.EndTime > TimeSpan.Zero)
            {
                var outDiff = (int)Math.Round((att.CheckOutTime.Value.TimeOfDay - sch.EndTime).TotalMinutes);
                att.EarlyLeaveMinutes = outDiff < 0 ? Math.Abs(outDiff) : 0;
                att.OvertimeMinutes = outDiff > 0 ? outDiff : 0;
            }
            else
            {
                att.EarlyLeaveMinutes = 0;
                att.OvertimeMinutes = 0;
            }
        }
        else
        {
            att.WorkedHours = 0;
            att.EarlyLeaveMinutes = 0;
            att.OvertimeMinutes = 0;
        }
    }

    private static AttendanceItemDto MapAttendance(
        Employee emp,
        DateTime workDate,
        WeeklySchedule? sch,
        Attendance? att)
    {
        var isOff = sch != null && (sch.Status == ScheduleStatus.Cancelled || (sch.StartTime == TimeSpan.Zero && sch.EndTime == TimeSpan.Zero));
        var status = isOff
            ? "Nghỉ làm"
            : att?.CheckInTime != null && att?.CheckOutTime != null
                ? "Đã hoàn thành"
                : att?.CheckInTime != null
                    ? "Đang làm"
                    : "Chưa chấm công";

        return new AttendanceItemDto
        {
            Id = att?.Id,
            EmployeeId = emp.Id,
            EmployeeCode = emp.EmployeeCode,
            FullName = emp.FullName,
            PositionLabel = EmployeeDomainHelper.GetPositionLabel(emp.Position),
            IsMonthlySalary = EmployeeDomainHelper.IsMonthlyEmployee(emp),
            WorkDate = workDate.ToString("yyyy-MM-dd"),
            ScheduledStart = sch != null && !isOff ? EmployeeDomainHelper.FormatTime(sch.StartTime) : null,
            ScheduledEnd = sch != null && !isOff ? EmployeeDomainHelper.FormatTime(sch.EndTime) : null,
            IsScheduledOff = isOff,
            CheckInTime = att?.CheckInTime?.ToString("HH:mm"),
            CheckOutTime = att?.CheckOutTime?.ToString("HH:mm"),
            WorkedHours = att?.WorkedHours ?? 0m,
            LateMinutes = att?.LateMinutes ?? 0,
            EarlyLeaveMinutes = att?.EarlyLeaveMinutes ?? 0,
            OvertimeMinutes = att?.OvertimeMinutes ?? 0,
            StatusLabel = status
        };
    }
}
