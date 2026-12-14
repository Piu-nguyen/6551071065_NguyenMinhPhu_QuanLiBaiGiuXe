namespace QuanLyBaiGiuXe;

internal class ParkingForm : Form
{
    protected readonly Panel Viewport = new() { Dock = DockStyle.Fill, AutoScroll = true };
    private readonly TableLayoutPanel LayoutRows = new()
    {
        Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
        ColumnCount = 1,
        Padding = new Padding(20)
    };

    protected ParkingForm(string title)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(900, 520);
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        LayoutRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Viewport.Controls.Add(LayoutRows);
        Controls.Add(Viewport);
        Viewport.ClientSizeChanged += (_, _) => LayoutRows.MinimumSize = new Size(0, Viewport.ClientSize.Height);
        AddRow(new Label
        {
            Text = title,
            Font = new Font(Font.FontFamily, 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(21, 80, 77),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 14)
        });
    }

    protected void AddRow(Control control, bool fill = false)
    {
        int row = LayoutRows.RowCount++;
        LayoutRows.RowStyles.Add(fill ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.AutoSize));
        LayoutRows.Controls.Add(control, 0, row);
    }

    protected static FlowLayoutPanel Toolbar(params Control[] controls)
    {
        var panel = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = true };
        foreach (Control control in controls)
        {
            control.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            control.Margin = new Padding(0, 0, 12, 10);
        }
        panel.Controls.AddRange(controls);
        return panel;
    }

    protected static Control Field(string label, Control input)
    {
        var group = new FlowLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown, WrapContents = false
        };
        group.Controls.Add(Caption(label));
        group.Controls.Add(input);
        return group;
    }

    protected static Button ActionButton(string text)
    {
        var button = new Button
        {
            Text = text, AutoSize = true, Padding = new Padding(8, 2, 8, 2), Enabled = false
        };
        void SizeForMonitor(object? sender, EventArgs args) =>
            button.MinimumSize = button.LogicalToDeviceUnits(new Size(112, 40));
        button.HandleCreated += SizeForMonitor;
        button.DpiChangedAfterParent += SizeForMonitor;
        return button;
    }

    protected static string Money(decimal amount) =>
        amount.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("vi-VN")) + " đồng";

    protected static Label Caption(string text) => new()
    {
        Text = text, AutoSize = true, Anchor = AnchorStyles.Left
    };

    protected static DataGridView CreateGrid(params string[] headers)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            MinimumSize = new Size(0, 160), BorderStyle = BorderStyle.None,
            EnableHeadersVisualStyles = false, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            RowHeadersVisible = false, BackgroundColor = Color.White,
            AccessibleName = "Danh sách lượt gửi"
        };
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(229, 239, 237);
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8);
        grid.DefaultCellStyle.Padding = new Padding(8);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 238, 238);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(25, 53, 55);
        grid.GridColor = Color.FromArgb(211, 221, 221);
        foreach (string header in headers)
        {
            bool time = header is "Giờ vào" or "Giờ ra";
            var column = new DataGridViewTextBoxColumn
            {
                HeaderText = header, SortMode = DataGridViewColumnSortMode.NotSortable
            };
            if (time)
                column.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            grid.Columns.Add(column);
        }
        void FitColumns(object? sender, EventArgs args)
        {
            foreach (DataGridViewColumn column in grid.Columns)
                column.MinimumWidth = grid.LogicalToDeviceUnits(column.HeaderText switch
                {
                    "Giờ vào" or "Giờ ra" => 180,
                    "Biển số" or "Phí đã thu" => 145,
                    _ => 110
                });
        }
        grid.HandleCreated += FitColumns;
        grid.DpiChangedAfterParent += FitColumns;
        return grid;
    }
}
