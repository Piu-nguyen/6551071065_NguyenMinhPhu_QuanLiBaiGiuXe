namespace QuanLyBaiGiuXe;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "QuanLyBaiGiuXe", "luot-gui-xe.json");
        using var instance = new Mutex(true, @"Local\QuanLyBaiGiuXe", out bool first);
        if (!first)
        {
            MessageBox.Show("Ứng dụng đang mở. Vui lòng sử dụng cửa sổ hiện tại.", "Quản lý bãi giữ xe");
            return;
        }

        ParkingRegister register;
        try
        {
            register = new ParkingRegister(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            MessageBox.Show($"Không thể đọc dữ liệu tại {path}.\n{ex.Message}", "Lỗi mở dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        Application.Run(new CurrentVehiclesForm(register));
    }
}
