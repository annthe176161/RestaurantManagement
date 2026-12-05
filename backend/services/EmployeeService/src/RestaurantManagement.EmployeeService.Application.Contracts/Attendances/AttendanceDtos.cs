namespace RestaurantManagement.EmployeeService.Attendances;

/// <summary>
/// DTO thông tin chấm công trong ngày của nhân viên.
/// </summary>
public class AttendanceItemDto
{
    public Guid? Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PositionLabel { get; set; } = string.Empty;
    public bool IsMonthlySalary { get; set; }
    public string WorkDate { get; set; } = string.Empty;
    public string? ScheduledStart { get; set; }
    public string? ScheduledEnd { get; set; }
    public bool IsScheduledOff { get; set; }
    public string? CheckInTime { get; set; }
    public string? CheckOutTime { get; set; }
    public decimal WorkedHours { get; set; }
    public int LateMinutes { get; set; }
    public int EarlyLeaveMinutes { get; set; }
    public int OvertimeMinutes { get; set; }
    public string StatusLabel { get; set; } = string.Empty;
}

/// <summary>
/// DTO thao tác Check-in / Check-out nhanh.
/// </summary>
public class AttendanceActionDto
{
    public Guid EmployeeId { get; set; }
    public string? WorkDate { get; set; }
}

/// <summary>
/// DTO chỉnh sửa giờ chấm công thủ công.
/// </summary>
public class UpsertAttendanceDto
{
    public Guid EmployeeId { get; set; }
    public string WorkDate { get; set; } = string.Empty;
    public string? CheckInTime { get; set; }
    public string? CheckOutTime { get; set; }
}
