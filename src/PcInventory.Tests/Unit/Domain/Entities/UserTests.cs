using FluentAssertions;
using PcInventory.Domain.Constants;
using PcInventory.Domain.Entities;
using Xunit;

namespace PcInventory.Tests.Unit.Domain.Entities;

public class UserTests
{
    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateUser()
    {
        // Arrange & Act
        var user = new User("test@example.com", "hashedPassword123", Roles.User);

        // Assert
        user.Id.Should().NotBeEmpty();
        user.Email.Should().Be("test@example.com");
        user.PasswordHash.Should().Be("hashedPassword123");
        user.Role.Should().Be(Roles.User);
    }

    [Fact]
    public void Constructor_WithAdminRole_ShouldCreateAdminUser()
    {
        // Arrange & Act
        var user = new User("admin@example.com", "hashedPassword123", Roles.Admin);

        // Assert
        user.Role.Should().Be(Roles.Admin);
    }

    [Fact]
    public void Constructor_ShouldNormalizeEmailToLowercase()
    {
        // Arrange & Act
        var user = new User("TEST@EXAMPLE.COM", "hashedPassword123", Roles.User);

        // Assert
        user.Email.Should().Be("test@example.com");
    }

    [Fact]
    public void Constructor_ShouldTrimEmail()
    {
        // Arrange & Act
        var user = new User("  test@example.com  ", "hashedPassword123", Roles.User);

        // Assert
        user.Email.Should().Be("test@example.com");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidEmail_ShouldThrowArgumentException(string? email)
    {
        // Arrange & Act
        var act = () => new User(email!, "hashedPassword123", Roles.User);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithParameterName("email");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidPasswordHash_ShouldThrowArgumentException(string? passwordHash)
    {
        // Arrange & Act
        var act = () => new User("test@example.com", passwordHash!, Roles.User);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithParameterName("passwordHash");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidRole_ShouldThrowArgumentException(string? role)
    {
        // Arrange & Act
        var act = () => new User("test@example.com", "hashedPassword123", role!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithParameterName("role");
    }

    [Fact]
    public void Constructor_WithUnknownRole_ShouldThrowArgumentException()
    {
        // Arrange & Act
        var act = () => new User("test@example.com", "hashedPassword123", "SuperAdmin");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Invalid role*");
    }

    [Fact]
    public void UpdateEmail_WithValidEmail_ShouldUpdateEmail()
    {
        // Arrange
        var user = new User("old@example.com", "hashedPassword123", Roles.User);

        // Act
        user.UpdateEmail("new@example.com");

        // Assert
        user.Email.Should().Be("new@example.com");
    }

    [Fact]
    public void UpdateEmail_WithInvalidEmail_ShouldThrowArgumentException()
    {
        // Arrange
        var user = new User("test@example.com", "hashedPassword123", Roles.User);

        // Act
        var act = () => user.UpdateEmail("");

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void SetPasswordHash_WithValidHash_ShouldUpdatePasswordHash()
    {
        // Arrange
        var user = new User("test@example.com", "oldHash", Roles.User);

        // Act
        user.SetPasswordHash("newHash");

        // Assert
        user.PasswordHash.Should().Be("newHash");
    }

    [Fact]
    public void SetRole_WithValidRole_ShouldUpdateRole()
    {
        // Arrange
        var user = new User("test@example.com", "hashedPassword123", Roles.User);

        // Act
        user.SetRole(Roles.Admin);

        // Assert
        user.Role.Should().Be(Roles.Admin);
    }

    [Fact]
    public void Computers_ShouldBeInitializedAsEmptyCollection()
    {
        // Arrange & Act
        var user = new User("test@example.com", "hashedPassword123", Roles.User);

        // Assert
        user.Computers.Should().NotBeNull();
        user.Computers.Should().BeEmpty();
    }
}
