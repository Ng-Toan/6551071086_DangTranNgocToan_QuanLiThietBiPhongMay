using System.Globalization;
using QuanLiThietBiPhongMay.Data;
using QuanLiThietBiPhongMay.Models;

namespace QuanLiThietBiPhongMay.Services;

// Business rules shared by the screens. The database repeats the critical constraints.
public sealed class LabService(LabRepository repository)
{
    public List<Room> GetRooms() => repository.GetRooms();
    public List<Device> GetDevices() => repository.GetDevices();
    public List<RepairTicket> GetTickets() => repository.GetTickets();
    public List<RepairEvent> GetRepairEvents(int ticketId) => repository.GetRepairEvents(ticketId);
    public List<UsageSchedule> GetSchedules() => repository.GetSchedules();
    public List<int> GetScheduleDeviceIds(int scheduleId) => repository.GetScheduleDeviceIds(scheduleId);
    public OverviewCounts GetOverviewCounts() => repository.GetOverviewCounts();
    public List<ScheduleConflict> GetScheduleConflicts()
    {
        string today = Iso(DateOnly.FromDateTime(DateTime.Today));
        return repository.GetScheduleConflicts()
            .Where(c => string.CompareOrdinal(c.UsageDate, today) >= 0).ToList();
    }

    public int SaveRoom(Room room)
    {
        room = room with { Code = room.Code.Trim().ToUpperInvariant(), Name = room.Name.Trim() };
        Require(room.Code.Length > 0, "Hãy nhập mã phòng.");
        Require(room.Name.Length > 0, "Hãy nhập tên phòng.");
        Require(room.Capacity > 0, "Sức chứa phải lớn hơn 0.");
        return repository.SaveRoom(room);
    }

    public void DeleteRoom(int id) => repository.DeleteRoom(id);

    public int SaveDevice(Device device)
    {
        device = device with
        {
            Code = device.Code.Trim().ToUpperInvariant(),
            Name = device.Name.Trim(),
            Category = device.Category.Trim()
        };
        Require(device.Code.Length > 0, "Hãy nhập mã thiết bị.");
        Require(device.Name.Length > 0, "Hãy nhập tên thiết bị.");
        Require(device.Category.Length > 0, "Hãy nhập loại thiết bị.");
        Require(GetRooms().Any(r => r.Id == device.RoomId), "Hãy chọn phòng của thiết bị.");
        Require(new[] { "available", "faulty", "repairing", "retired" }.Contains(device.Status),
                "Trạng thái thiết bị không hợp lệ.");

        var openTicket = GetTickets().FirstOrDefault(t => t.DeviceId == device.Id && t.Status != "completed");
        if (openTicket is not null)
        {
            string required = openTicket.Status == "repairing" ? "repairing" : "faulty";
            Require(device.Status == required,
                    "Thiết bị đang có phiếu chưa hoàn thành. Hãy đổi trạng thái qua màn hình sửa chữa.");
        }
        else if (device.Status == "repairing")
        {
            throw new InvalidOperationException("Hãy lập phiếu và bắt đầu sửa để chuyển thiết bị sang đang sửa.");
        }
        return repository.SaveDevice(device);
    }

    public void DeleteDevice(int id) => repository.DeleteDevice(id);

    public int CreateTicket(int deviceId, DateOnly reportedOn, string fault)
    {
        var device = GetDevices().FirstOrDefault(d => d.Id == deviceId)
            ?? throw new InvalidOperationException("Hãy chọn thiết bị cần báo hỏng.");
        Require(!string.IsNullOrWhiteSpace(fault), "Hãy mô tả lỗi thiết bị.");
        Require(device.Status != "retired" && device.Status != "repairing",
                "Thiết bị đã ngừng sử dụng hoặc đang sửa.");
        Require(!GetTickets().Any(t => t.DeviceId == deviceId && t.Status != "completed"),
                "Thiết bị đã có phiếu báo hỏng chưa hoàn thành.");
        return repository.CreateTicket(deviceId, Iso(reportedOn), fault.Trim());
    }

    public void StartRepair(int ticketId, DateOnly startedOn)
    {
        var ticket = GetTickets().FirstOrDefault(t => t.Id == ticketId)
            ?? throw new InvalidOperationException("Không tìm thấy phiếu sửa chữa.");
        Require(ticket.Status == "reported", "Chỉ có thể bắt đầu sửa phiếu mới báo hỏng.");
        Require(string.CompareOrdinal(Iso(startedOn), ticket.ReportedOn) >= 0,
                "Ngày bắt đầu không thể trước ngày báo.");
        repository.StartRepair(ticket.Id, ticket.DeviceId, Iso(startedOn));
    }

    public void CompleteRepair(int ticketId, DateOnly completedOn, string result)
    {
        var ticket = GetTickets().FirstOrDefault(t => t.Id == ticketId)
            ?? throw new InvalidOperationException("Không tìm thấy phiếu sửa chữa.");
        Require(ticket.Status == "repairing", "Chỉ có thể hoàn thành phiếu đang sửa.");
        Require(!string.IsNullOrWhiteSpace(result), "Hãy nhập kết quả sửa chữa.");
        Require(string.CompareOrdinal(Iso(completedOn), ticket.StartedOn) >= 0,
                "Ngày hoàn thành không thể trước ngày bắt đầu sửa.");
        repository.CompleteRepair(ticket.Id, ticket.DeviceId, Iso(completedOn), result.Trim());
    }

    public int SaveSchedule(ScheduleInput input)
    {
        Require(DateOnly.TryParseExact(input.UsageDate, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out _), "Ngày sử dụng không hợp lệ.");
        Require(GetRooms().Any(r => r.Id == input.RoomId), "Hãy chọn phòng.");
        Require(new[] { "morning", "afternoon", "evening" }.Contains(input.Shift), "Hãy chọn ca.");
        Require(!string.IsNullOrWhiteSpace(input.UserName), "Hãy nhập người sử dụng.");
        Require(!string.IsNullOrWhiteSpace(input.Purpose), "Hãy nhập mục đích sử dụng.");

        bool occupied = GetSchedules().Any(s => s.Id != input.Id && s.RoomId == input.RoomId
            && s.UsageDate == input.UsageDate && s.Shift == input.Shift && s.Status != "cancelled");
        Require(!occupied, "Phòng đã có lịch trong ngày và ca này.");

        var devices = GetDevices().ToDictionary(d => d.Id);
        foreach (int id in input.DeviceIds)
        {
            Require(devices.TryGetValue(id, out var device), "Có thiết bị không tồn tại.");
            Require(device!.RoomId == input.RoomId, "Thiết bị dự kiến dùng phải thuộc phòng được chọn.");
            Require(device.Status == "available", "Máy đang sửa, báo hỏng hoặc ngừng sử dụng không thể xếp dùng.");
        }
        return repository.SaveSchedule(input with
        {
            UserName = input.UserName.Trim(),
            Purpose = input.Purpose.Trim()
        });
    }

    public void CancelSchedule(int id) => repository.CancelSchedule(id);

    private static string Iso(DateOnly date) => date.ToString("yyyy-MM-dd");

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
