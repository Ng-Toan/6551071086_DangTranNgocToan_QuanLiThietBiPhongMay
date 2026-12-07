## Quản lý thiết bị phòng máy / phòng lab

Ứng dụng desktop C# WinForms phục vụ quản lý phòng máy, thiết bị và lịch sử dụng phòng lab. Đây là bài tập cá nhân môn Lập trình trực quan, thực hiện trong 3 buổi thực hành.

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

Ứng dụng sẽ xử lý hai quy tắc nghiệp vụ chính: **máy đang sửa không được xếp dùng** và **một phòng không được đặt trùng ca trong cùng ngày**. Dữ liệu dự kiến lưu bằng file JSON để không mất khi đóng ứng dụng.

## Bốn màn hình giao diện

- Tổng quan
- Phòng & thiết bị
- Báo hỏng & sửa chữa
- Lịch sử dụng phòng

Hiện đã dựng giao diện kéo thả cho cả bốn màn hình và có thể chuyển qua lại từ menu bên trái. Các nút thêm, sửa, xóa, lưu, báo hỏng và đặt lịch mới là giao diện mẫu; dữ liệu và nghiệp vụ sẽ được thực hiện sau.

## Công nghệ và cách mở project

- C# và Windows Forms trên .NET 8.
- Mở `QuanLiThietBiPhongMay.sln` bằng Visual Studio, hoặc chạy `dotnet run --project QuanLiThietBiPhongMay.csproj` trên Windows có .NET 8 Desktop Runtime.
- Để chỉnh giao diện bằng Toolbox, mở file `.sln` (không mở thư mục ở Folder View), nhấp phải `Form1.cs` hoặc một trong các file `*Page.cs` trong Solution Explorer và chọn **View Designer**.


