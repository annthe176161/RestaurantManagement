using Volo.Abp.Application.Services;

namespace RestaurantManagement.MenuService.Menus;

/// <summary>
/// Interface dịch vụ nghiệp vụ quản lý danh mục thực đơn.
/// </summary>
public interface IMenuCategoryAppService : IApplicationService
{
    Task<List<MenuCategoryDto>> GetListAsync();
    Task<MenuCategoryDto> CreateAsync(CreateMenuCategoryDto input);
    Task DeleteAsync(Guid id);
}
