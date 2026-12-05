namespace RestaurantManagement.Shared.Contracts.Responses;

/// <summary>
/// Chuẩn phản hồi thống nhất cho toàn bộ API (luôn trả HTTP 200 kèm success/code/message/data).
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Code { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }

    // Tạo phản hồi thành công kèm dữ liệu trả về
    public static ApiResponse<T> Ok(T? data, string? message = null) => new()
    {
        Success = true,
        Code = null,
        Message = message,
        Data = data
    };

    // Tạo phản hồi thất bại theo chuẩn mã lỗi nghiệp vụ
    public static ApiResponse<T> Fail(string code, string message) => new()
    {
        Success = false,
        Code = code,
        Message = message,
        Data = default
    };
}

/// <summary>
/// Ngoại lệ nghiệp vụ mang mã lỗi chuẩn để tầng Controller bắt và trả về HTTP 200 theo ApiResponse.
/// </summary>
public class AppBusinessException : Exception
{
    public string Code { get; }

    public AppBusinessException(string code, string message) : base(message)
    {
        Code = code;
    }
}
