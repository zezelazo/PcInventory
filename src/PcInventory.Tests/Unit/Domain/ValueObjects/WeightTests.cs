using FluentAssertions;
using PcInventory.Domain.ValueObjects;
using Xunit;

namespace PcInventory.Tests.Unit.Domain.ValueObjects;

public class WeightTests
{
    [Fact]
    public void Constructor_WithValidKilograms_ShouldCreateWeight()
    {
        // Arrange & Act
        var weight = new Weight(5.5m, "kg");

        // Assert
        weight.Value.Should().Be(5.5m);
        weight.Unit.Should().Be("kg");
    }

    [Fact]
    public void Constructor_WithValidPounds_ShouldCreateWeight()
    {
        // Arrange & Act
        var weight = new Weight(10m, "lb");

        // Assert
        weight.Value.Should().Be(10m);
        weight.Unit.Should().Be("lb");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100.5)]
    public void Constructor_WithInvalidValue_ShouldThrowArgumentOutOfRangeException(decimal value)
    {
        // Arrange & Act
        var act = () => new Weight(value, "kg");

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("value");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidUnit_ShouldThrowArgumentException(string? unit)
    {
        // Arrange & Act
        var act = () => new Weight(5m, unit!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithParameterName("unit");
    }

    [Fact]
    public void ToKilograms_WithKgUnit_ShouldReturnSameValue()
    {
        // Arrange
        var weight = new Weight(5.5m, "kg");

        // Act
        var result = weight.ToKilograms();

        // Assert
        result.Should().Be(5.5m);
    }

    [Fact]
    public void ToKilograms_WithLbUnit_ShouldConvertCorrectly()
    {
        // Arrange
        var weight = new Weight(10m, "lb");

        // Act
        var result = weight.ToKilograms();

        // Assert
        result.Should().BeApproximately(4.536m, 0.001m);
    }

    [Fact]
    public void ToKilograms_WithLbsUnit_ShouldConvertCorrectly()
    {
        // Arrange
        var weight = new Weight(10m, "lbs");

        // Act
        var result = weight.ToKilograms();

        // Assert
        result.Should().BeApproximately(4.536m, 0.001m);
    }

    [Fact]
    public void ToKilograms_WithUnsupportedUnit_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var weight = new Weight(5m, "oz");

        // Act
        var act = () => weight.ToKilograms();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Unsupported weight unit*");
    }

    [Fact]
    public void ToKilograms_IsCaseInsensitive()
    {
        // Arrange
        var weight1 = new Weight(10m, "KG");
        var weight2 = new Weight(10m, "LB");

        // Act & Assert
        weight1.ToKilograms().Should().Be(10m);
        weight2.ToKilograms().Should().BeApproximately(4.536m, 0.001m);
    }

    [Fact]
    public void Weight_IsRecordStruct_ShouldSupportEquality()
    {
        // Arrange
        var weight1 = new Weight(5m, "kg");
        var weight2 = new Weight(5m, "kg");
        var weight3 = new Weight(10m, "kg");

        // Assert
        weight1.Should().Be(weight2);
        weight1.Should().NotBe(weight3);
    }
}
