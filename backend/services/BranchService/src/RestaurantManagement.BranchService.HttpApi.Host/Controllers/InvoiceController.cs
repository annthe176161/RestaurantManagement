using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using RestaurantManagement.BranchService.Hubs;
using RestaurantManagement.BranchService.Invoices;
using RestaurantManagement.Shared.Contracts.Responses;

namespace RestaurantManagement.BranchService.Controllers;

/// <summary>
/// API Controller điều phối yêu cầu hóa đơn nhập hàng (chỉ gọi Service, không chứa logic/DTO).
/// </summary>
[Route("api/invoices")]
public class InvoiceController : BaseBranchApiController
{
    private readonly IInvoiceAppService _invoiceAppService;
    private readonly IHubContext<ChatHub> _hubContext;

    public InvoiceController(
        IInvoiceAppService invoiceAppService,
        IHubContext<ChatHub> hubContext)
    {
        _invoiceAppService = invoiceAppService;
        _hubContext = hubContext;
    }

    // Lấy tổng hợp hóa đơn theo tháng và lọc chi tiết theo hạng mục/ngày
    [HttpGet]
    public Task<ActionResult<ApiResponse<InvoiceMonthlySummaryDto>>> GetListAsync(
        [FromQuery] int? year,
        [FromQuery] int? month,
        [FromQuery] string? category,
        [FromQuery] string? date)
        => ExecuteAsync(() => _invoiceAppService.GetMonthlySummaryAsync(year, month, category, date));

    // Thêm hạng mục hóa đơn mới
    [HttpPost("categories")]
    public Task<ActionResult<ApiResponse<CategoryTotalDto>>> CreateCategoryAsync([FromBody] CreateInvoiceCategoryDto input)
        => ExecuteAsync(() => _invoiceAppService.CreateCategoryAsync(input));

    // Xóa hạng mục hóa đơn
    [HttpDelete("categories/{id:guid}")]
    public Task<ActionResult<ApiResponse<bool>>> DeleteCategoryAsync(Guid id)
        => ExecuteAsync(async () => { await _invoiceAppService.DeleteCategoryAsync(id); return true; });

    // Lưu lô hóa đơn theo ngày và phát thông báo realtime
    [HttpPost]
    public Task<ActionResult<ApiResponse<List<PurchaseInvoiceDto>>>> CreateBatchAsync([FromBody] CreateInvoiceBatchDto input)
        => ExecuteAsync(async () =>
        {
            var data = await _invoiceAppService.CreateBatchAsync(input);
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", new
            {
                id = Guid.NewGuid(),
                title = "Hóa đơn nhập hàng mới",
                message = $"Đã thêm {data.Count} mục hóa đơn ({input.InvoiceDate})",
                type = "invoice",
                route = "/workspace/invoices",
                createdAt = DateTime.Now.ToString("HH:mm · dd/MM")
            });
            return data;
        });

    // Xóa một dòng hóa đơn
    [HttpDelete("{id:guid}")]
    public Task<ActionResult<ApiResponse<bool>>> DeleteAsync(Guid id)
        => ExecuteAsync(async () => { await _invoiceAppService.DeleteAsync(id); return true; });

    // Đọc ảnh hóa đơn bằng AI OCR
    [HttpPost("ocr-parse")]
    public Task<ActionResult<ApiResponse<OcrParseResultDto>>> ParseInvoiceImageAsync(IFormFile? file)
        => ExecuteAsync(async () =>
        {
            if (file == null || file.Length == 0)
            {
                throw new AppBusinessException("BranchService:00012", "Vui lòng chọn ảnh hóa đơn.");
            }

            return await _invoiceAppService.ParseInvoiceImageAsync(file.FileName, file.Length);
        });
}
