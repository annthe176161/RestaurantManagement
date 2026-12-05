namespace RestaurantManagement.BranchService.Invoices;

/// <summary>
/// DTO chi tiết một dòng hóa đơn nhập hàng.
/// </summary>
public class PurchaseInvoiceDto
{
    public Guid Id { get; set; }
    public string InvoiceDate { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public string Source { get; set; } = string.Empty;
    public string? Note { get; set; }
}

/// <summary>
/// DTO tổng tiền và số lượng hóa đơn theo từng hạng mục trong tháng.
/// </summary>
public class CategoryTotalDto
{
    public Guid CategoryId { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int Count { get; set; }
}

/// <summary>
/// DTO tạo mới hạng mục hóa đơn.
/// </summary>
public class CreateInvoiceCategoryDto
{
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// DTO tổng hợp chi phí hóa đơn theo tháng.
/// </summary>
public class InvoiceMonthlySummaryDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal MonthlyTotal { get; set; }
    public List<CategoryTotalDto> CategoryTotals { get; set; } = [];
    public List<PurchaseInvoiceDto> Items { get; set; } = [];
}

/// <summary>
/// DTO một mặt hàng trong lô hóa đơn tạo mới.
/// </summary>
public class CreateInvoiceItemDto
{
    public string Category { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = "kg";
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Note { get; set; }
}

/// <summary>
/// DTO tạo mới một lô hóa đơn theo ngày.
/// </summary>
public class CreateInvoiceBatchDto
{
    public string InvoiceDate { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string Source { get; set; } = "Manual";
    public List<CreateInvoiceItemDto> Items { get; set; } = [];
}

/// <summary>
/// DTO kết quả bóc tách hóa đơn từ ảnh bằng AI OCR.
/// </summary>
public class OcrParseResultDto
{
    public string InvoiceDate { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public List<CreateInvoiceItemDto> Items { get; set; } = [];
}
