using Volo.Abp.Application.Services;

namespace RestaurantManagement.BranchService.Newsfeed;

/// <summary>
/// Interface dịch vụ nghiệp vụ quản lý bài đăng Newsfeed.
/// </summary>
public interface INewsfeedAppService : IApplicationService
{
    // Lấy danh sách bài đăng (lọc theo cơ sở nếu có)
    Task<List<NewsfeedPostDto>> GetPostsAsync(Guid? branchId = null);

    // Đăng bài mới lên Newsfeed
    Task<NewsfeedPostDto> CreatePostAsync(CreateUpdateNewsfeedPostDto input);

    // Cập nhật bài đăng
    Task<NewsfeedPostDto> UpdatePostAsync(Guid id, CreateUpdateNewsfeedPostDto input);

    // Xóa bài đăng
    Task DeletePostAsync(Guid id);

    // Tăng/giảm lượt thích bài đăng
    Task<NewsfeedPostDto> ToggleLikeAsync(Guid id, bool liked);
}
