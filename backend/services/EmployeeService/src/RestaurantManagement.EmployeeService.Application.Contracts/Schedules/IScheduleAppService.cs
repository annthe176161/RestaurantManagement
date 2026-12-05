using Volo.Abp.Application.Services;

namespace RestaurantManagement.EmployeeService.Schedules;

/// <summary>
/// Interface dịch vụ nghiệp vụ quản lý mẫu ca và lịch làm việc theo tuần.
/// </summary>
public interface IScheduleAppService : IApplicationService
{
    // Lấy danh sách mẫu ca làm việc
    Task<List<ShiftTemplateDto>> GetShiftTemplatesAsync();

    // Cập nhật khung giờ mẫu ca làm việc
    Task<ShiftTemplateDto> UpdateShiftTemplateAsync(Guid id, UpdateShiftTemplateDto input);

    // Lấy lịch làm việc theo tuần (lọc theo cơ sở nếu có)
    Task<List<WeeklyScheduleItemDto>> GetWeeklyAsync(string? weekStart, Guid? branchId = null);

    // Tạo hoặc cập nhật ca làm việc của nhân viên
    Task<WeeklyScheduleItemDto> UpsertAsync(UpsertWeeklyScheduleDto input);

    // Xóa một ca làm việc đã xếp
    Task DeleteAsync(Guid id);

    // Sao chép lịch làm việc từ tuần trước sang tuần đích
    Task<int> CopyPreviousWeekAsync(CopyPreviousWeekDto input);
}
