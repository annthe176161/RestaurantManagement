using RestaurantManagement.Shared.Contracts.Enums;
using Volo.Abp.Application.Dtos;

namespace RestaurantManagement.BranchService.Branches;

/// <summary>
/// DTO thông tin cơ sở nhà hàng.
/// </summary>
public class BranchDto : AuditedEntityDto<Guid>
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public TimeSpan OpenTime { get; set; }
    public TimeSpan CloseTime { get; set; }
    public int TotalTables { get; set; }
    public BranchStatus Status { get; set; }
}

/// <summary>
/// DTO tạo mới hoặc cập nhật cơ sở.
/// </summary>
public class CreateUpdateBranchDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public TimeSpan OpenTime { get; set; } = new(10, 0, 0);
    public TimeSpan CloseTime { get; set; } = new(22, 0, 0);
    public int TotalTables { get; set; } = 20;
}
