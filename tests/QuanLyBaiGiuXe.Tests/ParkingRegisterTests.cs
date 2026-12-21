using System.Text.Json;
using Xunit;
using static QuanLyBaiGiuXe.ParkingRegister;

namespace QuanLyBaiGiuXe.Tests;

public sealed class ParkingRegisterTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory();
    private string FilePath => Path.Combine(folder.FullName, "visits.json");
    private ParkingRegister Open() => new(FilePath);
    public void Dispose() => folder.Delete(recursive: true);

    [Fact]
    public void BicyclesKeepDistinctTicketsAfterRestart()
    {
        var register = Open();
        register.Receive(Bicycle, "ignored");
        register.Receive(Bicycle, "");
        var reopened = Open();
        Assert.Equal(["V0001", "V0002"], reopened.Search("").Select(v => v.MaVe));
        Assert.All(reopened.Search(""), v => Assert.Null(v.BienSo));
        Assert.Equal("V0003", reopened.Receive(Bicycle, "").MaVe);
    }

    [Fact]
    public void SearchAndDuplicateCheckNormalizePlates()
    {
        var register = Open();
        register.Receive(Bicycle, "");
        var bike = register.Receive(Motorcycle, "59A1-123.45");
        Assert.Throws<InvalidOperationException>(() => register.Receive(Motorcycle, "59a112345"));
        Assert.Equal(bike, Assert.Single(register.Search("a1 12-3")));
        Assert.Equal(bike, Assert.Single(register.Search("002")));
        Assert.Equal(2, register.Search("").Count());
        register.Release(bike.Id);
        Assert.Empty(register.Search("59A"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" . - ")]
    public void MissingCarPlateDoesNotConsumeTicket(string plate)
    {
        var register = Open();
        Assert.Throws<InvalidOperationException>(() => register.Receive(Car, plate));
        Assert.Equal("V0001", register.Receive(Car, "51A-678.90").MaVe);
    }

    [Fact]
    public void ReleaseChargesOnceAndPreservesOtherBicycle()
    {
        var register = Open();
        var first = register.Receive(Bicycle, "");
        var second = register.Receive(Bicycle, "");
        register.Release(Assert.Single(register.Search("v0001")).Id);
        var reopened = Open();
        Assert.Throws<InvalidOperationException>(() => reopened.Release(first.Id));
        Assert.Equal(second, Assert.Single(reopened.Search("")));
        Assert.Equal(2000m, Assert.Single(reopened.History(DateTime.Today)).PhiDaThu);
    }

    [Fact]
    public void DailyRevenueSurvivesRestart()
    {
        var register = Open();
        Assert.Empty(register.History(DateTime.Today));
        register.Release(register.Receive(Bicycle, "").Id);
        register.Release(register.Receive(Motorcycle, "59A1-123.45").Id);
        register.Release(register.Receive(Car, "51A-678.90").Id);
        var visits = Open().History(DateTime.Today).ToList();
        Assert.Equal(3, visits.Count);
        Assert.Equal(5000m, visits.Single(v => v.LoaiXe == Motorcycle).PhiDaThu);
        Assert.Equal(20000m, visits.Single(v => v.LoaiXe == Car).PhiDaThu);
        Assert.Equal(27000m, visits.Sum(v => v.PhiDaThu));
    }

    [Fact]
    public void OvernightVisitCountsOnExitAndPlateCanReturn()
    {
        var visit = new ParkingVisit(Guid.NewGuid(), "V0099", Car, "51A-678.90", DateTime.Today.AddHours(-2));
        File.WriteAllText(FilePath, JsonSerializer.Serialize(new[] { visit }));
        Open().Release(visit.Id);
        var reopened = Open();
        Assert.Empty(reopened.History(visit.GioVao));
        Assert.Equal(20000m, Assert.Single(reopened.History(DateTime.Today)).PhiDaThu);
        Assert.Equal("V0100", reopened.Receive(Car, "51a67890").MaVe);
    }

    [Fact]
    public void LockedFilePreventsBothChanges()
    {
        var register = Open();
        var visit = register.Receive(Bicycle, "");
        using (File.Open(FilePath, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            Assert.True(Record.Exception(() => register.Release(visit.Id)) is IOException or UnauthorizedAccessException);
            Assert.True(Record.Exception(() => register.Receive(Bicycle, "")) is IOException or UnauthorizedAccessException);
        }
        Assert.Equal(visit, Assert.Single(register.Search("")));
        Assert.Equal(visit, Assert.Single(Open().Search("")));
    }
}
