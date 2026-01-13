using FluentAssertions;
using FluentValidation.TestHelper;
using PcInventory.Application.Features.Computer.Commands;
using PcInventory.Application.Features.Computer.Commands.Validators;
using Xunit;

namespace PcInventory.Tests.Unit.Application.Validators;

public class CreateComputerCommandValidatorTests
{
    private readonly CreateComputerCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_ShouldNotHaveErrors()
    {
        // Arrange
        var command = new CreateComputerCommand(
            RamId: Guid.NewGuid(),
            StorageId: Guid.NewGuid(),
            MainBoardId: Guid.NewGuid(),
            GpuId: Guid.NewGuid(),
            PsuId: Guid.NewGuid(),
            ProcessorId: Guid.NewGuid(),
            WeightValue: 5m,
            WeightUnit: "kg");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyRamId_ShouldHaveError()
    {
        // Arrange
        var command = new CreateComputerCommand(
            RamId: Guid.Empty,
            StorageId: Guid.NewGuid(),
            MainBoardId: Guid.NewGuid(),
            GpuId: Guid.NewGuid(),
            PsuId: Guid.NewGuid(),
            ProcessorId: Guid.NewGuid(),
            WeightValue: 5m,
            WeightUnit: "kg");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.RamId);
    }

    [Fact]
    public void Validate_WithEmptyStorageId_ShouldHaveError()
    {
        // Arrange
        var command = new CreateComputerCommand(
            RamId: Guid.NewGuid(),
            StorageId: Guid.Empty,
            MainBoardId: Guid.NewGuid(),
            GpuId: Guid.NewGuid(),
            PsuId: Guid.NewGuid(),
            ProcessorId: Guid.NewGuid(),
            WeightValue: 5m,
            WeightUnit: "kg");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.StorageId);
    }

    [Fact]
    public void Validate_WithAllEmptyComponentIds_ShouldHaveMultipleErrors()
    {
        // Arrange
        var command = new CreateComputerCommand(
            RamId: Guid.Empty,
            StorageId: Guid.Empty,
            MainBoardId: Guid.Empty,
            GpuId: Guid.Empty,
            PsuId: Guid.Empty,
            ProcessorId: Guid.Empty,
            WeightValue: 5m,
            WeightUnit: "kg");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.RamId);
        result.ShouldHaveValidationErrorFor(x => x.StorageId);
        result.ShouldHaveValidationErrorFor(x => x.MainBoardId);
        result.ShouldHaveValidationErrorFor(x => x.GpuId);
        result.ShouldHaveValidationErrorFor(x => x.PsuId);
        result.ShouldHaveValidationErrorFor(x => x.ProcessorId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_WithInvalidWeightValue_ShouldHaveError(decimal weightValue)
    {
        // Arrange
        var command = new CreateComputerCommand(
            RamId: Guid.NewGuid(),
            StorageId: Guid.NewGuid(),
            MainBoardId: Guid.NewGuid(),
            GpuId: Guid.NewGuid(),
            PsuId: Guid.NewGuid(),
            ProcessorId: Guid.NewGuid(),
            WeightValue: weightValue,
            WeightUnit: "kg");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.WeightValue);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Validate_WithEmptyWeightUnit_ShouldHaveError(string? weightUnit)
    {
        // Arrange
        var command = new CreateComputerCommand(
            RamId: Guid.NewGuid(),
            StorageId: Guid.NewGuid(),
            MainBoardId: Guid.NewGuid(),
            GpuId: Guid.NewGuid(),
            PsuId: Guid.NewGuid(),
            ProcessorId: Guid.NewGuid(),
            WeightValue: 5m,
            WeightUnit: weightUnit!);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.WeightUnit);
    }

    [Theory]
    [InlineData("oz")]
    [InlineData("grams")]
    [InlineData("tons")]
    public void Validate_WithInvalidWeightUnit_ShouldHaveError(string weightUnit)
    {
        // Arrange
        var command = new CreateComputerCommand(
            RamId: Guid.NewGuid(),
            StorageId: Guid.NewGuid(),
            MainBoardId: Guid.NewGuid(),
            GpuId: Guid.NewGuid(),
            PsuId: Guid.NewGuid(),
            ProcessorId: Guid.NewGuid(),
            WeightValue: 5m,
            WeightUnit: weightUnit);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.WeightUnit)
            .WithErrorMessage("Weight unit must be: kg, lb, lbs");
    }

    [Theory]
    [InlineData("kg")]
    [InlineData("lb")]
    [InlineData("lbs")]
    [InlineData("KG")]
    [InlineData("LB")]
    [InlineData("LBS")]
    public void Validate_WithValidWeightUnits_ShouldNotHaveError(string weightUnit)
    {
        // Arrange
        var command = new CreateComputerCommand(
            RamId: Guid.NewGuid(),
            StorageId: Guid.NewGuid(),
            MainBoardId: Guid.NewGuid(),
            GpuId: Guid.NewGuid(),
            PsuId: Guid.NewGuid(),
            ProcessorId: Guid.NewGuid(),
            WeightValue: 5m,
            WeightUnit: weightUnit);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.WeightUnit);
    }
}
