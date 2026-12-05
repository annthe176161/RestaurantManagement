using Volo.Abp.Application.Services;

namespace RestaurantManagement.MenuService.Menus;

/// <summary>
/// Interface dịch vụ nghiệp vụ quản lý món ăn.
/// </summary>
public interface IMenuItemAppService : IApplicationService
{
    Task<List<MenuItemDto>> GetListAsync(Guid? categoryId = null);
    Task<MenuItemDto> CreateAsync(CreateUpdateMenuItemDto input);
    Task<MenuItemDto> UpdateAsync(Guid id, CreateUpdateMenuItemDto input);
    Task DeleteAsync(Guid id);
    Task<MenuItemDto> ToggleActiveAsync(Guid id);
}
