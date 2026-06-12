using FluentAssertions;
using UnitConversionApi.Models;
using UnitConversionApi.Services;

namespace UnitConversionApi.Tests;

public class ConversionServiceTests
{
    private readonly IConversionService _sut = new ConversionService();

    // ── Length ────────────────────────────────────────────────────────────────

    [Fact]
    public void Convert_MetresToFeet_ReturnsCorrectValue()
    {
        var result = _sut.Convert(new ConversionRequest(1, "m", "ft"));
        result.ConvertedValue.Should().BeApproximately(3.28084, precision: 0.0001);
    }

    [Fact]
    public void Convert_KilometresToMiles_ReturnsCorrectValue()
    {
        var result = _sut.Convert(new ConversionRequest(1, "km", "mi"));
        result.ConvertedValue.Should().BeApproximately(0.621371, precision: 0.0001);
    }

    // ── Temperature ───────────────────────────────────────────────────────────

    [Theory]
    [InlineData(0,   32)]
    [InlineData(100, 212)]
    [InlineData(-40, -40)]  // C and F coincide at -40
    public void Convert_CelsiusToFahrenheit_ReturnsCorrectValue(double celsius, double expectedFahrenheit)
    {
        var result = _sut.Convert(new ConversionRequest(celsius, "C", "F"));
        result.ConvertedValue.Should().BeApproximately(expectedFahrenheit, precision: 0.001);
    }

    [Fact]
    public void Convert_CelsiusToKelvin_ReturnsCorrectValue()
    {
        var result = _sut.Convert(new ConversionRequest(0, "C", "K"));
        result.ConvertedValue.Should().BeApproximately(273.15, precision: 0.001);
    }

    // ── Weight ────────────────────────────────────────────────────────────────

    [Fact]
    public void Convert_KilogramsToPounds_ReturnsCorrectValue()
    {
        var result = _sut.Convert(new ConversionRequest(1, "kg", "lb"));
        result.ConvertedValue.Should().BeApproximately(2.20462, precision: 0.0001);
    }

    [Fact]
    public void Convert_GramsToOunces_ReturnsCorrectValue()
    {
        var result = _sut.Convert(new ConversionRequest(100, "g", "oz"));
        result.ConvertedValue.Should().BeApproximately(3.52740, precision: 0.0001);
    }

    // ── Identity / round-trip ─────────────────────────────────────────────────

    [Fact]
    public void Convert_SameUnit_ReturnsOriginalValue()
    {
        var result = _sut.Convert(new ConversionRequest(42, "m", "m"));
        result.ConvertedValue.Should().Be(42);
    }

    [Fact]
    public void Convert_RoundTrip_ReturnsOriginalValue()
    {
        var forward  = _sut.Convert(new ConversionRequest(100, "C", "F"));
        var backward = _sut.Convert(new ConversionRequest(forward.ConvertedValue, "F", "C"));
        backward.ConvertedValue.Should().BeApproximately(100, precision: 0.0001);
    }

    // ── Error cases ───────────────────────────────────────────────────────────

    [Fact]
    public void Convert_UnknownFromUnit_ThrowsArgumentException()
    {
        var act = () => _sut.Convert(new ConversionRequest(1, "xyz", "m"));
        act.Should().Throw<ArgumentException>().WithMessage("*xyz*");
    }

    [Fact]
    public void Convert_UnknownToUnit_ThrowsArgumentException()
    {
        var act = () => _sut.Convert(new ConversionRequest(1, "m", "xyz"));
        act.Should().Throw<ArgumentException>().WithMessage("*xyz*");
    }

    [Fact]
    public void Convert_MismatchedCategories_ThrowsArgumentException()
    {
        var act = () => _sut.Convert(new ConversionRequest(1, "m", "kg"));
        act.Should().Throw<ArgumentException>().WithMessage("*different categories*");
    }

    // ── Discovery ─────────────────────────────────────────────────────────────

    [Fact]
    public void GetCategories_ReturnsExpectedCategories()
    {
        var categories = _sut.GetCategories().ToList();
        categories.Should().Contain(["Area", "Energy", "Length", "Speed", "Temperature", "Volume", "Weight"]);
    }

    [Fact]
    public void GetSupportedUnits_FilteredByCategory_ReturnsOnlyThatCategory()
    {
        var units = _sut.GetSupportedUnits("Length").ToList();
        units.Should().NotBeEmpty();
        units.Should().AllSatisfy(u => u.Category.Should().Be("Length"));
    }
}
