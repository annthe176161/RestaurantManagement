using Volo.Abp.Domain.Entities.Auditing;

namespace RestaurantManagement.BranchService.Entities;

/// <summary>
/// Tin nhắn hoặc thông báo nội bộ theo phòng chat (toàn nhà hàng hoặc từng cơ sở).
/// </summary>
public class ChatMessage : FullAuditedAggregateRoot<Guid>
{
    // Khóa phòng chat: ALL_RESTAURANT hoặc BRANCH_{BranchId}
    public string RoomKey { get; set; } = string.Empty;

    // Loại nhóm chat: AllRestaurant hoặc Branch
    public string RoomType { get; set; } = "AllRestaurant";

    // Id cơ sở (null nếu là nhóm toàn nhà hàng)
    public Guid? BranchId { get; set; }

    // Mã định danh người gửi
    public string SenderUserId { get; set; } = string.Empty;

    // Tên hiển thị người gửi
    public string SenderName { get; set; } = string.Empty;

    // Vai trò người gửi (Sếp, Quản lý, Nhân viên, Bếp...)
    public string SenderRole { get; set; } = string.Empty;

    // Nội dung tin nhắn / thông báo
    public string Content { get; set; } = string.Empty;

    // Đánh dấu tin nhắn dạng thông báo quan trọng
    public bool IsAnnouncement { get; set; }

    protected ChatMessage() { }

    public ChatMessage(
        Guid id,
        string roomKey,
        string roomType,
        Guid? branchId,
        string senderUserId,
        string senderName,
        string senderRole,
        string content,
        bool isAnnouncement = false)
        : base(id)
    {
        RoomKey = roomKey;
        RoomType = roomType;
        BranchId = branchId;
        SenderUserId = senderUserId;
        SenderName = senderName;
        SenderRole = senderRole;
        Content = content;
        IsAnnouncement = isAnnouncement;
    }
}
