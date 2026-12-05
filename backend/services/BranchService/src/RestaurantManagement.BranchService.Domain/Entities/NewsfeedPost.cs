using Volo.Abp.Domain.Entities.Auditing;

namespace RestaurantManagement.BranchService.Entities;

/// <summary>
/// Bài đăng bảng tin (Newsfeed) của toàn chuỗi hoặc từng cơ sở cụ thể.
/// </summary>
public class NewsfeedPost : FullAuditedAggregateRoot<Guid>
{
    // Id cơ sở (null nếu bài đăng áp dụng cho toàn chuỗi)
    public Guid? BranchId { get; set; }

    // Tên hiển thị cơ sở (hoặc "Toàn chuỗi Seoul Garden")
    public string BranchName { get; set; } = string.Empty;

    // Mã định danh người đăng
    public string AuthorUserId { get; set; } = string.Empty;

    // Tên hiển thị người đăng
    public string AuthorName { get; set; } = string.Empty;

    // Chủ đề bài viết: Khuyến mãi, Món mới, Sự kiện
    public string Category { get; set; } = "Khuyến mãi";

    // Tiêu đề bài viết
    public string Title { get; set; } = string.Empty;

    // Nội dung chi tiết bài viết
    public string Content { get; set; } = string.Empty;

    // Loại media đính kèm (image hoặc video)
    public string? MediaType { get; set; }

    // Đường dẫn ảnh hoặc video
    public string? MediaUrl { get; set; }

    // Số lượt thích
    public int LikeCount { get; set; }

    // Số lượt bình luận
    public int CommentCount { get; set; }

    // Trạng thái xuất bản
    public bool IsPublished { get; set; } = true;

    protected NewsfeedPost() { }

    public NewsfeedPost(
        Guid id,
        Guid? branchId,
        string branchName,
        string authorUserId,
        string authorName,
        string category,
        string title,
        string content,
        string? mediaType = null,
        string? mediaUrl = null)
        : base(id)
    {
        BranchId = branchId;
        BranchName = branchName;
        AuthorUserId = authorUserId;
        AuthorName = authorName;
        Category = category;
        Title = title;
        Content = content;
        MediaType = mediaType;
        MediaUrl = mediaUrl;
        IsPublished = true;
    }
}
