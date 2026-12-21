# Quản lý bãi giữ xe

**Nguyễn Minh Phú · MSSV 6551071065**

**[Xem video demo trên Google Drive](https://drive.google.com/file/d/1TJmuFgd2fSdcp5TIn3j0UJp5MFVpO_TH/view?usp=drivesdk)** · 3 phút 36 giây · Thuyết minh và chú thích tiếng Việt

Ứng dụng C# WinForms cho nhân viên quầy giữ xe đạp, xe máy và ô tô. Hai màn hình dùng chung dữ liệu tại `%LocalAppData%\QuanLyBaiGiuXe\luot-gui-xe.json`. Ứng dụng tạo tệp khi ghi lượt đầu tiên và đọc lại khi khởi động.

| Chức năng | Mục đích |
|---|---|
| Nhận xe | Cấp vé cho từng lượt gửi và kiểm tra biển số. |
| Tìm xe | Tìm theo mã vé hoặc biển số trong danh sách xe đang gửi. |
| Trả xe | Xác nhận vé, ghi giờ ra và thu phí một lần. |
| Đối soát theo ngày | Xem số lượt xe ra và tổng phí thực thu theo ngày trả. |

## Chạy trên Windows

### Bản chạy sẵn cho Windows x64

Tải [QuanLyBaiGiuXe-win-x64.zip](https://github.com/Piu-nguyen/6551071065_NguyenMinhPhu_QuanLiBaiGiuXe/releases/download/v1.0.0/QuanLyBaiGiuXe-win-x64.zip), giải nén rồi mở `QuanLyBaiGiuXe.exe`. Bản này đã kèm .NET 10. Dữ liệu thuộc tài khoản Windows đang dùng và được giữ lại khi thay bản chạy.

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

## Kiểm thử và đóng gói

Chạy từ thư mục gốc trên Windows với .NET 10 SDK. Bộ kiểm thử xUnit dùng thư mục tạm riêng cho từng ca.

```powershell
dotnet test tests/QuanLyBaiGiuXe.Tests
dotnet publish src/QuanLyBaiGiuXe -c Release -r win-x64 --self-contained true -p:PublishProfile=Windows -o bin/publish
Compress-Archive -Path bin/publish/QuanLyBaiGiuXe.exe -DestinationPath bin/QuanLyBaiGiuXe-win-x64.zip -Force
```

Để kiểm tra trên giao diện, nhận hai xe đạp, một xe máy và một ô tô. Mở lại ứng dụng, tìm vé xe đạp đầu tiên, thử hủy rồi xác nhận trả xe. Trả tiếp xe máy và ô tô. Nếu đầu ngày chưa có lượt trả, **Lịch sử xe ra** sẽ hiện **3 lượt, 27.000 đồng** và trong bãi còn một xe đạp.

## Mock và sản phẩm nộp

- [Mã nguồn trên GitHub](https://github.com/Piu-nguyen/6551071065_NguyenMinhPhu_QuanLiBaiGiuXe)
- [Video demo có thuyết minh tiếng Việt trên Google Drive](https://drive.google.com/file/d/1TJmuFgd2fSdcp5TIn3j0UJp5MFVpO_TH/view?usp=drivesdk)
- [Bản phát hành Windows x64](https://github.com/Piu-nguyen/6551071065_NguyenMinhPhu_QuanLiBaiGiuXe/releases/tag/v1.0.0)
- Mở [Xe đang gửi](mock/index.html) và [Lịch sử xe ra](mock/lich-su.html) bằng trình duyệt từ bản clone để xem giao diện với dữ liệu minh họa.
