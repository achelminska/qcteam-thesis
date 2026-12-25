using QCteam.Modules.Inspections.Domain;
using QCteam.Modules.Inspections.Features.Inspections;

namespace Tests.Unit;

public class RemarkPercentTests
{
    // 2 kartony po 6 CU po 10 sztuk po 0,5 kg: 12 CU, 120 sztuk, 6 kg
    private static decimal Percent(RemarkMode mode, decimal raw) =>
        RemarkPercent.Calculate(mode, raw, 2, 6, 10, 0.5m);

    [Fact]
    public void PieceCount_IsShareOfAllPieces() => Assert.Equal(5m, Percent(RemarkMode.PieceCount, 6));

    [Fact]
    public void DirectWeight_IsShareOfTotalWeight() => Assert.Equal(10m, Percent(RemarkMode.DirectWeight, 0.6m));

    [Fact]
    public void WholeUnitCount_IsShareOfAllCus() => Assert.Equal(25m, Percent(RemarkMode.WholeUnitCount, 3));

    [Fact]
    public void Presence_IsZero() => Assert.Equal(0m, Percent(RemarkMode.Presence, 5));

    [Fact]
    public void MissingSampleData_IsZero() =>
        Assert.Equal(0m, RemarkPercent.Calculate(RemarkMode.PieceCount, 6, 2, 6, null, null));

    [Fact]
    public void ZeroTotal_IsZero() =>
        Assert.Equal(0m, RemarkPercent.Calculate(RemarkMode.WholeUnitCount, 1, 0, 6, null, null));
}
