using Volo.Abp.Application.Services;

namespace RestaurantManagement.EmployeeService.Payrolls;

/// <summary>
/// Interface dịch vụ nghiệp vụ tính lương tháng và phiếu lương chi tiết.
/// </summary>
public interface IPayrollAppService : IApplicationService
{
    // Lấy bảng lương tổng hợp theo tháng (lọc theo cơ sở nếu có)
    Task<List<MonthlyPayrollItemDto>> GetMonthlyPayrollAsync(int? year, int? month, Guid? branchId = null);

    // Lưu điều chỉnh phụ cấp, thưởng, công nợ và trạng thái bảng lương
    Task SaveAdjustmentAsync(UpsertPayrollAdjustmentDto input);

    // Lấy phiếu lương chi tiết từng ngày trong tháng của nhân viên
    Task<MonthlyPayrollDetailDto> GetDetailAsync(Guid employeeId, int? year, int? month);
}
