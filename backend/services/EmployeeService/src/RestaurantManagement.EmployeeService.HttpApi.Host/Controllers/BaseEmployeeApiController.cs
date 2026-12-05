using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Shared.Contracts.Responses;
using Volo.Abp.AspNetCore.Mvc;

namespace RestaurantManagement.EmployeeService.Controllers;

/// <summary>
/// Lớp Controller nền cho EmployeeService, chuẩn hóa mọi phản hồi theo định dạng ApiResponse HTTP 200.
/// </summary>
[ApiController]
public abstract class BaseEmployeeApiController : AbpControllerBase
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
            return Ok(ApiResponse<T>.Fail("EmployeeService:99999", ex.Message));
        }
    }
}
