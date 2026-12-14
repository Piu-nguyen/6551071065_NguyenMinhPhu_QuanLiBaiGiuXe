namespace QuanLyBaiGiuXe;

internal sealed class CurrentVehiclesForm : ParkingForm
{
    public CurrentVehiclesForm(ParkingRegister register) : base("Xe đang gửi")
    {
        var vehicle = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Loại xe" };
        vehicle.Items.AddRange([ParkingRegister.Bicycle, ParkingRegister.Motorcycle, ParkingRegister.Car]);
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

        var total = Caption("");
        AddRow(Toolbar(Field(searchLabel, search), total, release));
        AddRow(grid, fill: true);

        void RefreshVehicles()
        {
            grid.Rows.Clear();
            foreach (var visit in register.Search(search.Text))
            {
                int index = grid.Rows.Add(visit.MaVe, visit.LoaiXe, visit.BienSo ?? "", visit.GioVao);
                grid.Rows[index].Tag = visit;
            }
            grid.CurrentCell = null;
            total.Text = $"Tổng số xe trong bãi: {register.ActiveCount}";
        }
        Shown += (_, _) => RefreshVehicles();
        search.TextChanged += (_, _) => RefreshVehicles();
        receive.Enabled = true;
        receive.Click += (_, _) =>
        {
            ParkingVisit visit;
            try
            {
                visit = register.Receive(vehicle.Text, plate.Text);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                ShowError(ex);
                plate.Focus();
                plate.SelectAll();
                return;
            }
            plate.Clear();
            if (search.TextLength == 0)
                RefreshVehicles();
            else
                search.Clear();
            grid.FirstDisplayedScrollingRowIndex = grid.Rows.Count - 1;
            MessageBox.Show(this, $"Mã vé vừa cấp: {visit.MaVe}", "Đã ghi xe vào",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        release.Click += (_, _) =>
        {
            if (grid.SelectedRows.Count != 1 || grid.SelectedRows[0].Tag is not ParkingVisit visit)
                return;

            string details = $"Mã vé: {visit.MaVe}\nLoại xe: {visit.LoaiXe}\n"
                + (visit.BienSo is null ? "" : $"Biển số: {visit.BienSo}\n")
                + $"Giờ vào: {visit.GioVao:dd/MM/yyyy HH:mm}\n"
                + $"Phí: {Money(ParkingRegister.Fee(visit.LoaiXe))}\n\nXác nhận thu phí và cho xe ra?";
            if (MessageBox.Show(this, details, "Cho xe ra", MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.OK)
                return;

            try
            {
                register.Release(visit.Id);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                ShowError(ex);
                return;
            }
            RefreshVehicles();
        };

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

    private void ShowError(Exception ex)
    {
        string message = ex is InvalidOperationException ? ex.Message : $"Không thể lưu dữ liệu.\n{ex.Message}";
        MessageBox.Show(this, message, "Chưa ghi nhận thay đổi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static RadioButton NavigationTab(string text) => new()
    {
        Text = text, Appearance = Appearance.Button, AutoSize = true,
        MinimumSize = new Size(112, 40), Padding = new Padding(10, 4, 10, 4),
        FlatAppearance = { CheckedBackColor = Color.FromArgb(18, 102, 96) },
        FlatStyle = FlatStyle.Flat, TextAlign = ContentAlignment.MiddleCenter
    };
}
