using Volo.Abp.Application.Dtos;

namespace RestaurantManagement.MenuService.Menus;

/// <summary>
/// DTO thông tin danh mục thực đơn.
/// </summary>
public class MenuCategoryDto : AuditedEntityDto<Guid>
{
    public string NameVi { get; set; } = string.Empty;
    public string? NameKo { get; set; }
    public string? NameEn { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO tạo mới danh mục thực đơn.
/// </summary>
public class CreateMenuCategoryDto
{
    public string NameVi { get; set; } = string.Empty;
    public string? NameKo { get; set; }
    public string? NameEn { get; set; }
    public int SortOrder { get; set; }
}
