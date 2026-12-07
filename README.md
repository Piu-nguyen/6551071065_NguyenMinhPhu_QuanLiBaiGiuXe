# Quản lý bãi giữ xe

**Nguyễn Minh Phú · MSSV 6551071065**

Ứng dụng C# WinForms cho nhân viên quầy giữ xe đạp, xe máy và ô tô. Phiên bản Buổi 1 gồm hai form và điều hướng. Buổi 2 bổ sung bốn chức năng dùng chung dữ liệu JSON.

| Chức năng dự kiến | Mục đích |
|---|---|
| Nhận xe | Cấp vé cho từng lượt gửi và kiểm tra biển số. |
| Tìm xe | Tìm theo mã vé hoặc biển số trong danh sách xe đang gửi. |
| Trả xe | Xác nhận vé, ghi giờ ra và thu phí một lần. |
| Đối soát theo ngày | Xem số lượt xe ra và tổng phí thực thu theo ngày trả. |

## Chạy trên Windows

Cài .NET 10 SDK, mở PowerShell tại thư mục gốc của bản clone rồi chạy:

```powershell
dotnet build src/QuanLyBaiGiuXe
dotnet run --project src/QuanLyBaiGiuXe
```

Tại **Xe đang gửi**, chọn loại xe để kiểm tra ô biển số. Bấm **Xem lịch sử**, kiểm tra ngày và tổng tiền rồi bấm **Đóng** để quay lại.

## Mock và sản phẩm nộp

Mở [mock Xe đang gửi](mock/index.html) bằng trình duyệt từ bản clone. Các dòng trong mock là dữ liệu minh họa.

[Mã nguồn trên GitHub](https://github.com/Piu-nguyen/6551071065_NguyenMinhPhu_QuanLiBaiGiuXe). Video demo và bản chạy Windows sẽ được bổ sung ở Buổi 3.
