using RestaurantManagement.EmployeeService.Common;
using RestaurantManagement.EmployeeService.Entities;
using RestaurantManagement.Shared.Contracts.Enums;
using RestaurantManagement.Shared.Contracts.Responses;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace RestaurantManagement.EmployeeService.Schedules;

/// <summary>
/// Xử lý nghiệp vụ mẫu ca làm và xếp lịch làm việc theo tuần.
/// </summary>
public class ScheduleAppService : ApplicationService, IScheduleAppService
{
    private readonly IRepository<Employee, Guid> _employeeRepo;
    private readonly IRepository<ShiftTemplate, Guid> _shiftTemplateRepo;
    private readonly IRepository<WeeklySchedule, Guid> _scheduleRepo;

    public ScheduleAppService(
        IRepository<Employee, Guid> employeeRepo,
        IRepository<ShiftTemplate, Guid> shiftTemplateRepo,
        IRepository<WeeklySchedule, Guid> scheduleRepo)
    {
        _employeeRepo = employeeRepo;
        _shiftTemplateRepo = shiftTemplateRepo;
        _scheduleRepo = scheduleRepo;
    }

    // Lấy danh sách mẫu ca làm việc
    public async Task<List<ShiftTemplateDto>> GetShiftTemplatesAsync()
    {
        try
        {
            var templates = (await _shiftTemplateRepo.GetListAsync())
                .OrderBy(t => t.StartTime == TimeSpan.Zero ? 1 : 0)
                .ThenBy(t => t.StartTime)
                .ToList();

            var result = new List<ShiftTemplateDto>();
            for (var i = 0; i < templates.Count; i++)
            {
                var t = templates[i];
                result.Add(new ShiftTemplateDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    StartTime = EmployeeDomainHelper.FormatTime(t.StartTime),
                    EndTime = EmployeeDomainHelper.FormatTime(t.EndTime),
                    IsDayOff = t.StartTime == TimeSpan.Zero && t.EndTime == TimeSpan.Zero
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00013", $"Không tải được mẫu ca làm: {ex.Message}");
        }
    }

    // Cập nhật khung giờ mặc định cho mẫu ca làm việc
    public async Task<ShiftTemplateDto> UpdateShiftTemplateAsync(Guid id, UpdateShiftTemplateDto input)
    {
        try
        {
            var entity = await _shiftTemplateRepo.FindAsync(id)
                ?? throw new AppBusinessException("EmployeeService:00014", "Không tìm thấy mẫu ca làm.");

            if (!TimeSpan.TryParse(input.StartTime, out var startTime) ||
                !TimeSpan.TryParse(input.EndTime, out var endTime))
            {
                throw new AppBusinessException("EmployeeService:00015", "Khung giờ không hợp lệ.");
            }

            if (endTime <= startTime)
            {
                throw new AppBusinessException("EmployeeService:00016", "Giờ kết thúc phải sau giờ bắt đầu.");
            }

            if (!string.IsNullOrWhiteSpace(input.Name))
            {
                entity.Name = input.Name.Trim();
            }

            entity.StartTime = startTime;
            entity.EndTime = endTime;
            await _shiftTemplateRepo.UpdateAsync(entity, autoSave: true);

            return new ShiftTemplateDto
            {
                Id = entity.Id,
                Name = entity.Name,
                StartTime = EmployeeDomainHelper.FormatTime(entity.StartTime),
                EndTime = EmployeeDomainHelper.FormatTime(entity.EndTime),
                IsDayOff = false
            };
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00017", $"Không thể cập nhật mẫu ca: {ex.Message}");
        }
    }

    // Lấy lịch làm việc theo tuần (lọc theo cơ sở nếu có)
    public async Task<List<WeeklyScheduleItemDto>> GetWeeklyAsync(string? weekStart, Guid? branchId = null)
    {
        try
        {
            var monday = EmployeeDomainHelper.ParseMonday(weekStart);
            var sunday = monday.AddDays(6);

            var employees = (await _employeeRepo.GetListAsync()).ToDictionary(e => e.Id);
            var templates = (await _shiftTemplateRepo.GetListAsync()).ToDictionary(t => t.Id);
            var schedules = (await _scheduleRepo.GetListAsync(s =>
                s.WorkDate >= monday &&
                s.WorkDate <= sunday &&
                (!branchId.HasValue || s.BranchId == branchId.Value)))
                .OrderBy(s => s.WorkDate)
                .ThenBy(s => s.StartTime)
                .ToList();

            var result = new List<WeeklyScheduleItemDto>();
            for (var i = 0; i < schedules.Count; i++)
            {
                var s = schedules[i];
                employees.TryGetValue(s.EmployeeId, out var emp);
                templates.TryGetValue(s.ShiftTemplateId, out var tpl);
                var isOff = s.Status == ScheduleStatus.Cancelled ||
                            (s.StartTime == TimeSpan.Zero && s.EndTime == TimeSpan.Zero);

                result.Add(new WeeklyScheduleItemDto
                {
                    Id = s.Id,
                    EmployeeId = s.EmployeeId,
                    EmployeeName = emp?.FullName ?? "Nhân viên",
                    EmployeeCode = emp?.EmployeeCode ?? string.Empty,
                    PositionLabel = emp != null ? EmployeeDomainHelper.GetPositionLabel(emp.Position) : string.Empty,
                    ShiftTemplateId = s.ShiftTemplateId,
                    ShiftName = isOff ? "Ngày nghỉ" : (tpl?.Name ?? "Ca tùy chỉnh"),
                    WorkDate = s.WorkDate.ToString("yyyy-MM-dd"),
                    StartTime = EmployeeDomainHelper.FormatTime(s.StartTime),
                    EndTime = EmployeeDomainHelper.FormatTime(s.EndTime),
                    IsDayOff = isOff,
                    Status = s.Status,
                    Note = s.Note
                });
            }

            return result;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00018", $"Không tải được lịch làm việc tuần: {ex.Message}");
        }
    }

    // Tạo mới hoặc cập nhật ca làm việc của nhân viên
    public async Task<WeeklyScheduleItemDto> UpsertAsync(UpsertWeeklyScheduleDto input)
    {
        try
        {
            if (!DateTime.TryParse(input.WorkDate, out var parsedDate))
            {
                throw new AppBusinessException("EmployeeService:00019", "Ngày làm việc không hợp lệ.");
            }

            var workDate = parsedDate.Date;
            var emp = await _employeeRepo.FindAsync(input.EmployeeId)
                ?? throw new AppBusinessException("EmployeeService:00020", "Không tìm thấy nhân viên.");

            var templates = await _shiftTemplateRepo.GetListAsync();
            var template = ResolveTemplate(templates, input)
                ?? throw new AppBusinessException("EmployeeService:00021", "Chưa có mẫu ca làm việc.");

            var startTime = input.IsDayOff
                ? TimeSpan.Zero
                : TimeSpan.TryParse(input.StartTime, out var st) ? st : template.StartTime;
            var endTime = input.IsDayOff
                ? TimeSpan.Zero
                : TimeSpan.TryParse(input.EndTime, out var et) ? et : template.EndTime;

            if (!input.IsDayOff)
            {
                ValidateShiftWindow(startTime, endTime);
            }

            var status = input.IsDayOff ? ScheduleStatus.Cancelled : ScheduleStatus.Scheduled;
            var existing = await _scheduleRepo.FindAsync(s => s.EmployeeId == emp.Id && s.WorkDate == workDate);

            if (existing != null)
            {
                existing.ShiftTemplateId = template.Id;
                existing.StartTime = startTime;
                existing.EndTime = endTime;
                existing.Status = status;
                existing.Note = input.Note?.Trim();
                await _scheduleRepo.UpdateAsync(existing, autoSave: true);
            }
            else
            {
                existing = WeeklyScheduleFactory.Create(
                    GuidGenerator.Create(),
                    emp.BranchId,
                    emp.Id,
                    template.Id,
                    workDate,
                    startTime,
                    endTime,
                    status,
                    input.Note?.Trim());
                await _scheduleRepo.InsertAsync(existing, autoSave: true);
            }

            return new WeeklyScheduleItemDto
            {
                Id = existing.Id,
                EmployeeId = emp.Id,
                EmployeeName = emp.FullName,
                EmployeeCode = emp.EmployeeCode,
                PositionLabel = EmployeeDomainHelper.GetPositionLabel(emp.Position),
                ShiftTemplateId = template.Id,
                ShiftName = input.IsDayOff ? "Ngày nghỉ" : template.Name,
                WorkDate = workDate.ToString("yyyy-MM-dd"),
                StartTime = EmployeeDomainHelper.FormatTime(startTime),
                EndTime = EmployeeDomainHelper.FormatTime(endTime),
                IsDayOff = input.IsDayOff,
                Status = existing.Status,
                Note = existing.Note
            };
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00024", $"Không thể lưu lịch làm việc: {ex.Message}");
        }
    }

    // Xóa một ca làm việc đã xếp
    public async Task DeleteAsync(Guid id)
    {
        try
        {
            var existing = await _scheduleRepo.FindAsync(id)
                ?? throw new AppBusinessException("EmployeeService:00025", "Không tìm thấy lịch làm việc.");

            await _scheduleRepo.DeleteAsync(existing, autoSave: true);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00026", $"Không thể xóa ca làm: {ex.Message}");
        }
    }

    // Sao chép lịch làm việc từ tuần trước sang tuần đích
    public async Task<int> CopyPreviousWeekAsync(CopyPreviousWeekDto input)
    {
        try
        {
            var targetMonday = EmployeeDomainHelper.ParseMonday(input.TargetWeekStart);
            var prevMonday = targetMonday.AddDays(-7);
            var prevSunday = prevMonday.AddDays(6);

            var prevSchedules = await _scheduleRepo.GetListAsync(s => s.WorkDate >= prevMonday && s.WorkDate <= prevSunday);
            if (prevSchedules.Count == 0)
            {
                throw new AppBusinessException("EmployeeService:00027", "Tuần trước chưa có lịch làm để sao chép.");
            }

            var targetSunday = targetMonday.AddDays(6);
            var existingTarget = await _scheduleRepo.GetListAsync(s => s.WorkDate >= targetMonday && s.WorkDate <= targetSunday);
            var existingKeys = existingTarget.Select(s => (s.EmployeeId, s.WorkDate)).ToHashSet();

            var toInsert = new List<WeeklySchedule>();
            for (var i = 0; i < prevSchedules.Count; i++)
            {
                var prev = prevSchedules[i];
                var newDate = prev.WorkDate.AddDays(7);
                if (existingKeys.Contains((prev.EmployeeId, newDate)))
                {
                    continue;
                }

                toInsert.Add(WeeklyScheduleFactory.Create(
                    GuidGenerator.Create(),
                    prev.BranchId,
                    prev.EmployeeId,
                    prev.ShiftTemplateId,
                    newDate,
                    prev.StartTime,
                    prev.EndTime,
                    prev.Status,
                    prev.Note));
            }

            if (toInsert.Count > 0)
            {
                await _scheduleRepo.InsertManyAsync(toInsert, autoSave: true);
            }

            return toInsert.Count;
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("EmployeeService:00028", $"Không sao chép được lịch tuần trước: {ex.Message}");
        }
    }

    private static ShiftTemplate? ResolveTemplate(List<ShiftTemplate> templates, UpsertWeeklyScheduleDto input)
    {
        if (input.IsDayOff)
        {
            return templates.FirstOrDefault(t => t.StartTime == TimeSpan.Zero && t.EndTime == TimeSpan.Zero)
                   ?? templates.FirstOrDefault();
        }

        if (input.ShiftTemplateId.HasValue)
        {
            return templates.FirstOrDefault(t => t.Id == input.ShiftTemplateId.Value);
        }

        return templates.FirstOrDefault();
    }

    private static void ValidateShiftWindow(TimeSpan startTime, TimeSpan endTime)
    {
        var minTime = new TimeSpan(6, 0, 0);
        var maxTime = new TimeSpan(23, 30, 0);
        if (startTime < minTime || endTime > maxTime)
        {
            throw new AppBusinessException("EmployeeService:00022", "Khung giờ làm việc phải nằm trong khoảng 06:00 – 23:30.");
        }
        if (endTime <= startTime)
        {
            throw new AppBusinessException("EmployeeService:00023", "Giờ kết thúc phải sau giờ bắt đầu.");
        }
    }
}
