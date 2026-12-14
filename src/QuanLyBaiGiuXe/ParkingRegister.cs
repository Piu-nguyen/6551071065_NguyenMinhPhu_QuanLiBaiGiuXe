using System.Text.Json;

namespace QuanLyBaiGiuXe;

internal sealed class ParkingRegister
{
    public const string Bicycle = "Xe đạp";
    public const string Motorcycle = "Xe máy";
    public const string Car = "Ô tô";
    private readonly string path;
    private List<ParkingVisit> visits;

    public ParkingRegister(string path)
    {
        this.path = path;
        try
        {
            using var input = File.OpenRead(path);
            visits = JsonSerializer.Deserialize<List<ParkingVisit>>(input)
                ?? throw new JsonException("Danh sách lượt gửi không hợp lệ.");
            var ids = new HashSet<Guid>();
            var numbers = new HashSet<int>();
            foreach (var visit in visits)
            {
                if (visit is null || visit.Id == Guid.Empty || !ids.Add(visit.Id)
                    || visit.MaVe is not ['V', ..] || !int.TryParse(visit.MaVe.AsSpan(1), out int number)
                    || number <= 0 || visit.MaVe != $"V{number:D4}" || !numbers.Add(number)
                    || visit.LoaiXe is not (Bicycle or Motorcycle or Car)
                    || (visit.LoaiXe != Bicycle && string.IsNullOrWhiteSpace(visit.BienSo))
                    || visit.GioVao == default || visit.GioRa.HasValue != visit.PhiDaThu.HasValue)
                    throw new JsonException("Dữ liệu vé bị thiếu, trùng hoặc sai định dạng.");
            }
        }
        catch (FileNotFoundException)
        {
            visits = [];
        }
        catch (DirectoryNotFoundException)
        {
            visits = [];
        }
    }

    private IEnumerable<ParkingVisit> Active => visits.Where(v => v.GioRa is null);
    public int ActiveCount => Active.Count();

    private static string Normalize(string? value) =>
        new string((value ?? "").Where(c => !char.IsWhiteSpace(c) && c is not ('.' or '-')).ToArray())
            .ToUpperInvariant();

    public IEnumerable<ParkingVisit> Search(string keyword)
    {
        string query = Normalize(keyword);
        return Active.Where(v => v.MaVe.Contains(query) || Normalize(v.BienSo).Contains(query));
    }

    public ParkingVisit Receive(string vehicle, string plate)
    {
        if (vehicle is not (Bicycle or Motorcycle or Car))
            throw new InvalidOperationException("Vui lòng chọn loại xe.");
        if (vehicle != Bicycle)
        {
            string key = Normalize(plate);
            if (key.Length == 0)
                throw new InvalidOperationException("Vui lòng nhập biển số cho xe máy hoặc ô tô.");
            if (Active.Any(v => Normalize(v.BienSo) == key))
                throw new InvalidOperationException("Biển số này đang có trong bãi. Vui lòng kiểm tra lại.");
        }

        int last = visits.Count == 0 ? 0 : visits.Max(v => int.Parse(v.MaVe.AsSpan(1)));
        if (last == int.MaxValue)
            throw new InvalidOperationException("Đã hết số thứ tự vé.");
        var visit = new ParkingVisit(Guid.NewGuid(), $"V{last + 1:D4}", vehicle,
            vehicle == Bicycle ? null : plate.Trim().ToUpperInvariant(), DateTime.Now);
        Save([.. visits, visit]);
        return visit;
    }

    public static decimal Fee(string vehicle) => vehicle switch
    {
        Bicycle => 2_000m,
        Motorcycle => 5_000m,
        Car => 20_000m,
        _ => throw new InvalidOperationException("Loại xe không hợp lệ.")
    };

    public void Release(Guid id)
    {
        int index = visits.FindIndex(v => v.Id == id && v.GioRa is null);
        if (index < 0)
            throw new InvalidOperationException("Vé không còn trong danh sách xe đang gửi.");

        var visit = visits[index];
        List<ParkingVisit> updated = [.. visits];
        updated[index] = visit with { GioRa = DateTime.Now, PhiDaThu = Fee(visit.LoaiXe) };
        Save(updated);
    }

    public IEnumerable<ParkingVisit> History(DateTime day) =>
        visits.Where(v => v.GioRa?.Date == day.Date).OrderByDescending(v => v.GioRa);

    private void Save(List<ParkingVisit> updated)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporary = path + ".tmp";
        try
        {
            using (var output = File.Create(temporary))
                JsonSerializer.Serialize(output, updated);
            File.Move(temporary, path, overwrite: true);
            visits = updated;
        }
        catch
        {
            File.Delete(temporary);
            throw;
        }
    }
}
