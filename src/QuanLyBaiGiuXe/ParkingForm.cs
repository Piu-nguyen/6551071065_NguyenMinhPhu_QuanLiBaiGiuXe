namespace QuanLyBaiGiuXe;

internal class ParkingForm : Form
{
    protected readonly TableLayoutPanel LayoutRows = new()
    {
        Dock = DockStyle.Fill,
        ColumnCount = 1,
        Padding = new Padding(20)
    };

    protected ParkingForm(string title)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(900, 520);
        MinimumSize = new Size(760, 420);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        LayoutRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Controls.Add(LayoutRows);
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
        panel.Controls.AddRange(controls);
        return panel;
    }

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
            RowHeadersVisible = false, BackgroundColor = Color.White,
            AccessibleName = "Danh sách lượt gửi"
        };
        foreach (string header in headers)
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = header });
        return grid;
    }
}
