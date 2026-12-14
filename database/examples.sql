-- 1. Tổng quan: đếm phòng và tình trạng thiết bị.
SELECT (SELECT COUNT(*) FROM rooms) AS room_count,
       (SELECT COUNT(*) FROM devices) AS device_count,
       (SELECT COUNT(*) FROM devices WHERE status = 'faulty') AS faulty_count,
       (SELECT COUNT(*) FROM devices WHERE status = 'repairing') AS repairing_count;

-- 2. Phòng và thiết bị: danh sách thiết bị kèm tên phòng.
SELECT r.room_code, r.room_name, d.device_code, d.device_name,
       d.category, d.status, d.notes
FROM devices AS d
JOIN rooms AS r ON r.room_id = d.room_id
ORDER BY r.room_code, d.device_code;

-- 3. Báo hỏng và sửa chữa: danh sách phiếu.
SELECT t.ticket_code, d.device_code, d.device_name, r.room_code,
       t.reported_on, t.fault_description, t.status,
       t.repair_started_on, t.repair_completed_on, t.repair_result
FROM repair_tickets AS t
JOIN devices AS d ON d.device_id = t.device_id
JOIN rooms AS r ON r.room_id = d.room_id
ORDER BY t.reported_on DESC;

-- 3a. Nhật ký xử lý của phiếu BH001.
SELECT t.ticket_code, e.occurred_at, e.event_type, e.details
FROM repair_events AS e
JOIN repair_tickets AS t ON t.ticket_id = e.ticket_id
WHERE t.ticket_code = 'BH001'
ORDER BY e.occurred_at;

-- 4. Lịch sử dụng phòng và số thiết bị trong từng lịch.
SELECT room_code, usage_date, shift, user_name, purpose, device_count, status
FROM v_schedule_summary
ORDER BY usage_date, room_code, shift;

-- 4a. Thiết bị dự kiến dùng trong lịch số 1.
SELECT s.schedule_id, d.device_code, d.device_name
FROM schedule_devices AS sd
JOIN usage_schedules AS s ON s.schedule_id = sd.schedule_id
JOIN devices AS d ON d.device_id = sd.device_id
WHERE s.schedule_id = 1
ORDER BY d.device_code;

-- Lịch đang đặt có thiết bị cần điều chỉnh (dữ liệu mẫu hiện trả về 0 dòng).
SELECT * FROM v_schedule_device_conflicts;
