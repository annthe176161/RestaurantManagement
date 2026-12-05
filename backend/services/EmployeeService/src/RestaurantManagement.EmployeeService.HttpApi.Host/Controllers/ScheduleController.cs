using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.EmployeeService.Schedules;
using RestaurantManagement.Shared.Contracts.Responses;

namespace RestaurantManagement.EmployeeService.Controllers;

/// <summary>
/// API Controller điều phối mẫu ca làm và lịch làm việc theo tuần.
/// </summary>
[Route("api/schedules")]
public class ScheduleController : BaseEmployeeApiController
{
    private readonly IScheduleAppService _scheduleAppService;

    public ScheduleController(IScheduleAppService scheduleAppService)
    {
        _scheduleAppService = scheduleAppService;
    }

    // Lấy danh sách mẫu ca làm
    [HttpGet("shift-templates")]
    public Task<ActionResult<ApiResponse<List<ShiftTemplateDto>>>> GetShiftTemplatesAsync()
        => ExecuteAsync(() => _scheduleAppService.GetShiftTemplatesAsync());

    // Cập nhật khung giờ mẫu ca làm
    [HttpPut("shift-templates/{id:guid}")]
    public Task<ActionResult<ApiResponse<ShiftTemplateDto>>> UpdateShiftTemplateAsync(Guid id, [FromBody] UpdateShiftTemplateDto input)
        => ExecuteAsync(() => _scheduleAppService.UpdateShiftTemplateAsync(id, input));

    // Lấy lịch làm việc theo tuần (lọc theo cơ sở nếu có)
    [HttpGet("weekly")]
    public Task<ActionResult<ApiResponse<List<WeeklyScheduleItemDto>>>> GetWeeklyAsync([FromQuery] string? weekStart, [FromQuery] Guid? branchId)
        => ExecuteAsync(() => _scheduleAppService.GetWeeklyAsync(weekStart, branchId));

    // Tạo hoặc cập nhật ca làm việc
    [HttpPost("upsert")]
    public Task<ActionResult<ApiResponse<WeeklyScheduleItemDto>>> UpsertAsync([FromBody] UpsertWeeklyScheduleDto input)
        => ExecuteAsync(() => _scheduleAppService.UpsertAsync(input));

    // Xóa ca làm việc
    [HttpDelete("{id:guid}")]
    public Task<ActionResult<ApiResponse<bool>>> DeleteAsync(Guid id)
        => ExecuteAsync(async () => { await _scheduleAppService.DeleteAsync(id); return true; });

    // Sao chép lịch từ tuần trước
    [HttpPost("copy-previous-week")]
    public Task<ActionResult<ApiResponse<object>>> CopyPreviousWeekAsync([FromBody] CopyPreviousWeekDto input)
        => ExecuteAsync<object>(async () => new { copiedCount = await _scheduleAppService.CopyPreviousWeekAsync(input) });
}
