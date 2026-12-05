using RestaurantManagement.Shared.Contracts.Enums;

namespace RestaurantManagement.EmployeeService.Schedules;

/// <summary>
/// DTO mẫu ca làm việc.
/// </summary>
public class ShiftTemplateDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public bool IsDayOff { get; set; }
}

/// <summary>
/// DTO cập nhật khung giờ mặc định cho mẫu ca làm việc.
/// </summary>
public class UpdateShiftTemplateDto
{
    public string Name { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
}

/// <summary>
/// DTO một ô lịch làm việc trong tuần.
/// </summary>
public class WeeklyScheduleItemDto
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string PositionLabel { get; set; } = string.Empty;
    public Guid ShiftTemplateId { get; set; }
    public string ShiftName { get; set; } = string.Empty;
    public string WorkDate { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public bool IsDayOff { get; set; }
    public ScheduleStatus Status { get; set; }
    public string? Note { get; set; }
}

/// <summary>
/// DTO tạo mới hoặc cập nhật lịch làm việc theo ngày.
/// </summary>
public class UpsertWeeklyScheduleDto
{
    public Guid EmployeeId { get; set; }
    public Guid? ShiftTemplateId { get; set; }
    public string WorkDate { get; set; } = string.Empty;
    public string? StartTime { get; set; }
    public string? EndTime { get; set; }
    public bool IsDayOff { get; set; }
    public string? Note { get; set; }
}

/// <summary>
/// DTO sao chép lịch làm việc từ tuần trước.
/// </summary>
public class CopyPreviousWeekDto
{
    public string TargetWeekStart { get; set; } = string.Empty;
}
