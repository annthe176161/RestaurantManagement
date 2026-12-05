using RestaurantManagement.EmployeeService.Entities;
using RestaurantManagement.Shared.Contracts.Enums;

namespace RestaurantManagement.EmployeeService.Common;

/// <summary>
/// Các hàm tiện ích dùng chung trong tầng Application của EmployeeService.
/// </summary>
public static class EmployeeDomainHelper
{
    public static readonly Guid DefaultBranchId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    // Kiểm tra nhân sự hưởng lương tháng hay lương giờ
    public static bool IsMonthlyEmployee(Employee e) =>
        e.BaseSalary > 0 || (e.HourlyRate <= 0 && e.Position == StaffPosition.BranchManager);

    // Chuyển mã vị trí sang nhãn tiếng Việt
    public static string GetPositionLabel(StaffPosition pos) => pos switch
    {
        StaffPosition.BranchManager => "Quản lý",
        StaffPosition.FrontStaff => "Phục vụ",
        StaffPosition.KitchenStaff => "Bếp",
        _ => pos.ToString()
    };

    // Chuyển thứ trong tuần sang tiếng Việt
    public static string GetDayOfWeekLabel(DayOfWeek day) => day switch
    {
        DayOfWeek.Monday => "Thứ 2",
        DayOfWeek.Tuesday => "Thứ 3",
        DayOfWeek.Wednesday => "Thứ 4",
        DayOfWeek.Thursday => "Thứ 5",
        DayOfWeek.Friday => "Thứ 6",
        DayOfWeek.Saturday => "Thứ 7",
        DayOfWeek.Sunday => "Chủ nhật",
        _ => day.ToString()
    };

    // Định dạng TimeSpan sang HH:mm
    public static string FormatTime(TimeSpan time) => $"{time.Hours:D2}:{time.Minutes:D2}";

    // Làm tròn giờ chấm công về mốc chẵn (:00) hoặc rưỡi (:30) gần nhất
    public static TimeSpan RoundToHalfHour(TimeSpan time)
    {
        var totalHalfHours = (int)Math.Round(time.TotalMinutes / 30.0, MidpointRounding.AwayFromZero);
        var minutes = Math.Clamp(totalHalfHours * 30, 0, 23 * 60 + 30);
        return TimeSpan.FromMinutes(minutes);
    }

    // Xác định ngày Thứ 2 đầu tuần của một ngày bất kỳ
    public static DateTime ParseMonday(string? weekStart)
    {
        var baseDate = DateTime.TryParse(weekStart, out var parsed) ? parsed.Date : DateTime.Today;
        var diff = (7 + (baseDate.DayOfWeek - DayOfWeek.Monday)) % 7;
        return baseDate.AddDays(-diff);
    }

    // Kiểm tra ghi chú có phải nghỉ nửa ngày / 1 buổi không
    public static bool IsHalfDayOffNote(string? note) =>
        !string.IsNullOrWhiteSpace(note) &&
        (note.Contains("Nghỉ 1 buổi", StringComparison.OrdinalIgnoreCase) ||
         note.Contains("Nghỉ nửa ngày", StringComparison.OrdinalIgnoreCase));
}
