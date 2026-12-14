# Cơ sở dữ liệu SQLite

Mở `lab_manager.db` bằng công cụ xem SQLite để xem dữ liệu mẫu. File này được tạo từ `schema.sql` và `seed.sql`.

## Quan hệ các bảng

```text
rooms (phòng)
  ├── devices (thiết bị)
  │     └── repair_tickets (phiếu báo hỏng/sửa chữa)
  │            └── repair_events (nhật ký xử lý)
  └── usage_schedules (lịch sử dụng phòng)
         └── schedule_devices (thiết bị dự kiến dùng trong lịch)
                └── devices
```

| Bảng | Dữ liệu chính | Màn hình |
| --- | --- | --- |
| `rooms` | Mã, tên, sức chứa, vị trí | Phòng & thiết bị |
| `devices` | Mã, tên, loại, phòng, tình trạng, ghi chú | Phòng & thiết bị, Tổng quan |
| `repair_tickets` | Thiết bị, ngày báo, mô tả lỗi, trạng thái, ngày sửa, kết quả | Báo hỏng & sửa chữa |
| `repair_events` | Các bước xử lý của một phiếu | Báo hỏng & sửa chữa |
| `usage_schedules` | Phòng, ngày, ca, người dùng, mục đích, trạng thái | Lịch sử dụng phòng, Tổng quan |
| `schedule_devices` | Danh sách thiết bị gắn với từng lịch | Lịch sử dụng phòng |

`v_schedule_summary` tổng hợp số thiết bị theo lịch. `v_schedule_device_conflicts` liệt kê lịch đã đặt cần điều chỉnh nếu thiết bị được chuyển phòng hoặc chuyển sang trạng thái không sẵn sàng sau khi đặt lịch.

## Mã trạng thái

- Thiết bị: `available` = sẵn sàng; `faulty` = báo hỏng; `repairing` = đang sửa; `retired` = ngừng sử dụng.
- Phiếu sửa: `reported` = đã báo; `repairing` = đang sửa; `completed` = đã sửa.
- Lịch phòng: `booked` = đã đặt; `completed` = đã sử dụng; `cancelled` = đã hủy.
- Ca: `morning` = sáng; `afternoon` = chiều; `evening` = tối.
- Ngày lưu dạng `YYYY-MM-DD`; thời điểm lưu dạng `YYYY-MM-DD HH:MM:SS`.

## Quy tắc đã đặt trong SQLite

1. Mã phòng, mã thiết bị và mã phiếu sửa không trùng nhau; khóa ngoại giữ quan hệ giữa các bảng.
2. Một phòng chỉ có một lịch **chưa hủy** trong cùng ngày và ca. Hủy lịch thì có thể đặt lại ca đó.
3. Một thiết bị chỉ có tối đa một phiếu sửa chưa hoàn thành.
4. Khi thêm thiết bị vào lịch, thiết bị phải ở cùng phòng và có trạng thái `available`. Thiết bị đang sửa hoặc báo hỏng bị từ chối.
5. Phiếu hoàn thành phải có ngày bắt đầu, ngày hoàn thành và kết quả sửa chữa.

Ứng dụng sẽ cần kiểm tra `v_schedule_device_conflicts` khi tình trạng thiết bị thay đổi, rồi thông báo người dùng điều chỉnh các lịch tương lai liên quan. Mỗi kết nối SQLite của ứng dụng cần bật `PRAGMA foreign_keys = ON`.

## Dữ liệu mẫu

Có 3 phòng, 7 thiết bị, 3 phiếu sửa, 6 sự kiện xử lý và 7 lịch. `TB002` đang sửa và `TB004` báo hỏng nên không nằm trong danh sách thiết bị của lịch nào. Hai lịch ngày `2026-12-16`, ca tối tại `PM01` minh họa một lịch bị hủy và một lịch đặt lại.

Các câu `SELECT` để kiểm tra từng màn hình nằm trong [`examples.sql`](examples.sql). Chạy từng câu trong trình xem SQLite; các câu này chỉ đọc dữ liệu.

## Tạo lại file `.db`

Trên Windows, tại thư mục gốc project, chạy:

```powershell
.\database\build.ps1
```

Script không ghi đè file đã có để tránh mất dữ liệu. Nếu muốn dựng một bản kiểm tra mới, dùng đường dẫn khác:

```powershell
.\database\build.ps1 -OutputPath .\database\kiem_tra.db
```

Script xác nhận dữ liệu mẫu, khóa ngoại, tính toàn vẹn, và thử các trường hợp đặt trùng ca, chọn máy đang sửa, chọn máy sai phòng. File `kiem_tra.db` chỉ là bản tạm để kiểm tra, không cần nộp. `build.ps1` dùng thư viện SQLite có sẵn trên Windows; khi nối với WinForms sau này có thể dùng thư viện SQLite của .NET.
