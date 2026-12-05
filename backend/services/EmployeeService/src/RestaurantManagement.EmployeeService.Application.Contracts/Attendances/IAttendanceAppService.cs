using Volo.Abp.Application.Services;

namespace RestaurantManagement.EmployeeService.Attendances;

/// <summary>
/// Interface dịch vụ nghiệp vụ chấm công nhân viên.
/// </summary>
public interface IAttendanceAppService : IApplicationService
{
    // Lấy danh sách chấm công theo ngày (lọc theo cơ sở nếu có)
    Task<List<AttendanceItemDto>> GetListAsync(string? date, Guid? branchId = null);

    // Ghi nhận check-in theo ngày
    Task<AttendanceItemDto> CheckInAsync(AttendanceActionDto input);

    // Ghi nhận check-out theo ngày
    Task<AttendanceItemDto> CheckOutAsync(AttendanceActionDto input);

    // Chỉnh sửa giờ chấm công thủ công
    Task<AttendanceItemDto> UpsertAsync(UpsertAttendanceDto input);
}
