using FluentAssertions;
using FluentValidation.TestHelper;
using PcInventory.Application.Features.Computer.Commands;
using PcInventory.Application.Features.Computer.Commands.Validators;
using Xunit;

namespace PcInventory.Tests.Unit.Application.Validators;

public class UpdateComputerCommandValidatorTests
{
    private readonly UpdateComputerCommandValidator _validator = new();

    [Fact]
    public void Validate_WithValidCommand_ShouldNotHaveErrors()
    {
        // Arrange
        var command = new UpdateComputerCommand(
            Id: Guid.NewGuid(),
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
    public void Validate_WithEmptyId_ShouldHaveError()
    {
        // Arrange
        var command = new UpdateComputerCommand(
            Id: Guid.Empty,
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
        result.ShouldHaveValidationErrorFor(x => x.Id)
            .WithErrorMessage("Computer ID is required");
    }

    [Fact]
    public void Validate_WithEmptyComponentIds_ShouldHaveErrors()
    {
        // Arrange
        var command = new UpdateComputerCommand(
            Id: Guid.NewGuid(),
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
    public void Validate_WithInvalidWeightValue_ShouldHaveError(decimal weightValue)
    {
        // Arrange
        var command = new UpdateComputerCommand(
            Id: Guid.NewGuid(),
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
    [InlineData("oz")]
    [InlineData("invalid")]
    public void Validate_WithInvalidWeightUnit_ShouldHaveError(string weightUnit)
    {
        // Arrange
        var command = new UpdateComputerCommand(
            Id: Guid.NewGuid(),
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
        result.ShouldHaveValidationErrorFor(x => x.WeightUnit);
    }
}
