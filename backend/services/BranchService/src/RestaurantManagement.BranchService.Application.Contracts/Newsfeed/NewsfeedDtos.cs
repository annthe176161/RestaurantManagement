namespace RestaurantManagement.BranchService.Newsfeed;

/// <summary>
/// DTO một bài đăng trên bảng tin Newsfeed.
/// </summary>
public class NewsfeedPostDto
{
    public Guid Id { get; set; }
    public Guid? BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string AuthorUserId { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string PublishedAt { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? MediaType { get; set; }
    public string? MediaUrl { get; set; }
    public int Likes { get; set; }
    public int Comments { get; set; }
}

/// <summary>
/// DTO tạo hoặc cập nhật bài đăng Newsfeed.
/// </summary>
public class CreateUpdateNewsfeedPostDto
{
    public Guid? BranchId { get; set; }
    public string AuthorUserId { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string Category { get; set; } = "Khuyến mãi";
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? MediaType { get; set; }
    public string? MediaUrl { get; set; }
}
