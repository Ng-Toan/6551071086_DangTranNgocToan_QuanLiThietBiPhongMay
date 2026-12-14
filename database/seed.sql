-- Illustrative records for testing the four screens. Dates are local lab dates.
PRAGMA foreign_keys = ON;

BEGIN TRANSACTION;

INSERT INTO rooms (room_id, room_code, room_name, capacity, location, notes) VALUES
  (1, 'PM01', 'Phòng máy 1', 40, 'Tầng 2 - Khu A', 'Thực hành lập trình'),
  (2, 'PM02', 'Phòng máy 2', 36, 'Tầng 2 - Khu A', 'Thực hành và kiểm tra'),
  (3, 'LAB03', 'Lab điện tử', 25, 'Tầng 3 - Khu B', 'Thí nghiệm điện tử');

INSERT INTO devices (device_id, device_code, device_name, category, room_id, status, notes) VALUES
  (1, 'TB001', 'Máy tính 01', 'Máy tính', 1, 'available', 'Hoạt động tốt'),
  (2, 'TB002', 'Máy chiếu 01', 'Máy chiếu', 1, 'repairing', 'Đang sửa nguồn'),
  (3, 'TB003', 'Máy tính 02', 'Máy tính', 1, 'available', 'Đã thay cáp màn hình'),
  (4, 'TB004', 'Máy in 01', 'Máy in', 2, 'faulty', 'Kẹt giấy'),
  (5, 'TB005', 'Máy tính 03', 'Máy tính', 2, 'available', NULL),
  (6, 'TB006', 'Máy đo điện 01', 'Thiết bị đo', 3, 'available', NULL),
  (7, 'TB007', 'Máy chiếu 02', 'Máy chiếu', 3, 'available', NULL);

INSERT INTO repair_tickets
  (ticket_id, ticket_code, device_id, reported_on, fault_description, status,
   repair_started_on, repair_completed_on, repair_result) VALUES
  (1, 'BH001', 2, '2026-12-10', 'Máy chiếu không khởi động', 'repairing',
   '2026-12-11', NULL, NULL),
  (2, 'BH002', 4, '2026-12-12', 'Máy in thường xuyên kẹt giấy', 'reported',
   NULL, NULL, NULL),
  (3, 'BH003', 3, '2026-11-20', 'Màn hình mất tín hiệu', 'completed',
   '2026-11-20', '2026-11-21', 'Đã thay cáp màn hình');

INSERT INTO repair_events (ticket_id, occurred_at, event_type, details) VALUES
  (1, '2026-12-10 09:00:00', 'reported', 'Báo máy chiếu không khởi động'),
  (1, '2026-12-11 08:30:00', 'started', 'Bắt đầu kiểm tra nguồn máy chiếu'),
  (2, '2026-12-12 14:00:00', 'reported', 'Báo máy in kẹt giấy'),
  (3, '2026-11-20 10:00:00', 'reported', 'Báo màn hình mất tín hiệu'),
  (3, '2026-11-20 13:00:00', 'started', 'Kiểm tra cáp kết nối màn hình'),
  (3, '2026-11-21 09:00:00', 'completed', 'Đã thay cáp màn hình');

INSERT INTO usage_schedules
  (schedule_id, room_id, usage_date, shift, user_name, purpose, status, created_at) VALUES
  (1, 1, '2026-12-14', 'afternoon', 'Nguyễn Văn A', 'Thực hành C#', 'booked', '2026-12-10 10:00:00'),
  (2, 2, '2026-12-14', 'morning', 'Trần Thị B', 'Kiểm tra giữa kỳ', 'booked', '2026-12-11 09:00:00'),
  (3, 3, '2026-12-15', 'morning', 'Lê Văn C', 'Thí nghiệm mạch điện', 'booked', '2026-12-12 08:00:00'),
  (4, 1, '2026-12-15', 'morning', 'Phạm Văn D', 'Học nhóm', 'booked', '2026-12-12 13:00:00'),
  (5, 2, '2026-12-11', 'morning', 'Nguyễn Thị E', 'Thực hành tin học', 'completed', '2026-12-09 08:00:00'),
  (6, 1, '2026-12-16', 'evening', 'Võ Văn F', 'Sinh hoạt câu lạc bộ', 'cancelled', '2026-12-12 10:00:00'),
  (7, 1, '2026-12-16', 'evening', 'Trần Văn G', 'Thực hành bổ sung', 'booked', '2026-12-13 15:00:00');

INSERT INTO schedule_devices (schedule_id, device_id) VALUES
  (1, 1), (1, 3),
  (2, 5),
  (3, 6), (3, 7),
  (4, 1),
  (5, 5),
  (7, 3);

COMMIT;
