using Microsoft.AspNetCore.SignalR;

namespace RestaurantManagement.BranchService.Hubs;

/// <summary>
/// SignalR Hub phát tin nhắn realtime theo từng phòng chat (Toàn nhà hàng hoặc Theo cơ sở).
/// </summary>
public class ChatHub : Hub
{
    // Tham gia vào phòng chat theo roomKey
    public async Task JoinRoom(string roomKey)
    {
        if (!string.IsNullOrWhiteSpace(roomKey))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomKey.Trim());
        }
    }

    // Rời khỏi phòng chat
    public async Task LeaveRoom(string roomKey)
    {
        if (!string.IsNullOrWhiteSpace(roomKey))
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomKey.Trim());
        }
    }
}
