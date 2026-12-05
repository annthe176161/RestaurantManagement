using Volo.Abp.Application.Services;

namespace RestaurantManagement.BranchService.Invoices;

/// <summary>
/// Interface dịch vụ nghiệp vụ quản lý hạng mục và hóa đơn nhập hàng.
/// </summary>
public interface IInvoiceAppService : IApplicationService
{
    // Lấy bảng tổng hợp chi phí hóa đơn theo tháng và danh sách chi tiết
    Task<InvoiceMonthlySummaryDto> GetMonthlySummaryAsync(int? year, int? month, string? category, string? date);

    // Tạo mới một hạng mục hóa đơn trong DB
    Task<CategoryTotalDto> CreateCategoryAsync(CreateInvoiceCategoryDto input);

    // Xóa một hạng mục hóa đơn theo Id
    Task DeleteCategoryAsync(Guid id);

    // Tạo mới nhiều dòng hóa đơn theo ngày
    Task<List<PurchaseInvoiceDto>> CreateBatchAsync(CreateInvoiceBatchDto input);

    // Xóa một dòng hóa đơn theo Id
    Task DeleteAsync(Guid id);

    // Phân tích ảnh hóa đơn đầu vào để trích xuất danh sách mặt hàng
    Task<OcrParseResultDto> ParseInvoiceImageAsync(string fileName, long fileLength);
}
