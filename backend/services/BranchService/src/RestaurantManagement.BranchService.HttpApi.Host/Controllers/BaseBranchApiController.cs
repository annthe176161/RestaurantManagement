using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Shared.Contracts.Responses;
using Volo.Abp.AspNetCore.Mvc;

namespace RestaurantManagement.BranchService.Controllers;

/// <summary>
/// Lớp Controller nền cho BranchService, chuẩn hóa mọi phản hồi theo định dạng ApiResponse HTTP 200.
/// </summary>
[ApiController]
public abstract class BaseBranchApiController : AbpControllerBase
{
    // Bọc xử lý nghiệp vụ và chuyển đổi ngoại lệ thành ApiResponse thống nhất
    protected async Task<ActionResult<ApiResponse<T>>> ExecuteAsync<T>(Func<Task<T>> action)
    {
        try
        {
            var data = await action();
            return Ok(ApiResponse<T>.Ok(data));
        }
        catch (AppBusinessException ex)
        {
            return Ok(ApiResponse<T>.Fail(ex.Code, ex.Message));
        }
        catch (Exception ex)
        {
            return Ok(ApiResponse<T>.Fail("BranchService:99999", ex.Message));
        }
    }
}
