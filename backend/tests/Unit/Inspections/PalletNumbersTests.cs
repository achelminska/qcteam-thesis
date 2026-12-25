using QCteam.Modules.Inspections.Features.Pallets;

namespace Tests.Unit;

public class PalletNumbersTests
{
    [Fact]
    public void Normalize_TrimsUppercasesAndDropsEmptyAndRepeated()
    {
        var result = PalletNumbers.Normalize([" ab12 ", "AB12", "", "  ", "cd34"]);

        Assert.Equal(["AB12", "CD34"], result);
    }

    [Fact]
    public void Normalize_Null_ReturnsEmptyList() => Assert.Empty(PalletNumbers.Normalize(null));

    [Fact]
    public void Check_ValidNumbers_ReturnsNull() => Assert.Null(PalletNumbers.Check(["AB12", "CD34"]));

    [Fact]
    public void Check_TooLongNumber_ReturnsError()
    {
        var error = PalletNumbers.Check([new string('x', PalletNumbers.MaxLength + 1)]);

        Assert.Equal("pallet_number_too_long", error?.Code);
    }

    [Fact]
    public void Check_TooManyPallets_ReturnsError()
    {
        var numbers = Enumerable.Range(0, PalletNumbers.MaxPerInspection + 1).Select(i => $"P{i}");

        Assert.Equal("too_many_pallets", PalletNumbers.Check(numbers)?.Code);
    }

    [Fact]
    public void Check_RepeatedNumbersCountOnce()
    {
        var numbers = Enumerable.Repeat("AB12", PalletNumbers.MaxPerInspection + 5);

        Assert.Null(PalletNumbers.Check(numbers));
    }
}
