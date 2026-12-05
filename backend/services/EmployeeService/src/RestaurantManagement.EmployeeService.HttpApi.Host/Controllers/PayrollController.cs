using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.EmployeeService.Payrolls;
using RestaurantManagement.Shared.Contracts.Responses;

namespace RestaurantManagement.EmployeeService.Controllers;

/// <summary>
/// API Controller tổng hợp và điều chỉnh bảng lương theo tháng.
/// </summary>
[Route("api/schedules/monthly-payroll")]
public class PayrollController : BaseEmployeeApiController
{
    private readonly IPayrollAppService _payrollAppService;

    public PayrollController(IPayrollAppService payrollAppService)
    {
        _payrollAppService = payrollAppService;
    }

    // Lấy bảng lương tổng hợp theo tháng (lọc theo cơ sở nếu có)
    [HttpGet]
    public Task<ActionResult<ApiResponse<List<MonthlyPayrollItemDto>>>> GetMonthlyPayrollAsync([FromQuery] int? year, [FromQuery] int? month, [FromQuery] Guid? branchId)
        => ExecuteAsync(() => _payrollAppService.GetMonthlyPayrollAsync(year, month, branchId));

    // Lưu điều chỉnh phụ cấp, thưởng, công nợ và trạng thái bảng lương
    [HttpPost("save")]
    public Task<ActionResult<ApiResponse<bool>>> SaveAdjustmentAsync([FromBody] UpsertPayrollAdjustmentDto input)
        => ExecuteAsync(async () => { await _payrollAppService.SaveAdjustmentAsync(input); return true; });

    // Lấy chi tiết phiếu lương theo ngày của nhân viên
    [HttpGet("{employeeId:guid}")]
    public Task<ActionResult<ApiResponse<MonthlyPayrollDetailDto>>> GetDetailAsync(Guid employeeId, [FromQuery] int? year, [FromQuery] int? month)
        => ExecuteAsync(() => _payrollAppService.GetDetailAsync(employeeId, year, month));
}
