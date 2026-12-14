# Quản lý bãi giữ xe

**Nguyễn Minh Phú · MSSV 6551071065**

Ứng dụng C# WinForms cho nhân viên quầy giữ xe đạp, xe máy và ô tô. Hai màn hình dùng chung dữ liệu tại `%LocalAppData%\QuanLyBaiGiuXe\luot-gui-xe.json`. Ứng dụng tạo tệp khi ghi lượt đầu tiên và đọc lại khi khởi động.

| Chức năng | Mục đích |
|---|---|
| Nhận xe | Cấp vé cho từng lượt gửi và kiểm tra biển số. |
| Tìm xe | Tìm theo mã vé hoặc biển số trong danh sách xe đang gửi. |
| Trả xe | Xác nhận vé, ghi giờ ra và thu phí một lần. |
| Đối soát theo ngày | Xem số lượt xe ra và tổng phí thực thu theo ngày trả. |

## Chạy trên Windows

### Visual Studio 2026

1. Chọn **Open a project or solution** và mở [QuanLyBaiGiuXe.slnx](QuanLyBaiGiuXe.slnx) ở thư mục gốc.
2. Nhấn **F5** để chạy có gỡ lỗi hoặc **Ctrl+F5** để chạy trực tiếp. Ứng dụng mở form **Xe đang gửi**.

### PowerShell

Cài .NET 10 SDK, mở PowerShell tại thư mục gốc của bản clone rồi chạy:

```powershell
dotnet build src/QuanLyBaiGiuXe
dotnet run --project src/QuanLyBaiGiuXe
```

Tại **Xe đang gửi**, chọn loại xe, nhập biển số nếu là xe máy hoặc ô tô rồi bấm **Ghi xe vào**. Ghi mã vé vừa cấp cho khách. Khi khách lấy xe, tìm một phần mã vé hoặc biển số, chọn đúng dòng và bấm **Cho xe ra**. Đối chiếu thông tin trước khi xác nhận.

Phí mỗi lượt là 2.000 đồng cho xe đạp, 5.000 đồng cho xe máy và 20.000 đồng cho ô tô, kể cả qua đêm. Chọn ngày trong **Lịch sử xe ra** để xem số lượt và tổng tiền theo ngày trả.

## Mock và sản phẩm nộp

Mở [mock Xe đang gửi](mock/index.html) bằng trình duyệt từ bản clone. Các dòng trong mock là dữ liệu minh họa.

[Mã nguồn trên GitHub](https://github.com/Piu-nguyen/6551071065_NguyenMinhPhu_QuanLiBaiGiuXe). Video demo và bản chạy Windows sẽ được bổ sung ở Buổi 3.
