using Volo.Abp.Domain.Entities.Auditing;

namespace RestaurantManagement.BranchService.Entities;

/// <summary>
/// Hạng mục chi phí / hóa đơn nhập hàng (lưu trong DB theo từng chi nhánh).
/// </summary>
public class InvoiceCategory : FullAuditedAggregateRoot<Guid>
{
    // Tên hạng mục hiển thị trên bảng tổng hợp
    public string Name { get; set; } = string.Empty;

    // Thứ tự sắp xếp hiển thị
    public int SortOrder { get; set; }

    protected InvoiceCategory() { }

    public InvoiceCategory(Guid id, string name, int sortOrder = 0)
        : base(id)
    {
        Name = name;
        SortOrder = sortOrder;
    }
}

/// <summary>
/// Hóa đơn nhập hàng chi tiết theo ngày và hạng mục.
/// </summary>
public class PurchaseInvoice : FullAuditedAggregateRoot<Guid>
{
    // Ngày phát sinh hóa đơn
    public DateTime InvoiceDate { get; set; }

    // Tên hạng mục chi phí
    public string Category { get; set; } = string.Empty;

    // Tên nhà cung cấp
    public string SupplierName { get; set; } = string.Empty;

    // Tên mặt hàng / sản phẩm nhập
    public string ItemName { get; set; } = string.Empty;

    // Số lượng nhập
    public decimal Quantity { get; set; }

    // Đơn vị tính (kg, thùng, chai...)
    public string Unit { get; set; } = string.Empty;

    // Đơn giá
    public decimal UnitPrice { get; set; }

    // Thành tiền
    public decimal TotalAmount { get; set; }

    // Nguồn nhập (Manual hoặc AiOcr)
    public string Source { get; set; } = "Manual";

    // Ghi chú thêm
    public string? Note { get; set; }

    protected PurchaseInvoice() { }

    public PurchaseInvoice(
        Guid id,
        DateTime invoiceDate,
        string category,
        string supplierName,
        string itemName,
        decimal quantity,
        string unit,
        decimal unitPrice,
        decimal totalAmount,
        string source = "Manual",
        string? note = null)
        : base(id)
    {
        InvoiceDate = invoiceDate.Date;
        Category = category;
        SupplierName = supplierName;
        ItemName = itemName;
        Quantity = quantity;
        Unit = unit;
        UnitPrice = unitPrice;
        TotalAmount = totalAmount;
        Source = source;
        Note = note;
    }
}
