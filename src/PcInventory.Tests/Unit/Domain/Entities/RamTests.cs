using FluentAssertions;
using PcInventory.Domain.Entities;
using Xunit;

namespace PcInventory.Tests.Unit.Domain.Entities;

public class RamTests
{
    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateRam()
    {
        // Arrange & Act
        var ram = new Ram(16, "GB");

        // Assert
        ram.Capacity.Should().Be(16);
        ram.Unit.Should().Be("GB");
        ram.Description.Should().Be("16 GB");
        ram.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Constructor_WithLowercaseUnit_ShouldNormalizeToUppercase()
    {
        // Arrange & Act
        var ram = new Ram(32, "gb");

        // Assert
        ram.Unit.Should().Be("GB");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Constructor_WithInvalidCapacity_ShouldThrowArgumentOutOfRangeException(int capacity)
    {
        // Arrange & Act
        var act = () => new Ram(capacity, "GB");

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("capacity");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidUnit_ShouldThrowArgumentException(string? unit)
    {
        // Arrange & Act
        var act = () => new Ram(16, unit!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithParameterName("unit");
    }

    [Fact]
    public void Update_WithValidParameters_ShouldUpdateProperties()
    {
        // Arrange
        var ram = new Ram(16, "GB");

        // Act
        ram.Update(32, "MB");

        // Assert
        ram.Capacity.Should().Be(32);
        ram.Unit.Should().Be("MB");
        ram.Description.Should().Be("32 MB");
    }

    [Fact]
    public void Update_WithInvalidCapacity_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        var ram = new Ram(16, "GB");

        // Act
        var act = () => ram.Update(0, "GB");

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void RecalculateDescription_ShouldUpdateDescription()
    {
        // Arrange
        var ram = new Ram(8, "GB");

        // Act
        ram.Update(16, "GB");

        // Assert
        ram.Description.Should().Be("16 GB");
    }
}
