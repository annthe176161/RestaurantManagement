using Volo.Abp.Application.Services;

namespace RestaurantManagement.BranchService.Chat;

/// <summary>
/// Interface dịch vụ nghiệp vụ quản lý tin nhắn và thông báo realtime.
/// </summary>
public interface IChatAppService : IApplicationService
{
    // Lấy lịch sử tin nhắn theo phòng chat
    Task<List<ChatMessageDto>> GetMessagesAsync(string roomKey);

    // Lưu tin nhắn mới vào DB và trả về DTO
    Task<ChatMessageDto> SendMessageAsync(SendChatMessageDto input);
}
