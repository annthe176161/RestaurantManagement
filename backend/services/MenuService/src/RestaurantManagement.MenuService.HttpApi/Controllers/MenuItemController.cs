using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.MenuService.Menus;
using RestaurantManagement.Shared.Contracts.Responses;
using Volo.Abp.AspNetCore.Mvc;

namespace RestaurantManagement.MenuService.Controllers;

/// <summary>
/// API Controller quản lý món ăn trong thực đơn (trả chuẩn ApiResponse HTTP 200).
/// </summary>
[ApiController]
[Route("api/menu-items")]
public class MenuItemController : AbpControllerBase
{
    private readonly IMenuItemAppService _menuItemAppService;

    public MenuItemController(IMenuItemAppService menuItemAppService)
    {
        _menuItemAppService = menuItemAppService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<MenuItemDto>>>> GetListAsync([FromQuery] Guid? categoryId)
        => await ExecuteAsync(() => _menuItemAppService.GetListAsync(categoryId));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<MenuItemDto>>> CreateAsync([FromBody] CreateUpdateMenuItemDto input)
        => await ExecuteAsync(() => _menuItemAppService.CreateAsync(input));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<MenuItemDto>>> UpdateAsync(Guid id, [FromBody] CreateUpdateMenuItemDto input)
        => await ExecuteAsync(() => _menuItemAppService.UpdateAsync(id, input));

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteAsync(Guid id)
        => await ExecuteAsync(async () => { await _menuItemAppService.DeleteAsync(id); return true; });

    [HttpPatch("{id:guid}/toggle-active")]
    public async Task<ActionResult<ApiResponse<MenuItemDto>>> ToggleActiveAsync(Guid id)
        => await ExecuteAsync(() => _menuItemAppService.ToggleActiveAsync(id));

    private async Task<ActionResult<ApiResponse<T>>> ExecuteAsync<T>(Func<Task<T>> action)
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
            return Ok(ApiResponse<T>.Fail("MenuService:99999", ex.Message));
        }
    }
}
