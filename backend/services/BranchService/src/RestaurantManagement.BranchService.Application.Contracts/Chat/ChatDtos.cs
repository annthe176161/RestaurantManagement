namespace RestaurantManagement.BranchService.Chat;

/// <summary>
/// DTO một tin nhắn trong nhóm chat realtime.
/// </summary>
public class ChatMessageDto
{
    public Guid Id { get; set; }
    public string RoomKey { get; set; } = string.Empty;
    public string RoomType { get; set; } = string.Empty;
    public Guid? BranchId { get; set; }
    public string SenderUserId { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string SenderRole { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsAnnouncement { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
}

/// <summary>
/// DTO gửi tin nhắn hoặc thông báo vào nhóm chat.
/// </summary>
public class SendChatMessageDto
{
    public string RoomKey { get; set; } = "ALL_RESTAURANT";
    public string RoomType { get; set; } = "AllRestaurant";
    public Guid? BranchId { get; set; }
    public string SenderUserId { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string SenderRole { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsAnnouncement { get; set; }
}
