using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.EmployeeService.Entities;
using RestaurantManagement.EmployeeService.Schedules;
using RestaurantManagement.Shared.Contracts.Enums;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Domain.Repositories;

namespace RestaurantManagement.EmployeeService.Controllers;

[Route("api/schedules")]
[ApiController]
public class ScheduleController : AbpControllerBase
{
    private static readonly Guid DefaultBranchId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    private readonly IRepository<Employee, Guid> _employeeRepo;
    private readonly IRepository<ShiftTemplate, Guid> _shiftTemplateRepo;
    private readonly IRepository<WeeklySchedule, Guid> _scheduleRepo;

    public ScheduleController(
        IRepository<Employee, Guid> employeeRepo,
        IRepository<ShiftTemplate, Guid> shiftTemplateRepo,
        IRepository<WeeklySchedule, Guid> scheduleRepo)
    {
        _employeeRepo = employeeRepo;
        _shiftTemplateRepo = shiftTemplateRepo;
        _scheduleRepo = scheduleRepo;
    }

    [HttpGet("employees")]
    public async Task<ActionResult<List<EmployeeDto>>> GetEmployeesAsync()
    {
        var employees = await _employeeRepo.GetListAsync(e =>
            e.IsActive &&
            (e.Position == StaffPosition.FrontStaff || e.Position == StaffPosition.KitchenStaff));
        return Ok(employees
            .OrderBy(e => e.Position)
            .ThenBy(e => e.EmployeeCode)
            .Select(MapEmployee)
            .ToList());
    }

    [HttpPost("employees")]
    public async Task<ActionResult<EmployeeDto>> CreateEmployeeAsync([FromBody] CreateEmployeeDto input)
    {
        if (string.IsNullOrWhiteSpace(input.FullName) || string.IsNullOrWhiteSpace(input.EmployeeCode))
        {
            return BadRequest(new { message = "Vui lòng nhập mã nhân viên và họ tên." });
        }

        var code = input.EmployeeCode.Trim().ToUpperInvariant();
        if (await _employeeRepo.AnyAsync(e => e.EmployeeCode == code))
        {
            return BadRequest(new { message = $"Mã nhân viên {code} đã tồn tại." });
        }

        var entity = new Employee(
            GuidGenerator.Create(),
            Guid.NewGuid(),
            DefaultBranchId,
            code,
            input.FullName.Trim(),
            input.Position)
        {
            ContractType = input.ContractType,
            HireDate = DateTime.Today,
            IsActive = true
        };

        await _employeeRepo.InsertAsync(entity, autoSave: true);
        return Ok(MapEmployee(entity));
    }

    [HttpGet("shift-templates")]
    public async Task<ActionResult<List<ShiftTemplateDto>>> GetShiftTemplatesAsync()
    {
        var templates = await _shiftTemplateRepo.GetListAsync();
        return Ok(templates
            .OrderBy(t => t.StartTime == TimeSpan.Zero ? 1 : 0)
            .ThenBy(t => t.StartTime)
            .Select(t => new ShiftTemplateDto
            {
                Id = t.Id,
                Name = t.Name,
                StartTime = FormatTime(t.StartTime),
                EndTime = FormatTime(t.EndTime),
                IsDayOff = t.StartTime == TimeSpan.Zero && t.EndTime == TimeSpan.Zero
            })
            .ToList());
    }

    [HttpGet("weekly")]
    public async Task<ActionResult<List<WeeklyScheduleItemDto>>> GetWeeklyAsync([FromQuery] string? weekStart)
    {
        var monday = ParseMonday(weekStart);
        var sunday = monday.AddDays(6);

        var employees = (await _employeeRepo.GetListAsync()).ToDictionary(e => e.Id);
        var templates = (await _shiftTemplateRepo.GetListAsync()).ToDictionary(t => t.Id);
        var schedules = await _scheduleRepo.GetListAsync(s => s.WorkDate >= monday && s.WorkDate <= sunday);

        var result = schedules
            .OrderBy(s => s.WorkDate)
            .ThenBy(s => s.StartTime)
            .Select(s =>
            {
                employees.TryGetValue(s.EmployeeId, out var emp);
                templates.TryGetValue(s.ShiftTemplateId, out var tpl);
                var isOff = s.Status == ScheduleStatus.Cancelled ||
                            (s.StartTime == TimeSpan.Zero && s.EndTime == TimeSpan.Zero);

                return new WeeklyScheduleItemDto
                {
                    Id = s.Id,
                    EmployeeId = s.EmployeeId,
                    EmployeeName = emp?.FullName ?? "Nhân viên",
                    EmployeeCode = emp?.EmployeeCode ?? string.Empty,
                    PositionLabel = emp != null ? GetPositionLabel(emp.Position) : string.Empty,
                    ShiftTemplateId = s.ShiftTemplateId,
                    ShiftName = isOff ? "Ngày nghỉ" : (tpl?.Name ?? "Ca tùy chỉnh"),
                    WorkDate = s.WorkDate.ToString("yyyy-MM-dd"),
                    StartTime = FormatTime(s.StartTime),
                    EndTime = FormatTime(s.EndTime),
                    IsDayOff = isOff,
                    Status = s.Status,
                    Note = s.Note
                };
            })
            .ToList();

        return Ok(result);
    }

