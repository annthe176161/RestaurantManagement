using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using RestaurantManagement.BranchService.Hubs;
using RestaurantManagement.BranchService.Newsfeed;
using RestaurantManagement.Shared.Contracts.Responses;

namespace RestaurantManagement.BranchService.Controllers;

/// <summary>
/// API Controller điều phối bài đăng bảng tin Newsfeed (trả ApiResponse HTTP 200).
/// </summary>
[Route("api/newsfeed")]
public class NewsfeedController : BaseBranchApiController
{
    private readonly INewsfeedAppService _newsfeedAppService;
    private readonly IHubContext<ChatHub> _hubContext;
    private readonly IWebHostEnvironment _env;

    public NewsfeedController(
        INewsfeedAppService newsfeedAppService,
        IHubContext<ChatHub> hubContext,
        IWebHostEnvironment env)
    {
        _newsfeedAppService = newsfeedAppService;
        _hubContext = hubContext;
        _env = env;
    }

    // Tải ảnh từ máy tính lên thư mục wwwroot/uploads/newsfeed
    [HttpPost("upload")]
    public Task<ActionResult<ApiResponse<string>>> UploadImageAsync(IFormFile? file)
        => ExecuteAsync(async () =>
        {
            if (file == null || file.Length == 0)
            {
                throw new AppBusinessException("BranchService:00040", "Vui lòng chọn tệp ảnh hợp lệ.");
            }

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (ext is not (".jpg" or ".jpeg" or ".png" or ".webp" or ".gif"))
            {
                throw new AppBusinessException("BranchService:00041", "Chỉ hỗ trợ ảnh định dạng .jpg, .png, .webp, .gif.");
            }

            var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            var uploadDir = Path.Combine(webRoot, "uploads", "newsfeed");
            Directory.CreateDirectory(uploadDir);

            var fileName = $"{Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(uploadDir, fileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/newsfeed/{fileName}";
        });

    // Lấy danh sách bài đăng Newsfeed
    [HttpGet]
    public Task<ActionResult<ApiResponse<List<NewsfeedPostDto>>>> GetPostsAsync([FromQuery] Guid? branchId)
        => ExecuteAsync(() => _newsfeedAppService.GetPostsAsync(branchId));

    // Đăng bài mới lên Newsfeed và phát thông báo realtime
    [HttpPost]
    public Task<ActionResult<ApiResponse<NewsfeedPostDto>>> CreatePostAsync([FromBody] CreateUpdateNewsfeedPostDto input)
        => ExecuteAsync(async () =>
        {
            var data = await _newsfeedAppService.CreatePostAsync(input);
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", new
            {
                id = data.Id,
                title = $"Bài đăng mới · {data.BranchName}",
                message = data.Title,
                type = "newsfeed",
                route = "/newsfeed",
                createdAt = data.PublishedAt
            });
            return data;
        });

    // Cập nhật bài đăng Newsfeed
    [HttpPut("{id:guid}")]
    public Task<ActionResult<ApiResponse<NewsfeedPostDto>>> UpdatePostAsync(Guid id, [FromBody] CreateUpdateNewsfeedPostDto input)
        => ExecuteAsync(() => _newsfeedAppService.UpdatePostAsync(id, input));

    // Xóa bài đăng Newsfeed
    [HttpDelete("{id:guid}")]
    public Task<ActionResult<ApiResponse<bool>>> DeletePostAsync(Guid id)
        => ExecuteAsync(async () => { await _newsfeedAppService.DeletePostAsync(id); return true; });

    // Thích / bỏ thích bài viết
    [HttpPost("{id:guid}/like")]
    public Task<ActionResult<ApiResponse<NewsfeedPostDto>>> ToggleLikeAsync(Guid id, [FromQuery] bool liked = true)
        => ExecuteAsync(() => _newsfeedAppService.ToggleLikeAsync(id, liked));
}
