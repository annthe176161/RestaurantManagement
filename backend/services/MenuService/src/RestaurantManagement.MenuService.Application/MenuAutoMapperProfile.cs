using AutoMapper;
using RestaurantManagement.MenuService.Entities;
using RestaurantManagement.MenuService.Menus;

namespace RestaurantManagement.MenuService;

/// <summary>
/// Cấu hình AutoMapper cho MenuService.
/// </summary>
public class MenuAutoMapperProfile : Profile
{
    public MenuAutoMapperProfile()
    {
        CreateMap<MenuCategory, MenuCategoryDto>();
    }
}
