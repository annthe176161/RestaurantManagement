using RestaurantManagement.Shared.Contracts.Enums;

namespace RestaurantManagement.EmployeeService.Schedules;

public class EmployeeDto
{
    public Guid Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public StaffPosition Position { get; set; }
    public string PositionLabel { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class CreateEmployeeDto
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public StaffPosition Position { get; set; } = StaffPosition.FrontStaff;
    public ContractType ContractType { get; set; } = ContractType.FullTime;
}

public class ShiftTemplateDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public bool IsDayOff { get; set; }
}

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

public class CopyPreviousWeekDto
{
    public string TargetWeekStart { get; set; } = string.Empty;
}
