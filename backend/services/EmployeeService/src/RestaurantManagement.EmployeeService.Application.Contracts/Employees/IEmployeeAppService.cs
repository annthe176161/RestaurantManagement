using Volo.Abp.Application.Services;

namespace RestaurantManagement.EmployeeService.Employees;

/// <summary>
/// Interface dịch vụ nghiệp vụ quản lý nhân viên.
/// </summary>
public interface IEmployeeAppService : IApplicationService
{
    // Lấy danh sách nhân viên đang hoạt động (lọc theo cơ sở nếu có)
    Task<List<EmployeeDto>> GetListAsync(Guid? branchId = null);

    // Tạo mới nhân viên (tự sinh mã theo bộ phận)
    Task<EmployeeDto> CreateAsync(CreateEmployeeDto input);

    // Cập nhật thông tin và mức lương nhân viên
    Task<EmployeeDto> UpdateAsync(Guid id, UpdateEmployeeDto input);

    // Phân công hoặc điều chuyển nhân viên sang cơ sở khác
    Task<EmployeeDto> AssignBranchAsync(Guid id, AssignEmployeeBranchDto input);

    // Xóa mềm nhân viên
    Task DeleteAsync(Guid id);
}
