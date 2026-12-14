## Quản lý thiết bị phòng máy / phòng lab

Ứng dụng desktop C# WinForms phục vụ quản lý phòng máy, thiết bị và lịch sử dụng phòng lab.

## Thông tin sinh viên

- **Họ và tên:** Đặng Trần Ngọc Toàn
- **MSSV:** 6551071086
- **Đề tài:** ĐT27 — Quản lý thiết bị phòng máy / phòng lab

## Chức năng

1. Quản lý danh sách phòng máy/phòng lab.
2. Quản lý máy và thiết bị thuộc từng phòng.
3. Ghi nhận báo hỏng, sửa chữa và lịch sử xử lý thiết bị.
4. Lập và quản lý lịch sử dụng phòng theo ngày, ca.
5. Tra cứu tình trạng thiết bị và xem thông tin tổng quan.

Ứng dụng xử lý hai quy tắc nghiệp vụ chính: **máy đang sửa không được xếp dùng** và **một phòng không được đặt trùng ca trong cùng ngày**. Dữ liệu lưu bằng SQLite, không mất khi đóng ứng dụng.

## Bốn màn hình giao diện

- Tổng quan
- Phòng & thiết bị
- Báo hỏng & sửa chữa
- Lịch sử dụng phòng

Các màn hình đọc dữ liệu SQLite khi được mở từ menu bên trái. Có thể thêm/sửa/xóa phòng và thiết bị; lập phiếu báo hỏng, bắt đầu và hoàn thành sửa chữa; tạo/sửa/hủy lịch phòng. Tổng quan tự cập nhật số liệu và lịch hôm nay khi mở lại màn hình. Phòng hoặc thiết bị đã có dữ liệu liên quan sẽ không xóa được để giữ lịch sử. Giao diện co giãn khi thay đổi kích thước cửa sổ và giữ các file WinForms Designer để chỉnh bố cục thủ công.

## Cấu trúc project

```text
QuanLiThietBiPhongMay.sln       Solution mở bằng Visual Studio
QuanLiThietBiPhongMay.csproj    Cấu hình project WinForms
Program.cs                     Điểm khởi động ứng dụng
Models/                        Các kiểu dữ liệu phòng, thiết bị, phiếu, lịch
Data/                          Kết nối và câu lệnh SQLite
Services/                      Kiểm tra quy tắc nghiệp vụ
UI/
  MainForm.cs                   Cửa sổ chính và menu chuyển màn hình
  MainForm.Designer.cs          Bố cục do WinForms Designer quản lý
  MainForm.resx                 Tài nguyên của cửa sổ chính
  Pages/
    OverviewPage.*             Màn hình Tổng quan
    RoomEquipmentPage.*        Màn hình Phòng & thiết bị
    RepairPage.*               Màn hình Báo hỏng & sửa chữa
    SchedulePage.*             Màn hình Lịch sử dụng phòng
  Dialogs/RoomDialog.*         Hộp thoại thêm/sửa phòng
database/
  lab_manager.db               SQLite và dữ liệu mẫu
  schema.sql, seed.sql          Cấu trúc và dữ liệu mẫu
  build.ps1, examples.sql      Tạo và kiểm tra dữ liệu
```

Mỗi màn hình giữ bộ ba `.cs`, `.Designer.cs`, `.resx` cùng thư mục để Visual Studio mở bằng Designer. `UI` gọi `Services`, rồi `Services` gọi `Data`; câu lệnh SQL không nằm trong các màn hình.

## Cơ sở dữ liệu mẫu

- File SQLite: [`database/lab_manager.db`](database/lab_manager.db).
- Cấu trúc bảng và quy tắc: [`database/schema.sql`](database/schema.sql).
- Dữ liệu mẫu: [`database/seed.sql`](database/seed.sql).
- Sơ đồ quan hệ, cách tạo lại và câu truy vấn kiểm tra: [`database/README.md`](database/README.md).

Dữ liệu mẫu gồm **3 phòng, 7 thiết bị, 3 phiếu sửa chữa, 7 lịch sử dụng phòng**. Có cả thiết bị sẵn sàng, báo hỏng, đang sửa; lịch đã đặt, đã hoàn thành và đã hủy để thử các trường hợp trên giao diện.

**Lần chạy đầu**, ứng dụng chép database mẫu sang `%LOCALAPPDATA%\QuanLiThietBiPhongMay\lab_manager.db`. Các thay đổi trên giao diện được lưu trong file này, nên lần chạy sau vẫn còn dữ liệu. File mẫu trong repository không bị thay đổi khi sử dụng ứng dụng. Muốn thử lại từ dữ liệu mẫu, hãy đóng ứng dụng và sao lưu hoặc đổi tên file database trong `%LOCALAPPDATA%` trước khi mở lại.

Ví dụ để kiểm tra nghiệp vụ: `TB002` đang sửa nên không chọn được khi đặt lịch; `PM01` đã được đặt ngày `14/12/2026`, ca chiều nên không thể tạo thêm một lịch cùng phòng/ngày/ca. Khi thiết bị được báo hỏng sau lúc đã xếp lịch, màn hình Tổng quan sẽ nêu lịch cần điều chỉnh.

## Công nghệ và cách mở project

- C# và Windows Forms trên .NET 8; gói `Microsoft.Data.Sqlite` 8.0.34.
- Mở `QuanLiThietBiPhongMay.sln` bằng Visual Studio, hoặc chạy `dotnet run --project QuanLiThietBiPhongMay.csproj` trên Windows có .NET 8 Desktop Runtime.
- Trong Solution Explorer, mở `UI/Pages`, nhấp chuột phải vào file màn hình `.cs` và chọn **View Designer** (hoặc nhấn `Shift+F7`) để chỉnh giao diện kéo thả.



