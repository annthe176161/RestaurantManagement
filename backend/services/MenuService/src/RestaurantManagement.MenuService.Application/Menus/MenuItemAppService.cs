using RestaurantManagement.MenuService.Entities;
using RestaurantManagement.Shared.Contracts.Responses;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;

namespace RestaurantManagement.MenuService.Menus;

/// <summary>
/// Xử lý nghiệp vụ quản lý danh sách món ăn trong thực đơn.
/// </summary>
public class MenuItemAppService : ApplicationService, IMenuItemAppService
{
    private readonly IRepository<MenuItem, Guid> _itemRepo;
    private readonly IRepository<MenuCategory, Guid> _categoryRepo;
    private readonly IDataFilter _dataFilter;

    public MenuItemAppService(
        IRepository<MenuItem, Guid> itemRepo,
        IRepository<MenuCategory, Guid> categoryRepo,
        IDataFilter dataFilter)
    {
        _itemRepo = itemRepo;
        _categoryRepo = categoryRepo;
        _dataFilter = dataFilter;
    }

    // Lấy danh sách món ăn (lọc theo danh mục nếu có)
    public async Task<List<MenuItemDto>> GetListAsync(Guid? categoryId = null)
    {
        try
        {
            var categories = (await _categoryRepo.GetListAsync()).ToDictionary(c => c.Id, c => c.NameVi);
            var items = (await _itemRepo.GetListAsync(x => !categoryId.HasValue || x.CategoryId == categoryId.Value))
                .OrderBy(x => x.Code)
                .ToList();

            var result = new List<MenuItemDto>();
            for (var i = 0; i < items.Count; i++)
            {
                var item = items[i];
                categories.TryGetValue(item.CategoryId, out var catName);
                result.Add(MapItem(item, catName ?? "Chưa phân loại"));
            }

            return result;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("MenuService:00001", $"Không tải được danh sách món: {ex.Message}");
        }
    }

    // Tạo mới món ăn (tự sinh mã MON001, MON002...)
    public async Task<MenuItemDto> CreateAsync(CreateUpdateMenuItemDto input)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(input.NameVi))
            {
                throw new AppBusinessException("MenuService:00002", "Vui lòng nhập tên món ăn.");
            }
            if (input.DefaultPrice < 0)
            {
                throw new AppBusinessException("MenuService:00003", "Giá bán không hợp lệ.");
            }

            var category = await _categoryRepo.FindAsync(input.CategoryId)
                ?? throw new AppBusinessException("MenuService:00004", "Vui lòng chọn danh mục hợp lệ.");

            var code = await GenerateNextCodeAsync();
            var entity = (MenuItem)Activator.CreateInstance(typeof(MenuItem), nonPublic: true)!;
            typeof(MenuItem).GetProperty(nameof(MenuItem.Id))!.SetValue(entity, GuidGenerator.Create());
            entity.CategoryId = category.Id;
            entity.Code = code;
            entity.NameVi = input.NameVi.Trim();
            entity.NameKo = input.NameKo?.Trim();
            entity.Description = input.Description?.Trim();
            entity.ImageUrl = input.ImageUrl?.Trim();
            entity.DefaultPrice = input.DefaultPrice;
            entity.Unit = string.IsNullOrWhiteSpace(input.Unit) ? "Phần" : input.Unit.Trim();
            entity.IsCombo = input.IsCombo;
            entity.IsActive = input.IsActive;

            await _itemRepo.InsertAsync(entity, autoSave: true);
            return MapItem(entity, category.NameVi);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("MenuService:00005", $"Không thể thêm món ăn: {ex.Message}");
        }
    }

    // Cập nhật thông tin món ăn
    public async Task<MenuItemDto> UpdateAsync(Guid id, CreateUpdateMenuItemDto input)
    {
        try
        {
            var entity = await _itemRepo.FindAsync(id)
                ?? throw new AppBusinessException("MenuService:00006", "Không tìm thấy món ăn.");

            if (string.IsNullOrWhiteSpace(input.NameVi))
            {
                throw new AppBusinessException("MenuService:00007", "Vui lòng nhập tên món ăn.");
            }

            var category = await _categoryRepo.FindAsync(input.CategoryId)
                ?? throw new AppBusinessException("MenuService:00008", "Vui lòng chọn danh mục hợp lệ.");

            entity.CategoryId = category.Id;
            entity.NameVi = input.NameVi.Trim();
            entity.NameKo = input.NameKo?.Trim();
            entity.Description = input.Description?.Trim();
            entity.ImageUrl = input.ImageUrl?.Trim();
            entity.DefaultPrice = input.DefaultPrice;
            entity.Unit = string.IsNullOrWhiteSpace(input.Unit) ? "Phần" : input.Unit.Trim();
            entity.IsCombo = input.IsCombo;
            entity.IsActive = input.IsActive;

            await _itemRepo.UpdateAsync(entity, autoSave: true);
            return MapItem(entity, category.NameVi);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("MenuService:00009", $"Không thể cập nhật món ăn: {ex.Message}");
        }
    }

    // Xóa món ăn
    public async Task DeleteAsync(Guid id)
    {
        try
        {
            var entity = await _itemRepo.FindAsync(id)
                ?? throw new AppBusinessException("MenuService:00010", "Không tìm thấy món ăn.");

            await _itemRepo.DeleteAsync(entity, autoSave: true);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("MenuService:00011", $"Không thể xóa món ăn: {ex.Message}");
        }
    }

    // Bật/tắt trạng thái còn món
    public async Task<MenuItemDto> ToggleActiveAsync(Guid id)
    {
        try
        {
            var entity = await _itemRepo.FindAsync(id)
                ?? throw new AppBusinessException("MenuService:00012", "Không tìm thấy món ăn.");

            entity.IsActive = !entity.IsActive;
            await _itemRepo.UpdateAsync(entity, autoSave: true);
            var cat = await _categoryRepo.FindAsync(entity.CategoryId);
            return MapItem(entity, cat?.NameVi ?? "Chưa phân loại");
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("MenuService:00013", $"Không thể đổi trạng thái món: {ex.Message}");
        }
    }

    private async Task<string> GenerateNextCodeAsync()
    {
        using (_dataFilter.Disable<ISoftDelete>())
        {
            var codes = (await _itemRepo.GetListAsync())
                .Select(x => x.Code)
                .Where(c => c.StartsWith("MON", StringComparison.OrdinalIgnoreCase))
                .ToList();

            var max = 0;
            for (var i = 0; i < codes.Count; i++)
            {
                if (int.TryParse(codes[i][3..], out var n) && n > max)
                {
                    max = n;
                }
            }

            return $"MON{max + 1:D3}";
        }
    }

    private static MenuItemDto MapItem(MenuItem x, string categoryName) => new()
    {
        Id = x.Id,
        CategoryId = x.CategoryId,
        CategoryName = categoryName,
        Code = x.Code,
        NameVi = x.NameVi,
        NameKo = x.NameKo,
        Description = x.Description,
        ImageUrl = x.ImageUrl,
        DefaultPrice = x.DefaultPrice,
        Unit = x.Unit,
        IsCombo = x.IsCombo,
        IsActive = x.IsActive
    };
}
