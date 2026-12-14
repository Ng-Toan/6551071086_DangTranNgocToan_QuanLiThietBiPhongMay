## Quản lý thiết bị phòng máy / phòng lab

Ứng dụng desktop C# WinForms phục vụ quản lý phòng máy, thiết bị và lịch sử dụng phòng lab.

## Thông tin sinh viên

- **Họ và tên:** Đặng Trần Ngọc Toàn
- **MSSV:** 6551071086
- **Đề tài:** ĐT27 — Quản lý thiết bị phòng máy / phòng lab

## Chức năng dự kiến

1. Quản lý danh sách phòng máy/phòng lab.
2. Quản lý máy và thiết bị thuộc từng phòng.
3. Ghi nhận báo hỏng, sửa chữa và lịch sử xử lý thiết bị.
4. Lập và quản lý lịch sử dụng phòng theo ngày, ca.
5. Tra cứu tình trạng thiết bị và xem thông tin tổng quan.

Ứng dụng xử lý hai quy tắc nghiệp vụ chính: **máy đang sửa không được xếp dùng** và **một phòng không được đặt trùng ca trong cùng ngày**. Dữ liệu được thiết kế để lưu bằng SQLite, không mất khi đóng ứng dụng.

## Bốn màn hình giao diện

- Tổng quan
- Phòng & thiết bị
- Báo hỏng & sửa chữa
- Lịch sử dụng phòng

Hiện đã dựng giao diện kéo thả cho cả bốn màn hình và có thể chuyển qua lại từ menu bên trái. Các nút thêm, sửa, xóa, lưu, báo hỏng và đặt lịch mới là giao diện mẫu; bước kết nối giao diện với SQLite và xử lý các nút sẽ được thực hiện sau.

## Cấu trúc project

```text
QuanLiThietBiPhongMay.sln       Solution mở bằng Visual Studio
QuanLiThietBiPhongMay.csproj    Cấu hình project WinForms
Program.cs                     Điểm khởi động ứng dụng
UI/
  MainForm.cs                   Cửa sổ chính và menu chuyển màn hình
  MainForm.Designer.cs          Bố cục do WinForms Designer quản lý
  MainForm.resx                 Tài nguyên của cửa sổ chính
  Pages/
    OverviewPage.*             Màn hình Tổng quan
    RoomEquipmentPage.*        Màn hình Phòng & thiết bị
    RepairPage.*               Màn hình Báo hỏng & sửa chữa
    SchedulePage.*             Màn hình Lịch sử dụng phòng
database/
  lab_manager.db               SQLite và dữ liệu mẫu
  schema.sql, seed.sql          Cấu trúc và dữ liệu mẫu
  build.ps1, examples.sql      Tạo và kiểm tra dữ liệu
```

Mỗi màn hình giữ bộ ba `.cs`, `.Designer.cs`, `.resx` cùng thư mục để Visual Studio mở bằng Designer. Khi triển khai chức năng, các lớp dữ liệu sẽ đặt trong `Models/`, phần truy cập SQLite trong `Data/`, và quy tắc nghiệp vụ trong `Services/`. Chỉ tạo các thư mục này khi có mã tương ứng để cây project dễ đọc.

## Cơ sở dữ liệu mẫu

- File SQLite: [`database/lab_manager.db`](database/lab_manager.db).
- Cấu trúc bảng và quy tắc: [`database/schema.sql`](database/schema.sql).
- Dữ liệu mẫu: [`database/seed.sql`](database/seed.sql).
- Sơ đồ quan hệ, cách tạo lại và câu truy vấn kiểm tra: [`database/README.md`](database/README.md).

Dữ liệu mẫu gồm **3 phòng, 7 thiết bị, 3 phiếu sửa chữa, 7 lịch sử dụng phòng**. Có cả thiết bị sẵn sàng, báo hỏng, đang sửa; lịch đã đặt, đã hoàn thành và đã hủy để thử các trường hợp trên giao diện. File `.db` hiện đã có dữ liệu, nhưng **giao diện WinForms chưa đọc/ghi file này**.

## Công nghệ và cách mở project

- C# và Windows Forms trên .NET 8.
- Mở `QuanLiThietBiPhongMay.sln` bằng Visual Studio, hoặc chạy `dotnet run --project QuanLiThietBiPhongMay.csproj` trên Windows có .NET 8 Desktop Runtime.
- Trong Solution Explorer, mở `UI/Pages`, nhấp chuột phải vào file màn hình `.cs` và chọn **View Designer** (hoặc nhấn `Shift+F7`) để chỉnh giao diện kéo thả.



