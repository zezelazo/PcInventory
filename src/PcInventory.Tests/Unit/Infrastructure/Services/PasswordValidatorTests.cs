using FluentAssertions;
using PcInventory.Infrastructure.Services;
using Xunit;

namespace PcInventory.Tests.Unit.Infrastructure.Services;

public class PasswordValidatorTests
{
    private readonly PasswordValidator _validator = new();

    [Fact]
    public void ValidatePassword_WithValidPassword_ShouldReturnSuccess()
    {
        // Arrange
        var password = "ValidP@ss1";

        // Act
        var result = _validator.ValidatePassword(password);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Error.Should().BeNull();
    }

    [Fact]
    public void ValidatePassword_WithNullPassword_ShouldReturnValidationError()
    {
        // Arrange
        string? password = null;

        // Act
        var result = _validator.ValidatePassword(password!);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("required");
    }

    [Fact]
    public void ValidatePassword_WithEmptyPassword_ShouldReturnValidationError()
    {
        // Arrange
        var password = "";

        // Act
        var result = _validator.ValidatePassword(password);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("required");
    }

    [Fact]
    public void ValidatePassword_WithShortPassword_ShouldReturnValidationError()
    {
        // Arrange
        var password = "Aa1@"; // Only 4 characters

        // Act
        var result = _validator.ValidatePassword(password);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("at least 8 characters");
    }

    [Fact]
    public void ValidatePassword_WithoutUppercase_ShouldReturnValidationError()
    {
        // Arrange
        var password = "validp@ss1"; // No uppercase

        // Act
        var result = _validator.ValidatePassword(password);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("uppercase");
    }

    [Fact]
    public void ValidatePassword_WithoutLowercase_ShouldReturnValidationError()
    {
        // Arrange
        var password = "VALIDP@SS1"; // No lowercase

        // Act
        var result = _validator.ValidatePassword(password);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("lowercase");
    }

    [Fact]
    public void ValidatePassword_WithoutDigit_ShouldReturnValidationError()
    {
        // Arrange
        var password = "ValidP@ss"; // No digit

        // Act
        var result = _validator.ValidatePassword(password);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("digit");
    }

    [Fact]
    public void ValidatePassword_WithoutSpecialCharacter_ShouldReturnValidationError()
    {
        // Arrange
        var password = "ValidPass1"; // No special character

        // Act
        var result = _validator.ValidatePassword(password);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("special character");
    }

    [Theory]
    [InlineData("P@ssword123")]
    [InlineData("MyStr0ng!Pass")]
    [InlineData("Test_123#ABC")]
    [InlineData("Valid&P4ss")]
    public void ValidatePassword_WithVariousValidPasswords_ShouldReturnSuccess(string password)
    {
        // Act
        var result = _validator.ValidatePassword(password);

        // Assert
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void ValidatePassword_WithMultipleViolations_ShouldReturnAllErrors()
    {
        // Arrange
        var password = "abc"; // Too short, no uppercase, no digit, no special char

        // Act
        var result = _validator.ValidatePassword(password);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("8 characters");
        result.Error.Should().Contain("uppercase");
        result.Error.Should().Contain("digit");
        result.Error.Should().Contain("special character");
    }
}
