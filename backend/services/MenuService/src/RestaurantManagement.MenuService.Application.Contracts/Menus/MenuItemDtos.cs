namespace RestaurantManagement.MenuService.Menus;

/// <summary>
/// DTO một món ăn trong thực đơn.
/// </summary>
public class MenuItemDto
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string NameVi { get; set; } = string.Empty;
    public string? NameKo { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public decimal DefaultPrice { get; set; }
    public string Unit { get; set; } = "Phần";
    public bool IsCombo { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO tạo mới hoặc cập nhật món ăn.
/// </summary>
public class CreateUpdateMenuItemDto
{
    public Guid CategoryId { get; set; }
    public string NameVi { get; set; } = string.Empty;
    public string? NameKo { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public decimal DefaultPrice { get; set; }
    public string Unit { get; set; } = "Phần";
    public bool IsCombo { get; set; }
    public bool IsActive { get; set; } = true;
}
