using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.EmployeeService.Attendances;
using RestaurantManagement.Shared.Contracts.Responses;

namespace RestaurantManagement.EmployeeService.Controllers;

/// <summary>
/// API Controller điều phối dữ liệu chấm công hàng ngày.
/// </summary>
[Route("api/schedules/attendances")]
public class AttendanceController : BaseEmployeeApiController
{
    private readonly IAttendanceAppService _attendanceAppService;

    public AttendanceController(IAttendanceAppService attendanceAppService)
    {
        _attendanceAppService = attendanceAppService;
    }

    // Lấy danh sách chấm công theo ngày (lọc theo cơ sở nếu có)
    [HttpGet]
    public Task<ActionResult<ApiResponse<List<AttendanceItemDto>>>> GetListAsync([FromQuery] string? date, [FromQuery] Guid? branchId)
        => ExecuteAsync(() => _attendanceAppService.GetListAsync(date, branchId));

    // Ghi nhận check-in
    [HttpPost("check-in")]
    public Task<ActionResult<ApiResponse<AttendanceItemDto>>> CheckInAsync([FromBody] AttendanceActionDto input)
        => ExecuteAsync(() => _attendanceAppService.CheckInAsync(input));

    // Ghi nhận check-out
    [HttpPost("check-out")]
    public Task<ActionResult<ApiResponse<AttendanceItemDto>>> CheckOutAsync([FromBody] AttendanceActionDto input)
        => ExecuteAsync(() => _attendanceAppService.CheckOutAsync(input));

    // Chỉnh sửa giờ chấm công thủ công
    [HttpPost("upsert")]
    public Task<ActionResult<ApiResponse<AttendanceItemDto>>> UpsertAsync([FromBody] UpsertAttendanceDto input)
        => ExecuteAsync(() => _attendanceAppService.UpsertAsync(input));
}
