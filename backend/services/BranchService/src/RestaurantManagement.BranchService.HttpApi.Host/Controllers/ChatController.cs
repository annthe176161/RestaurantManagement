using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using RestaurantManagement.BranchService.Chat;
using RestaurantManagement.BranchService.Hubs;
using RestaurantManagement.Shared.Contracts.Responses;

namespace RestaurantManagement.BranchService.Controllers;

/// <summary>
/// API Controller điều phối chat realtime nội bộ (chỉ gọi Service và đẩy SignalR).
/// </summary>
[Route("api/chat")]
public class ChatController : BaseBranchApiController
{
    private readonly IChatAppService _chatAppService;
    private readonly IHubContext<ChatHub> _hubContext;

    public ChatController(
        IChatAppService chatAppService,
        IHubContext<ChatHub> hubContext)
    {
        _chatAppService = chatAppService;
        _hubContext = hubContext;
    }

    // Lấy lịch sử tin nhắn theo phòng chat
    [HttpGet("messages")]
    public Task<ActionResult<ApiResponse<List<ChatMessageDto>>>> GetMessagesAsync([FromQuery] string roomKey)
        => ExecuteAsync(() => _chatAppService.GetMessagesAsync(roomKey));

    // Gửi tin nhắn mới và phát realtime tới tất cả thành viên trong phòng
    [HttpPost("messages")]
    public Task<ActionResult<ApiResponse<ChatMessageDto>>> SendMessageAsync([FromBody] SendChatMessageDto input)
        => ExecuteAsync(async () =>
        {
            var data = await _chatAppService.SendMessageAsync(input);
            await _hubContext.Clients.Group(data.RoomKey).SendAsync("ReceiveMessage", data);
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", new
            {
                id = data.Id,
                title = data.IsAnnouncement ? "Thông báo mới" : $"Tin nhắn từ {data.SenderName}",
                message = data.Content,
                type = "chat",
                route = "/workspace/chat-notifications",
                createdAt = data.CreatedAt
            });
            return data;
        });
}
