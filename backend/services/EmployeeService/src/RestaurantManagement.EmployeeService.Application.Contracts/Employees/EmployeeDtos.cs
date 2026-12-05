using RestaurantManagement.Shared.Contracts.Enums;

namespace RestaurantManagement.EmployeeService.Employees;

/// <summary>
/// DTO thông tin nhân viên.
/// </summary>
public class EmployeeDto
{
    public Guid Id { get; set; }
    public Guid BranchId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public StaffPosition Position { get; set; }
    public string PositionLabel { get; set; } = string.Empty;
    public decimal BaseSalary { get; set; }
    public decimal HourlyRate { get; set; }
    public bool IsMonthlySalary { get; set; }
    public int MonthlyPaidOffDays { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO tạo mới nhân viên.
/// </summary>
public class CreateEmployeeDto
{
    public Guid? BranchId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public StaffPosition Position { get; set; } = StaffPosition.FrontStaff;
    public ContractType ContractType { get; set; } = ContractType.FullTime;
    public bool IsMonthlySalary { get; set; }
    public decimal BaseSalary { get; set; }
    public decimal HourlyRate { get; set; }
}

/// <summary>
/// DTO cập nhật thông tin nhân viên.
/// </summary>
public class UpdateEmployeeDto
{
    public Guid? BranchId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public StaffPosition Position { get; set; } = StaffPosition.FrontStaff;
    public ContractType ContractType { get; set; } = ContractType.FullTime;
    public bool IsMonthlySalary { get; set; }
    public decimal BaseSalary { get; set; }
    public decimal HourlyRate { get; set; }
}

/// <summary>
/// DTO phân công / điều chuyển nhân viên sang cơ sở khác.
/// </summary>
public class AssignEmployeeBranchDto
{
    public Guid BranchId { get; set; }
}
