using RestaurantManagement.Shared.Contracts.Enums;

namespace RestaurantManagement.EmployeeService.Payrolls;

/// <summary>
/// DTO tổng hợp bảng lương tháng của một nhân viên.
/// </summary>
public class MonthlyPayrollItemDto
{
    public Guid EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public StaffPosition Position { get; set; }
    public string PositionLabel { get; set; } = string.Empty;
    public bool IsMonthlySalary { get; set; }
    public decimal BaseSalary { get; set; }
    public decimal HourlyRate { get; set; }
    public decimal TotalWorkedHours { get; set; }
    public decimal OffDays { get; set; }
    public int AllowedOffDays { get; set; }
    public decimal ExcessOffDays { get; set; }
    public decimal DeductionAmount { get; set; }
    public decimal Allowance { get; set; }
    public decimal Bonus { get; set; }
    public decimal ManualDeduction { get; set; }
    public PayrollStatus Status { get; set; } = PayrollStatus.Draft;
    public decimal NetSalary { get; set; }
}

/// <summary>
/// DTO lưu điều chỉnh phụ cấp, thưởng, công nợ và trạng thái bảng lương.
/// </summary>
public class UpsertPayrollAdjustmentDto
{
    public Guid EmployeeId { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal Allowance { get; set; }
    public decimal Bonus { get; set; }
    public decimal ManualDeduction { get; set; }
    public PayrollStatus Status { get; set; } = PayrollStatus.Draft;
}

/// <summary>
/// DTO chi tiết chấm công & nghỉ phép một ngày trong phiếu lương.
/// </summary>
public class MonthlyPayrollDetailDayDto
{
    public string WorkDate { get; set; } = string.Empty;
    public string DayOfWeekLabel { get; set; } = string.Empty;
    public string ScheduledShift { get; set; } = string.Empty;
    public string? CheckInTime { get; set; }
    public string? CheckOutTime { get; set; }
    public decimal WorkedHours { get; set; }
    public decimal OffDayCount { get; set; }
    public string? Note { get; set; }
}

/// <summary>
/// DTO phiếu lương chi tiết theo tháng của một nhân viên.
/// </summary>
public class MonthlyPayrollDetailDto : MonthlyPayrollItemDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public List<MonthlyPayrollDetailDayDto> Days { get; set; } = [];
}
