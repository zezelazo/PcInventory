using FluentAssertions;
using PcInventory.Domain.Entities;
using Xunit;

namespace PcInventory.Tests.Unit.Domain.Entities;

public class MainBoardTests
{
    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateMainBoard()
    {
        // Arrange & Act
        var mainBoard = new MainBoard("ASUS", "ROG Strix", 4, 2, 1, 128);

        // Assert
        mainBoard.Id.Should().NotBeEmpty();
        mainBoard.Brand.Should().Be("ASUS");
        mainBoard.Model.Should().Be("ROG Strix");
        mainBoard.Usb2Count.Should().Be(4);
        mainBoard.Usb3Count.Should().Be(2);
        mainBoard.UsbCCount.Should().Be(1);
        mainBoard.MaxRamGb.Should().Be(128);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidBrand_ShouldThrowArgumentException(string? brand)
    {
        // Arrange & Act
        var act = () => new MainBoard(brand!, "Model", 4, 2, 1, 128);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Brand*");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidModel_ShouldThrowArgumentException(string? model)
    {
        // Arrange & Act
        var act = () => new MainBoard("ASUS", model!, 4, 2, 1, 128);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Model*");
    }

    [Theory]
    [InlineData(-1, 2, 1)]
    [InlineData(4, -1, 1)]
    [InlineData(4, 2, -1)]
    public void Constructor_WithNegativeUsbCounts_ShouldThrowArgumentOutOfRangeException(int usb2, int usb3, int usbC)
    {
        // Arrange & Act
        var act = () => new MainBoard("ASUS", "Model", usb2, usb3, usbC, 128);

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithMessage("*USB counts*");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithInvalidMaxRamGb_ShouldThrowArgumentOutOfRangeException(int maxRam)
    {
        // Arrange & Act
        var act = () => new MainBoard("ASUS", "Model", 4, 2, 1, maxRam);

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("maxRamGb");
    }

    [Fact]
    public void Update_WithValidParameters_ShouldUpdateAllProperties()
    {
        // Arrange
        var mainBoard = new MainBoard("ASUS", "ROG Strix", 4, 2, 1, 128);

        // Act
        mainBoard.Update("MSI", "MAG", 6, 4, 2, 256);

        // Assert
        mainBoard.Brand.Should().Be("MSI");
        mainBoard.Model.Should().Be("MAG");
        mainBoard.Usb2Count.Should().Be(6);
        mainBoard.Usb3Count.Should().Be(4);
        mainBoard.UsbCCount.Should().Be(2);
        mainBoard.MaxRamGb.Should().Be(256);
    }

    [Fact]
    public void Update_WithInvalidBrand_ShouldThrowArgumentException()
    {
        // Arrange
        var mainBoard = new MainBoard("ASUS", "ROG Strix", 4, 2, 1, 128);

        // Act
        var act = () => mainBoard.Update("", "Model", 4, 2, 1, 128);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void SupportedCpus_ShouldBeInitializedAsEmptyCollection()
    {
        // Arrange & Act
        var mainBoard = new MainBoard("ASUS", "ROG Strix", 4, 2, 1, 128);

        // Assert
        mainBoard.SupportedCpus.Should().NotBeNull();
        mainBoard.SupportedCpus.Should().BeEmpty();
    }

    [Fact]
    public void SupportedGpus_ShouldBeInitializedAsEmptyCollection()
    {
        // Arrange & Act
        var mainBoard = new MainBoard("ASUS", "ROG Strix", 4, 2, 1, 128);

        // Assert
        mainBoard.SupportedGpus.Should().NotBeNull();
        mainBoard.SupportedGpus.Should().BeEmpty();
    }
}
