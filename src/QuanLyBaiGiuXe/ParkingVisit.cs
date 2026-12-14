namespace QuanLyBaiGiuXe;

internal sealed record ParkingVisit(
    Guid Id, string MaVe, string LoaiXe, string? BienSo,
    DateTime GioVao, DateTime? GioRa = null, decimal? PhiDaThu = null);
