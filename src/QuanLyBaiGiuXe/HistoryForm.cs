namespace QuanLyBaiGiuXe;

internal sealed class HistoryForm : ParkingForm
{
    public HistoryForm(ParkingRegister register) : base("Lịch sử xe ra")
    {
        TopLevel = false;
        FormBorderStyle = FormBorderStyle.None;
        Dock = DockStyle.Fill;
        var date = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Value = DateTime.Today,
            AccessibleName = "Ngày trả xe"
        };
        AddRow(Toolbar(Field("Ngày trả xe", date)));
        AddRow(CreateGrid("Mã vé", "Loại xe", "Biển số", "Giờ vào", "Giờ ra", "Phí đã thu"), fill: true);

        AddRow(Toolbar(Caption("Số lượt: 0"), Caption("Tổng tiền: 0 đồng")));
    }
}
