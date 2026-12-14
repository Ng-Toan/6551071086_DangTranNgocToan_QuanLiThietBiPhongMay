namespace QuanLiThietBiPhongMay.Models;

public sealed record Room(int Id, string Code, string Name, int Capacity, string? Location, string? Notes);

public sealed record Device(
    int Id, string Code, string Name, string Category, int RoomId,
    string RoomCode, string Status, string? Notes);

public sealed record RepairTicket(
    int Id, string Code, int DeviceId, string DeviceCode, string DeviceName,
    string RoomCode, string ReportedOn, string FaultDescription, string Status,
    string? StartedOn, string? CompletedOn, string? Result);

public sealed record RepairEvent(int Id, int TicketId, string OccurredAt, string EventType, string Details);

public sealed record UsageSchedule(
    int Id, int RoomId, string RoomCode, string UsageDate, string Shift,
    string UserName, string Purpose, string Status, int DeviceCount);

public sealed record ScheduleInput(
    int Id, int RoomId, string UsageDate, string Shift,
    string UserName, string Purpose, IReadOnlyList<int> DeviceIds);

public sealed record OverviewCounts(int Rooms, int Devices, int Faulty, int Repairing);

public sealed record ScheduleConflict(
    int ScheduleId, string RoomCode, string UsageDate, string Shift,
    string DeviceCode, string DeviceName, string DeviceStatus);
