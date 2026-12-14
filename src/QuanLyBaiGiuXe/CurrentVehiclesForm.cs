namespace QuanLyBaiGiuXe;

internal sealed class CurrentVehiclesForm : ParkingForm
{
    public CurrentVehiclesForm(ParkingRegister register) : base("Xe đang gửi")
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
        var receive = ActionButton("Ghi xe vào");
        AddRow(Toolbar(Field("Loại xe", vehicle), Field("Biển số", plate), receive));

        const string searchLabel = "Tìm theo mã vé hoặc biển số";
        var search = new TextBox { Width = 250, AccessibleName = searchLabel };
        var grid = CreateGrid("Mã vé", "Loại xe", "Biển số", "Giờ vào");
        var release = ActionButton("Cho xe ra");
        grid.SelectionChanged += (_, _) => release.Enabled = grid.SelectedRows.Count > 0;

        AddRow(Toolbar(Field(searchLabel, search), Caption("Tổng số xe trong bãi: 0"), release));
        AddRow(grid, fill: true);

        MinimumSize = new Size(620, 420);
        var history = new HistoryForm(register);
        var body = new Panel { Dock = DockStyle.Fill };
        body.Controls.Add(history);
        body.Controls.Add(Viewport);
        var currentTab = NavigationTab(Text);
        var historyTab = NavigationTab(history.Text);
        var nav = Toolbar(currentTab, historyTab);
        nav.Dock = DockStyle.Top;
        nav.Padding = new Padding(20, 12, 0, 0);
        Controls.Add(body);
        Controls.Add(nav);
        var accent = Color.FromArgb(18, 102, 96);
        void SelectPage()
        {
            bool showHistory = historyTab.Checked;
            history.Visible = showHistory;
            Viewport.Visible = !showHistory;
            foreach (var tab in new[] { currentTab, historyTab })
            {
                tab.BackColor = tab.Checked ? accent : Color.White;
                tab.ForeColor = tab.Checked ? Color.White : accent;
            }
        }
        historyTab.CheckedChanged += (_, _) => SelectPage();
        currentTab.CheckedChanged += (_, _) => SelectPage();
        currentTab.Checked = true;
        nav.TabIndex = 0;
        body.TabIndex = 1;
        Text = "Quản lý bãi giữ xe";
    }

    private static RadioButton NavigationTab(string text) => new()
    {
        Text = text, Appearance = Appearance.Button, AutoSize = true,
        MinimumSize = new Size(112, 40), Padding = new Padding(10, 4, 10, 4),
        FlatAppearance = { CheckedBackColor = Color.FromArgb(18, 102, 96) },
        FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleCenter
    };
}
