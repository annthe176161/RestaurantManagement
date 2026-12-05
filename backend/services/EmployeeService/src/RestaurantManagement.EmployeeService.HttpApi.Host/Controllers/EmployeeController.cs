using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.EmployeeService.Employees;
using RestaurantManagement.Shared.Contracts.Responses;

namespace RestaurantManagement.EmployeeService.Controllers;

/// <summary>
/// API Controller quản lý hồ sơ nhân viên và điều chuyển chi nhánh.
/// </summary>
[Route("api/schedules/employees")]
public class EmployeeController : BaseEmployeeApiController
{
    private readonly IEmployeeAppService _employeeAppService;

    public EmployeeController(IEmployeeAppService employeeAppService)
    {
        _employeeAppService = employeeAppService;
    }

    // Lấy danh sách nhân viên (lọc theo cơ sở nếu có)
    [HttpGet]
    public Task<ActionResult<ApiResponse<List<EmployeeDto>>>> GetListAsync([FromQuery] Guid? branchId)
        => ExecuteAsync(() => _employeeAppService.GetListAsync(branchId));

    // Tạo nhân viên mới
    [HttpPost]
    public Task<ActionResult<ApiResponse<EmployeeDto>>> CreateAsync([FromBody] CreateEmployeeDto input)
        => ExecuteAsync(() => _employeeAppService.CreateAsync(input));

    // Cập nhật thông tin nhân viên
    [HttpPut("{id:guid}")]
    public Task<ActionResult<ApiResponse<EmployeeDto>>> UpdateAsync(Guid id, [FromBody] UpdateEmployeeDto input)
        => ExecuteAsync(() => _employeeAppService.UpdateAsync(id, input));

    // Phân công / điều chuyển nhân viên hoặc quản lý sang cơ sở
    [HttpPut("{id:guid}/branch")]
    public Task<ActionResult<ApiResponse<EmployeeDto>>> AssignBranchAsync(Guid id, [FromBody] AssignEmployeeBranchDto input)
        => ExecuteAsync(() => _employeeAppService.AssignBranchAsync(id, input));

    // Xóa nhân viên
    [HttpDelete("{id:guid}")]
    public Task<ActionResult<ApiResponse<bool>>> DeleteAsync(Guid id)
        => ExecuteAsync(async () => { await _employeeAppService.DeleteAsync(id); return true; });
}
