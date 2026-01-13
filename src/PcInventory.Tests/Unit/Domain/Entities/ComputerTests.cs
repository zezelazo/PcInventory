using FluentAssertions;
using PcInventory.Domain.Entities;
using PcInventory.Domain.ValueObjects;
using Xunit;

namespace PcInventory.Tests.Unit.Domain.Entities;

public class ComputerTests
{
    private readonly Guid _ramId = Guid.NewGuid();
    private readonly Guid _storageId = Guid.NewGuid();
    private readonly Guid _mainBoardId = Guid.NewGuid();
    private readonly Guid _gpuId = Guid.NewGuid();
    private readonly Guid _psuId = Guid.NewGuid();
    private readonly Guid _processorId = Guid.NewGuid();
    private readonly Guid _userId = Guid.NewGuid();

    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateComputer()
    {
        // Arrange
        var weight = new Weight(5m, "kg");

        // Act
        var computer = new Computer(
            _ramId, _storageId, _mainBoardId, _gpuId, _psuId, _processorId, weight, _userId);

        // Assert
        computer.Id.Should().NotBeEmpty();
        computer.RamId.Should().Be(_ramId);
        computer.StorageId.Should().Be(_storageId);
        computer.MainBoardId.Should().Be(_mainBoardId);
        computer.GpuId.Should().Be(_gpuId);
        computer.PsuId.Should().Be(_psuId);
        computer.ProcessorId.Should().Be(_processorId);
        computer.CreatedByUserId.Should().Be(_userId);
        computer.WeightKg.Should().Be(5m);
        computer.WeightUnit.Should().Be("kg");
    }

    [Fact]
    public void Constructor_WithPoundsWeight_ShouldConvertToKilograms()
    {
        // Arrange
        var weight = new Weight(10m, "lb");

        // Act
        var computer = new Computer(
            _ramId, _storageId, _mainBoardId, _gpuId, _psuId, _processorId, weight, _userId);

        // Assert
        computer.WeightKg.Should().BeApproximately(4.536m, 0.001m);
        computer.WeightUnit.Should().Be("lb");
    }

    [Fact]
    public void Constructor_WithEmptyUserId_ShouldThrowArgumentException()
    {
        // Arrange
        var weight = new Weight(5m, "kg");

        // Act
        var act = () => new Computer(
            _ramId, _storageId, _mainBoardId, _gpuId, _psuId, _processorId, weight, Guid.Empty);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*CreatedByUserId*");
    }

    [Theory]
    [InlineData("ramId")]
    [InlineData("storageId")]
    [InlineData("mainBoardId")]
    [InlineData("gpuId")]
    [InlineData("psuId")]
    [InlineData("processorId")]
    public void Constructor_WithEmptyComponentId_ShouldThrowArgumentException(string componentName)
    {
        // Arrange
        var weight = new Weight(5m, "kg");
        var ramId = componentName == "ramId" ? Guid.Empty : _ramId;
        var storageId = componentName == "storageId" ? Guid.Empty : _storageId;
        var mainBoardId = componentName == "mainBoardId" ? Guid.Empty : _mainBoardId;
        var gpuId = componentName == "gpuId" ? Guid.Empty : _gpuId;
        var psuId = componentName == "psuId" ? Guid.Empty : _psuId;
        var processorId = componentName == "processorId" ? Guid.Empty : _processorId;

        // Act
        var act = () => new Computer(
            ramId, storageId, mainBoardId, gpuId, psuId, processorId, weight, _userId);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void UpdateComponents_WithValidIds_ShouldUpdateAllComponents()
    {
        // Arrange
        var weight = new Weight(5m, "kg");
        var computer = new Computer(
            _ramId, _storageId, _mainBoardId, _gpuId, _psuId, _processorId, weight, _userId);

        var newRamId = Guid.NewGuid();
        var newStorageId = Guid.NewGuid();
        var newMainBoardId = Guid.NewGuid();
        var newGpuId = Guid.NewGuid();
        var newPsuId = Guid.NewGuid();
        var newProcessorId = Guid.NewGuid();

        // Act
        computer.UpdateComponents(newRamId, newStorageId, newMainBoardId, newGpuId, newPsuId, newProcessorId);

        // Assert
        computer.RamId.Should().Be(newRamId);
        computer.StorageId.Should().Be(newStorageId);
        computer.MainBoardId.Should().Be(newMainBoardId);
        computer.GpuId.Should().Be(newGpuId);
        computer.PsuId.Should().Be(newPsuId);
        computer.ProcessorId.Should().Be(newProcessorId);
    }

    [Fact]
    public void UpdateWeight_WithNewWeight_ShouldUpdateWeightProperties()
    {
        // Arrange
        var weight = new Weight(5m, "kg");
        var computer = new Computer(
            _ramId, _storageId, _mainBoardId, _gpuId, _psuId, _processorId, weight, _userId);

        var newWeight = new Weight(10m, "lb");

        // Act
        computer.UpdateWeight(newWeight);

        // Assert
        computer.WeightKg.Should().BeApproximately(4.536m, 0.001m);
        computer.WeightUnit.Should().Be("lb");
    }

    [Fact]
    public void SetOwner_WithValidUserId_ShouldUpdateOwner()
    {
        // Arrange
        var weight = new Weight(5m, "kg");
        var computer = new Computer(
            _ramId, _storageId, _mainBoardId, _gpuId, _psuId, _processorId, weight, _userId);

        var newUserId = Guid.NewGuid();

        // Act
        computer.SetOwner(newUserId);

        // Assert
        computer.CreatedByUserId.Should().Be(newUserId);
    }

    [Fact]
    public void SetOwner_WithEmptyGuid_ShouldThrowArgumentException()
    {
        // Arrange
        var weight = new Weight(5m, "kg");
        var computer = new Computer(
            _ramId, _storageId, _mainBoardId, _gpuId, _psuId, _processorId, weight, _userId);

        // Act
        var act = () => computer.SetOwner(Guid.Empty);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*CreatedByUserId*");
    }
}
