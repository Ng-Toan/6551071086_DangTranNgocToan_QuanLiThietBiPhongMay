using Microsoft.Data.Sqlite;
using QuanLiThietBiPhongMay.Models;

namespace QuanLiThietBiPhongMay.Data;

// All SQL and SQLite connections are kept here, away from the WinForms controls.
public sealed class LabRepository(string databasePath)
{
    private SqliteConnection Open() => DatabaseStore.Open(databasePath);

    private static SqliteCommand Command(
        SqliteConnection connection, string sql, SqliteTransaction? transaction = null,
        params (string Name, object? Value)[] parameters)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Transaction = transaction;
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return command;
    }

    private List<T> Query<T>(
        string sql, Func<SqliteDataReader, T> map,
        params (string Name, object? Value)[] parameters)
    {
        using var connection = Open();
        using var command = Command(connection, sql, null, parameters);
        using var reader = command.ExecuteReader();
        var result = new List<T>();
        while (reader.Read()) result.Add(map(reader));
        return result;
    }

    private static string? NullableText(SqliteDataReader reader, int index) =>
        reader.IsDBNull(index) ? null : reader.GetString(index);

    private static int LastInsertId(SqliteConnection connection, SqliteTransaction? transaction = null)
    {
        using var command = Command(connection, "SELECT last_insert_rowid();", transaction);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public List<Room> GetRooms() => Query(
        "SELECT room_id, room_code, room_name, capacity, location, notes FROM rooms ORDER BY room_id;",
        r => new Room(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetInt32(3),
                      NullableText(r, 4), NullableText(r, 5)));

    public int SaveRoom(Room room)
    {
        using var connection = Open();
        if (room.Id == 0)
        {
            using var insert = Command(connection,
                "INSERT INTO rooms(room_code, room_name, capacity, location, notes) " +
                "VALUES (@code, @name, @capacity, @location, @notes);", null,
                ("@code", room.Code), ("@name", room.Name), ("@capacity", room.Capacity),
                ("@location", room.Location), ("@notes", room.Notes));
            insert.ExecuteNonQuery();
            return LastInsertId(connection);
        }

        using var update = Command(connection,
            "UPDATE rooms SET room_code=@code, room_name=@name, capacity=@capacity, " +
            "location=@location, notes=@notes WHERE room_id=@id;", null,
            ("@code", room.Code), ("@name", room.Name), ("@capacity", room.Capacity),
            ("@location", room.Location), ("@notes", room.Notes), ("@id", room.Id));
        if (update.ExecuteNonQuery() == 0) throw new InvalidOperationException("Không tìm thấy phòng cần sửa.");
        return room.Id;
    }

    public void DeleteRoom(int id)
    {
        using var connection = Open();
        using var command = Command(connection, "DELETE FROM rooms WHERE room_id=@id;", null, ("@id", id));
        if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("Không tìm thấy phòng cần xóa.");
    }

    public List<Device> GetDevices() => Query(
        "SELECT d.device_id, d.device_code, d.device_name, d.category, d.room_id, " +
        "r.room_code, d.status, d.notes FROM devices d " +
        "JOIN rooms r ON r.room_id=d.room_id ORDER BY r.room_id, d.device_id;",
        r => new Device(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3),
                        r.GetInt32(4), r.GetString(5), r.GetString(6), NullableText(r, 7)));

    public int SaveDevice(Device device)
    {
        using var connection = Open();
        if (device.Id == 0)
        {
            using var insert = Command(connection,
                "INSERT INTO devices(device_code, device_name, category, room_id, status, notes) " +
                "VALUES (@code, @name, @category, @room, @status, @notes);", null,
                ("@code", device.Code), ("@name", device.Name), ("@category", device.Category),
                ("@room", device.RoomId), ("@status", device.Status), ("@notes", device.Notes));
            insert.ExecuteNonQuery();
            return LastInsertId(connection);
        }

        using var update = Command(connection,
            "UPDATE devices SET device_code=@code, device_name=@name, category=@category, " +
            "room_id=@room, status=@status, notes=@notes WHERE device_id=@id;", null,
            ("@code", device.Code), ("@name", device.Name), ("@category", device.Category),
            ("@room", device.RoomId), ("@status", device.Status), ("@notes", device.Notes),
            ("@id", device.Id));
        if (update.ExecuteNonQuery() == 0) throw new InvalidOperationException("Không tìm thấy thiết bị cần sửa.");
        return device.Id;
    }

    public void DeleteDevice(int id)
    {
        using var connection = Open();
        using var command = Command(connection, "DELETE FROM devices WHERE device_id=@id;", null, ("@id", id));
        if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException("Không tìm thấy thiết bị cần xóa.");
    }

    public List<RepairTicket> GetTickets() => Query(
        "SELECT t.ticket_id, t.ticket_code, t.device_id, d.device_code, d.device_name, " +
        "r.room_code, t.reported_on, t.fault_description, t.status, " +
        "t.repair_started_on, t.repair_completed_on, t.repair_result " +
        "FROM repair_tickets t JOIN devices d ON d.device_id=t.device_id " +
        "JOIN rooms r ON r.room_id=d.room_id ORDER BY t.reported_on DESC, t.ticket_id DESC;",
        r => new RepairTicket(r.GetInt32(0), r.GetString(1), r.GetInt32(2), r.GetString(3),
                              r.GetString(4), r.GetString(5), r.GetString(6), r.GetString(7),
                              r.GetString(8), NullableText(r, 9), NullableText(r, 10), NullableText(r, 11)));

    public List<RepairEvent> GetRepairEvents(int ticketId) => Query(
        "SELECT event_id, ticket_id, occurred_at, event_type, details " +
        "FROM repair_events WHERE ticket_id=@id ORDER BY occurred_at, event_id;",
        r => new RepairEvent(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetString(3), r.GetString(4)),
        ("@id", ticketId));

    public int CreateTicket(int deviceId, string reportedOn, string fault)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        using var nextCommand = Command(connection,
            "SELECT COALESCE(MAX(ticket_id), 0) + 1 FROM repair_tickets;", transaction);
        int next = Convert.ToInt32(nextCommand.ExecuteScalar());
        string code = $"BH{next:000}";
        using var insert = Command(connection,
            "INSERT INTO repair_tickets(ticket_code, device_id, reported_on, fault_description) " +
            "VALUES (@code, @device, @date, @fault);", transaction,
            ("@code", code), ("@device", deviceId), ("@date", reportedOn), ("@fault", fault));
        insert.ExecuteNonQuery();
        int ticketId = LastInsertId(connection, transaction);
        using var markFaulty = Command(connection,
            "UPDATE devices SET status='faulty' WHERE device_id=@id;", transaction, ("@id", deviceId));
        markFaulty.ExecuteNonQuery();
        AddRepairEvent(connection, transaction, ticketId, "reported", fault);
        transaction.Commit();
        return ticketId;
    }

    public void StartRepair(int ticketId, int deviceId, string startedOn)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        using var update = Command(connection,
            "UPDATE repair_tickets SET status='repairing', repair_started_on=@date " +
            "WHERE ticket_id=@id AND device_id=@device AND status='reported';", transaction,
            ("@date", startedOn), ("@id", ticketId), ("@device", deviceId));
        if (update.ExecuteNonQuery() != 1) throw new InvalidOperationException("Phiếu này không còn ở trạng thái đã báo.");
        using var markRepairing = Command(connection,
            "UPDATE devices SET status='repairing' WHERE device_id=@id;", transaction, ("@id", deviceId));
        markRepairing.ExecuteNonQuery();
        AddRepairEvent(connection, transaction, ticketId, "started", "Bắt đầu sửa chữa");
        transaction.Commit();
    }

    public void CompleteRepair(int ticketId, int deviceId, string completedOn, string result)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        using var update = Command(connection,
            "UPDATE repair_tickets SET status='completed', repair_completed_on=@date, repair_result=@result " +
            "WHERE ticket_id=@id AND device_id=@device AND status='repairing';", transaction,
            ("@date", completedOn), ("@result", result), ("@id", ticketId), ("@device", deviceId));
        if (update.ExecuteNonQuery() != 1) throw new InvalidOperationException("Phiếu này không còn ở trạng thái đang sửa.");
        using var markAvailable = Command(connection,
            "UPDATE devices SET status='available' WHERE device_id=@id;", transaction, ("@id", deviceId));
        markAvailable.ExecuteNonQuery();
        AddRepairEvent(connection, transaction, ticketId, "completed", result);
        transaction.Commit();
    }

    private static void AddRepairEvent(
        SqliteConnection connection, SqliteTransaction transaction,
        int ticketId, string type, string details)
    {
        using var command = Command(connection,
            "INSERT INTO repair_events(ticket_id, occurred_at, event_type, details) " +
            "VALUES (@ticket, @time, @type, @details);", transaction,
            ("@ticket", ticketId), ("@time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
            ("@type", type), ("@details", details));
        command.ExecuteNonQuery();
    }

    public List<UsageSchedule> GetSchedules() => Query(
        "SELECT s.schedule_id, s.room_id, r.room_code, s.usage_date, s.shift, " +
        "s.user_name, s.purpose, s.status, COUNT(sd.device_id) " +
        "FROM usage_schedules s JOIN rooms r ON r.room_id=s.room_id " +
        "LEFT JOIN schedule_devices sd ON sd.schedule_id=s.schedule_id " +
        "GROUP BY s.schedule_id ORDER BY s.usage_date DESC, s.schedule_id DESC;",
        r => new UsageSchedule(r.GetInt32(0), r.GetInt32(1), r.GetString(2), r.GetString(3),
                               r.GetString(4), r.GetString(5), r.GetString(6), r.GetString(7),
                               r.GetInt32(8)));

    public List<int> GetScheduleDeviceIds(int scheduleId) => Query(
        "SELECT device_id FROM schedule_devices WHERE schedule_id=@id ORDER BY device_id;",
        r => r.GetInt32(0), ("@id", scheduleId));

    public int SaveSchedule(ScheduleInput schedule)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();
        int id = schedule.Id;
        if (id == 0)
        {
            using var insert = Command(connection,
                "INSERT INTO usage_schedules(room_id, usage_date, shift, user_name, purpose) " +
                "VALUES (@room, @date, @shift, @user, @purpose);", transaction,
                ("@room", schedule.RoomId), ("@date", schedule.UsageDate),
                ("@shift", schedule.Shift), ("@user", schedule.UserName), ("@purpose", schedule.Purpose));
            insert.ExecuteNonQuery();
            id = LastInsertId(connection, transaction);
        }
        else
        {
            using var update = Command(connection,
                "UPDATE usage_schedules SET room_id=@room, usage_date=@date, shift=@shift, " +
                "user_name=@user, purpose=@purpose WHERE schedule_id=@id AND status='booked';", transaction,
                ("@room", schedule.RoomId), ("@date", schedule.UsageDate),
                ("@shift", schedule.Shift), ("@user", schedule.UserName),
                ("@purpose", schedule.Purpose), ("@id", id));
            if (update.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("Chỉ có thể sửa lịch đang được đặt.");
            using var remove = Command(connection,
                "DELETE FROM schedule_devices WHERE schedule_id=@id;", transaction, ("@id", id));
            remove.ExecuteNonQuery();
        }

        foreach (int deviceId in schedule.DeviceIds.Distinct())
        {
            using var link = Command(connection,
                "INSERT INTO schedule_devices(schedule_id, device_id) VALUES (@schedule, @device);", transaction,
                ("@schedule", id), ("@device", deviceId));
            link.ExecuteNonQuery();
        }
        transaction.Commit();
        return id;
    }

    public void CancelSchedule(int id)
    {
        using var connection = Open();
        using var command = Command(connection,
            "UPDATE usage_schedules SET status='cancelled' WHERE schedule_id=@id AND status='booked';",
            null, ("@id", id));
        if (command.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("Chỉ có thể hủy lịch đang được đặt.");
    }

    public OverviewCounts GetOverviewCounts() => Query(
        "SELECT (SELECT COUNT(*) FROM rooms), (SELECT COUNT(*) FROM devices), " +
        "(SELECT COUNT(*) FROM devices WHERE status='faulty'), " +
        "(SELECT COUNT(*) FROM devices WHERE status='repairing');",
        r => new OverviewCounts(r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetInt32(3)))[0];

    public List<ScheduleConflict> GetScheduleConflicts() => Query(
        "SELECT schedule_id, room_code, usage_date, shift, device_code, device_name, device_status " +
        "FROM v_schedule_device_conflicts ORDER BY usage_date, room_code;",
        r => new ScheduleConflict(r.GetInt32(0), r.GetString(1), r.GetString(2),
                                  r.GetString(3), r.GetString(4), r.GetString(5), r.GetString(6)));
}
