namespace QuanLyBaiGiuXe;

internal sealed class HistoryForm : ParkingForm
{
    public HistoryForm() : base("Lịch sử xe ra")
    {
        StartPosition = FormStartPosition.CenterParent;
        var date = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Value = DateTime.Today,
            AccessibleName = "Ngày trả xe"
        };
        AddRow(Toolbar(Caption("Ngày trả xe"), date));
        AddRow(CreateGrid("Mã vé", "Loại xe", "Biển số", "Giờ vào", "Giờ ra", "Phí đã thu"), fill: true);

        var close = new Button { Text = "Đóng", AutoSize = true, DialogResult = DialogResult.Cancel };
        CancelButton = close;
        AddRow(Toolbar(Caption("Số lượt: 0"), Caption("Tổng tiền: 0 đồng"), close));
    }
}
