using System.Globalization;
using Microsoft.Data.Sqlite;
using QuanLiThietBiPhongMay.Services;

namespace QuanLiThietBiPhongMay;

internal interface ILabPage
{
    LabService? Service { get; set; }
    void RefreshData();
}

internal sealed record ComboItem<T>(T Value, string Label)
{
    public override string ToString() => Label;
}

internal static class UiFormat
{
    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

    public static string Date(string iso) =>
        DateOnly.ParseExact(iso, "yyyy-MM-dd", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy");

    public static DateOnly ParseDate(string text)
    {
        if (DateOnly.TryParseExact(text.Trim(), ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd"],
            Vietnamese, DateTimeStyles.None, out var date)) return date;
        throw new InvalidOperationException("Ngày phải theo dạng dd/MM/yyyy, ví dụ 14/12/2026.");
    }

    public static bool TryParseDate(string text, out DateOnly date) =>
        DateOnly.TryParseExact(text.Trim(), ["dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd"],
            Vietnamese, DateTimeStyles.None, out date);

    public static string DeviceStatus(string value) => value switch
    {
        "available" => "Sẵn sàng", "faulty" => "Báo hỏng",
        "repairing" => "Đang sửa", "retired" => "Ngừng sử dụng", _ => value
    };

    public static string TicketStatus(string value) => value switch
    {
        "reported" => "Đã báo", "repairing" => "Đang sửa", "completed" => "Đã sửa", _ => value
    };

    public static string ScheduleStatus(string value) => value switch
    {
        "booked" => "Đã đặt", "completed" => "Đã sử dụng", "cancelled" => "Đã hủy", _ => value
    };

    public static string Shift(string value) => value switch
    {
        "morning" => "Sáng", "afternoon" => "Chiều", "evening" => "Tối", _ => value
    };
}

internal static class UiAction
{
    public static void Run(IWin32Window owner, Action action)
    {
        try { action(); }
        catch (InvalidOperationException ex) { MessageBox.Show(owner, ex.Message, "Không thể thực hiện"); }
        catch (SqliteException ex) { MessageBox.Show(owner, ExplainSqlite(ex), "Không thể lưu dữ liệu"); }
        catch (IOException ex) { MessageBox.Show(owner, ex.Message, "Lỗi truy cập dữ liệu"); }
    }

    private static string ExplainSqlite(SqliteException ex)
    {
        string message = ex.Message;
        if (message.Contains("usage_schedules.room_id") && message.Contains("usage_schedules.shift"))
            return "Phòng đã có lịch trong ngày và ca này.";
        if (message.Contains("devices.device_code")) return "Mã thiết bị đã tồn tại.";
        if (message.Contains("rooms.room_code")) return "Mã phòng đã tồn tại.";
        if (message.Contains("FOREIGN KEY constraint failed"))
            return "Dữ liệu này đang được sử dụng ở màn hình khác nên chưa thể xóa.";
        if (message.Contains("Device is not available"))
            return "Máy đang sửa, báo hỏng hoặc ngừng sử dụng không thể xếp dùng.";
        if (message.Contains("Device belongs to another room"))
            return "Thiết bị không thuộc phòng được chọn.";
        return "SQLite từ chối thao tác: " + message;
    }
}
