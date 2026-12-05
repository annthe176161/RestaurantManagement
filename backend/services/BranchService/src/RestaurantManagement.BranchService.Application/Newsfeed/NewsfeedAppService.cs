using RestaurantManagement.BranchService.Entities;
using RestaurantManagement.Shared.Contracts.Responses;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace RestaurantManagement.BranchService.Newsfeed;

/// <summary>
/// Xử lý nghiệp vụ đăng bài, chỉnh sửa, xóa và tương tác trên Newsfeed.
/// </summary>
public class NewsfeedAppService : ApplicationService, INewsfeedAppService
{
    private readonly IRepository<NewsfeedPost, Guid> _postRepo;
    private readonly IRepository<Branch, Guid> _branchRepo;

    public NewsfeedAppService(
        IRepository<NewsfeedPost, Guid> postRepo,
        IRepository<Branch, Guid> branchRepo)
    {
        _postRepo = postRepo;
        _branchRepo = branchRepo;
    }

    // Lấy danh sách bài đăng mới nhất (lọc theo cơ sở nếu có)
    public async Task<List<NewsfeedPostDto>> GetPostsAsync(Guid? branchId = null)
    {
        try
        {
            var posts = (await _postRepo.GetListAsync(p =>
                p.IsPublished && (!branchId.HasValue || p.BranchId == branchId.Value)))
                .OrderByDescending(p => p.CreationTime)
                .ToList();

            var result = new List<NewsfeedPostDto>();
            for (var i = 0; i < posts.Count; i++)
            {
                result.Add(MapPost(posts[i]));
            }

            return result;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("BranchService:00030", $"Không tải được bảng tin: {ex.Message}");
        }
    }

    // Đăng bài mới lên Newsfeed cho toàn chuỗi hoặc 1 cơ sở
    public async Task<NewsfeedPostDto> CreatePostAsync(CreateUpdateNewsfeedPostDto input)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(input.Title) || string.IsNullOrWhiteSpace(input.Content))
            {
                throw new AppBusinessException("BranchService:00031", "Vui lòng nhập tiêu đề và nội dung bài viết.");
            }

            var branchName = "Toàn chuỗi Seoul Garden";
            if (input.BranchId.HasValue && input.BranchId.Value != Guid.Empty)
            {
                var branch = await _branchRepo.FindAsync(input.BranchId.Value);
                if (branch != null)
                {
                    branchName = branch.Name;
                }
            }

            var entity = new NewsfeedPost(
                GuidGenerator.Create(),
                input.BranchId.HasValue && input.BranchId.Value != Guid.Empty ? input.BranchId.Value : null,
                branchName,
                string.IsNullOrWhiteSpace(input.AuthorUserId) ? "admin" : input.AuthorUserId.Trim(),
                string.IsNullOrWhiteSpace(input.AuthorName) ? "Quản lý" : input.AuthorName.Trim(),
                string.IsNullOrWhiteSpace(input.Category) ? "Khuyến mãi" : input.Category.Trim(),
                input.Title.Trim(),
                input.Content.Trim(),
                string.IsNullOrWhiteSpace(input.MediaUrl) ? null : (input.MediaType ?? "image"),
                string.IsNullOrWhiteSpace(input.MediaUrl) ? null : input.MediaUrl.Trim());

            await _postRepo.InsertAsync(entity, autoSave: true);
            return MapPost(entity);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("BranchService:00032", $"Không thể đăng bài: {ex.Message}");
        }
    }

    // Cập nhật bài đăng
    public async Task<NewsfeedPostDto> UpdatePostAsync(Guid id, CreateUpdateNewsfeedPostDto input)
    {
        try
        {
            var entity = await _postRepo.FindAsync(id)
                ?? throw new AppBusinessException("BranchService:00033", "Không tìm thấy bài viết.");

            if (string.IsNullOrWhiteSpace(input.Title) || string.IsNullOrWhiteSpace(input.Content))
            {
                throw new AppBusinessException("BranchService:00034", "Vui lòng nhập tiêu đề và nội dung bài viết.");
            }

            var branchName = "Toàn chuỗi Seoul Garden";
            if (input.BranchId.HasValue && input.BranchId.Value != Guid.Empty)
            {
                var branch = await _branchRepo.FindAsync(input.BranchId.Value);
                if (branch != null)
                {
                    branchName = branch.Name;
                }
            }

            entity.BranchId = input.BranchId.HasValue && input.BranchId.Value != Guid.Empty ? input.BranchId.Value : null;
            entity.BranchName = branchName;
            entity.Category = string.IsNullOrWhiteSpace(input.Category) ? "Khuyến mãi" : input.Category.Trim();
            entity.Title = input.Title.Trim();
            entity.Content = input.Content.Trim();
            entity.MediaUrl = string.IsNullOrWhiteSpace(input.MediaUrl) ? null : input.MediaUrl.Trim();
            entity.MediaType = string.IsNullOrWhiteSpace(input.MediaUrl) ? null : (input.MediaType ?? "image");

            await _postRepo.UpdateAsync(entity, autoSave: true);
            return MapPost(entity);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("BranchService:00035", $"Không thể cập nhật bài viết: {ex.Message}");
        }
    }

    // Xóa bài đăng
    public async Task DeletePostAsync(Guid id)
    {
        try
        {
            var entity = await _postRepo.FindAsync(id)
                ?? throw new AppBusinessException("BranchService:00036", "Không tìm thấy bài viết.");

            await _postRepo.DeleteAsync(entity, autoSave: true);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("BranchService:00037", $"Không thể xóa bài viết: {ex.Message}");
        }
    }

    // Thích / bỏ thích bài viết
    public async Task<NewsfeedPostDto> ToggleLikeAsync(Guid id, bool liked)
    {
        try
        {
            var entity = await _postRepo.FindAsync(id)
                ?? throw new AppBusinessException("BranchService:00038", "Không tìm thấy bài viết.");

            entity.LikeCount = Math.Max(0, entity.LikeCount + (liked ? 1 : -1));
            await _postRepo.UpdateAsync(entity, autoSave: true);
            return MapPost(entity);
        }
        catch (AppBusinessException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppBusinessException("BranchService:00039", $"Không thể cập nhật lượt thích: {ex.Message}");
        }
    }

    private static NewsfeedPostDto MapPost(NewsfeedPost p) => new()
    {
        Id = p.Id,
        BranchId = p.BranchId,
        BranchName = p.BranchName,
        AuthorUserId = p.AuthorUserId,
        AuthorName = p.AuthorName,
        PublishedAt = p.CreationTime.ToLocalTime().ToString("HH:mm · dd/MM/yyyy"),
        Category = p.Category,
        Title = p.Title,
        Content = p.Content,
        MediaType = p.MediaType,
        MediaUrl = p.MediaUrl,
        Likes = p.LikeCount,
        Comments = p.CommentCount
    };
}
