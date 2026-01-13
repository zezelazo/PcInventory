using FluentAssertions;
using PcInventory.Domain.Entities;
using Xunit;

namespace PcInventory.Tests.Unit.Domain.Entities;

public class StorageTests
{
    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateStorage()
    {
        // Arrange & Act
        var storage = new Storage("SSD", 512, "GB");

        // Assert
        storage.Type.Should().Be("SSD");
        storage.CapacityValue.Should().Be(512);
        storage.CapacityUnit.Should().Be("GB");
        storage.Description.Should().Be("512 GB SSD");
        storage.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Constructor_WithLowercaseValues_ShouldNormalizeToUppercase()
    {
        // Arrange & Act
        var storage = new Storage("hdd", 1, "tb");

        // Assert
        storage.Type.Should().Be("HDD");
        storage.CapacityUnit.Should().Be("TB");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidType_ShouldThrowArgumentException(string? type)
    {
        // Arrange & Act
        var act = () => new Storage(type!, 512, "GB");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithParameterName("type");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithInvalidCapacity_ShouldThrowArgumentOutOfRangeException(int capacity)
    {
        // Arrange & Act
        var act = () => new Storage("SSD", capacity, "GB");

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("capacityValue");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidCapacityUnit_ShouldThrowArgumentException(string? unit)
    {
        // Arrange & Act
        var act = () => new Storage("SSD", 512, unit!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithParameterName("capacityUnit");
    }

    [Fact]
    public void Update_WithValidParameters_ShouldUpdateProperties()
    {
        // Arrange
        var storage = new Storage("SSD", 512, "GB");

        // Act
        storage.Update("HDD", 2, "TB");

        // Assert
        storage.Type.Should().Be("HDD");
        storage.CapacityValue.Should().Be(2);
        storage.CapacityUnit.Should().Be("TB");
        storage.Description.Should().Be("2 TB HDD");
    }
}