    [HttpPost("upsert")]
    public async Task<ActionResult<WeeklyScheduleItemDto>> UpsertAsync([FromBody] UpsertWeeklyScheduleDto input)
    {
        if (!DateTime.TryParse(input.WorkDate, out var parsedDate))
        {
            return BadRequest(new { message = "Ngày làm việc không hợp lệ." });
        }

        var workDate = parsedDate.Date;
        var emp = await _employeeRepo.FindAsync(input.EmployeeId);
        if (emp == null)
        {
            return NotFound(new { message = "Không tìm thấy nhân viên." });
        }

        var templates = await _shiftTemplateRepo.GetListAsync();
        ShiftTemplate? template;

        if (input.IsDayOff)
        {
            template = templates.FirstOrDefault(t => t.StartTime == TimeSpan.Zero && t.EndTime == TimeSpan.Zero)
                       ?? templates.First();
        }
        else if (input.ShiftTemplateId.HasValue)
        {
            template = templates.FirstOrDefault(t => t.Id == input.ShiftTemplateId.Value);
        }
        else
        {
            template = templates.FirstOrDefault();
        }

        if (template == null)
        {
            return BadRequest(new { message = "Chưa có mẫu ca làm việc." });
        }

        var startTime = input.IsDayOff
            ? TimeSpan.Zero
            : TimeSpan.TryParse(input.StartTime, out var st) ? st : template.StartTime;
        var endTime = input.IsDayOff
            ? TimeSpan.Zero
            : TimeSpan.TryParse(input.EndTime, out var et) ? et : template.EndTime;

        if (!input.IsDayOff && endTime <= startTime)
        {
            return BadRequest(new { message = "Giờ kết thúc phải sau giờ bắt đầu." });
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

        return Ok(new WeeklyScheduleItemDto
        {
            Id = existing.Id,
            EmployeeId = emp.Id,
            EmployeeName = emp.FullName,
            EmployeeCode = emp.EmployeeCode,
            PositionLabel = GetPositionLabel(emp.Position),
            ShiftTemplateId = template.Id,
            ShiftName = input.IsDayOff ? "Ngày nghỉ" : template.Name,
            WorkDate = workDate.ToString("yyyy-MM-dd"),
            StartTime = FormatTime(startTime),
            EndTime = FormatTime(endTime),
            IsDayOff = input.IsDayOff,
            Status = existing.Status,
            Note = existing.Note
        });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id)
    {
        var existing = await _scheduleRepo.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        await _scheduleRepo.DeleteAsync(existing, autoSave: true);
        return NoContent();
    }

    [HttpPost("copy-previous-week")]
    public async Task<IActionResult> CopyPreviousWeekAsync([FromBody] CopyPreviousWeekDto input)
    {
        var targetMonday = ParseMonday(input.TargetWeekStart);
        var prevMonday = targetMonday.AddDays(-7);
        var prevSunday = prevMonday.AddDays(6);

        var prevSchedules = await _scheduleRepo.GetListAsync(s => s.WorkDate >= prevMonday && s.WorkDate <= prevSunday);
        if (prevSchedules.Count == 0)
        {
            return BadRequest(new { message = "Tuần trước chưa có lịch làm để sao chép." });
        }

        var targetSunday = targetMonday.AddDays(6);
        var existingTarget = await _scheduleRepo.GetListAsync(s => s.WorkDate >= targetMonday && s.WorkDate <= targetSunday);
        var existingKeys = existingTarget.Select(s => (s.EmployeeId, s.WorkDate)).ToHashSet();

        var toInsert = new List<WeeklySchedule>();
        foreach (var prev in prevSchedules)
        {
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

        return Ok(new { copiedCount = toInsert.Count });
    }

    private static DateTime ParseMonday(string? weekStart)
    {
        var baseDate = DateTime.TryParse(weekStart, out var parsed) ? parsed.Date : DateTime.Today;
        var diff = (7 + (baseDate.DayOfWeek - DayOfWeek.Monday)) % 7;
        return baseDate.AddDays(-diff);
    }

    private static string FormatTime(TimeSpan time) => $"{time.Hours:D2}:{time.Minutes:D2}";

    private static EmployeeDto MapEmployee(Employee e) => new()
    {
        Id = e.Id,
        EmployeeCode = e.EmployeeCode,
        FullName = e.FullName,
        Position = e.Position,
        PositionLabel = GetPositionLabel(e.Position),
        IsActive = e.IsActive
    };

    private static string GetPositionLabel(StaffPosition pos) => pos switch
    {
        StaffPosition.BranchManager => "Quản lý",
        StaffPosition.FrontStaff => "Phục vụ",
        StaffPosition.KitchenStaff => "Bếp",
        _ => pos.ToString()
    };
}
