namespace QuanLyBaiGiuXe;

internal sealed class CurrentVehiclesForm : ParkingForm
{
    public CurrentVehiclesForm() : base("Xe đang gửi")
    {
        var vehicle = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Loại xe" };
        vehicle.Items.AddRange(["Xe đạp", "Xe máy", "Ô tô"]);
        var plate = new TextBox { Width = 165, AccessibleName = "Biển số" };
        vehicle.SelectedIndexChanged += (_, _) =>
        {
            plate.Enabled = vehicle.SelectedIndex != 0;
            if (!plate.Enabled)
                plate.Clear();
        };
        vehicle.SelectedIndex = 0;
        var receive = new Button { Text = "Ghi xe vào", AutoSize = true, Enabled = false };
        AddRow(Toolbar(Caption("Loại xe"), vehicle, Caption("Biển số"), plate, receive));

        const string searchLabel = "Tìm theo mã vé hoặc biển số";
        AddRow(Caption(searchLabel));
        AddRow(new TextBox { Dock = DockStyle.Fill, AccessibleName = searchLabel });
        var grid = CreateGrid("Mã vé", "Loại xe", "Biển số", "Giờ vào");
        AddRow(grid, fill: true);

        var release = new Button { Text = "Cho xe ra", AutoSize = true, Enabled = false };
        grid.SelectionChanged += (_, _) => release.Enabled = grid.SelectedRows.Count > 0;
        var history = new Button { Text = "Xem lịch sử", AutoSize = true };
        history.Click += (_, _) =>
        {
            using var dialog = new HistoryForm();
            dialog.ShowDialog(this);
        };
        AddRow(Toolbar(Caption("Tổng số xe trong bãi: 0"), release, history));
    }
}
