using RestaurantManagement.BranchService.Entities;
using RestaurantManagement.Shared.Contracts.Responses;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace RestaurantManagement.BranchService.Chat;

/// <summary>
/// Xử lý nghiệp vụ lưu và truy vấn tin nhắn chat nội bộ.
/// </summary>
public class ChatAppService : ApplicationService, IChatAppService
{
    private readonly IRepository<ChatMessage, Guid> _chatRepo;

    public ChatAppService(IRepository<ChatMessage, Guid> chatRepo)
    {
        _chatRepo = chatRepo;
    }

    // Lấy danh sách tin nhắn theo phòng chat (giới hạn 100 tin gần nhất)
    public async Task<List<ChatMessageDto>> GetMessagesAsync(string roomKey)
    {
        try
        {
            var normalizedKey = string.IsNullOrWhiteSpace(roomKey) ? "ALL_RESTAURANT" : roomKey.Trim();
            var list = (await _chatRepo.GetListAsync(x => x.RoomKey == normalizedKey))
                .OrderBy(x => x.CreationTime)
                .TakeLast(100)
                .ToList();

            var result = new List<ChatMessageDto>();
            for (var i = 0; i < list.Count; i++)
            {
                result.Add(MapMessage(list[i]));
            }

            return result;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("BranchService:00020", $"Không tải được tin nhắn: {ex.Message}");
        }
    }

    // Lưu tin nhắn mới vào DB
    public async Task<ChatMessageDto> SendMessageAsync(SendChatMessageDto input)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(input.Content))
            {
                throw new AppBusinessException("BranchService:00021", "Vui lòng nhập nội dung tin nhắn.");
            }

            var roomKey = string.IsNullOrWhiteSpace(input.RoomKey) ? "ALL_RESTAURANT" : input.RoomKey.Trim();
            var roomType = string.IsNullOrWhiteSpace(input.RoomType) ? "AllRestaurant" : input.RoomType.Trim();
            var senderName = string.IsNullOrWhiteSpace(input.SenderName) ? "Nhân viên" : input.SenderName.Trim();
            var senderRole = string.IsNullOrWhiteSpace(input.SenderRole) ? "Nhân viên" : input.SenderRole.Trim();

            var entity = new ChatMessage(
                GuidGenerator.Create(),
                roomKey,
                roomType,
                input.BranchId,
                input.SenderUserId?.Trim() ?? string.Empty,
                senderName,
                senderRole,
                input.Content.Trim(),
                input.IsAnnouncement);

            await _chatRepo.InsertAsync(entity, autoSave: true);
            return MapMessage(entity);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("BranchService:00022", $"Không thể gửi tin nhắn: {ex.Message}");
        }
    }

    // Ánh xạ entity ChatMessage sang ChatMessageDto
    private static ChatMessageDto MapMessage(ChatMessage m) => new()
    {
        Id = m.Id,
        RoomKey = m.RoomKey,
        RoomType = m.RoomType,
        BranchId = m.BranchId,
        SenderUserId = m.SenderUserId,
        SenderName = m.SenderName,
        SenderRole = m.SenderRole,
        Content = m.Content,
        IsAnnouncement = m.IsAnnouncement,
        CreatedAt = m.CreationTime.ToLocalTime().ToString("HH:mm · dd/MM")
    };
}
