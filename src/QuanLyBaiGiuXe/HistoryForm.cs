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
        var grid = CreateGrid("Mã vé", "Loại xe", "Biển số", "Giờ vào", "Giờ ra", "Phí đã thu");
        AddRow(grid, fill: true);
        var count = Caption("");
        var total = Caption("");
        AddRow(Toolbar(count, total));

        void RefreshHistory()
        {
            grid.Rows.Clear();
            decimal sum = 0;
            foreach (var visit in register.History(date.Value))
            {
                decimal fee = visit.PhiDaThu!.Value;
                grid.Rows.Add(visit.MaVe, visit.LoaiXe, visit.BienSo ?? "",
                    visit.GioVao, visit.GioRa!.Value, Money(fee));
                sum += fee;
            }
            count.Text = $"Số lượt: {grid.Rows.Count}";
            total.Text = $"Tổng tiền: {Money(sum)}";
        }
        date.ValueChanged += (_, _) => RefreshHistory();
        VisibleChanged += (_, _) =>
        {
            if (Visible)
                RefreshHistory();
        };
    }
}
