using FluentAssertions;
using PcInventory.Domain.Exceptions;
using Xunit;

namespace PcInventory.Tests.Unit.Domain.Exceptions;

public class DomainExceptionTests
{
    [Fact]
    public void DomainException_WithMessage_ShouldSetMessageAndDefaultCode()
    {
        // Arrange & Act
        var exception = new DomainException("Test error");

        // Assert
        exception.Message.Should().Be("Test error");
        exception.Code.Should().Be("DOMAIN_ERROR");
    }

    [Fact]
    public void DomainException_WithMessageAndCode_ShouldSetBoth()
    {
        // Arrange & Act
        var exception = new DomainException("Test error", "CUSTOM_CODE");

        // Assert
        exception.Message.Should().Be("Test error");
        exception.Code.Should().Be("CUSTOM_CODE");
    }

    [Fact]
    public void EntityNotFoundException_ShouldContainEntityTypeAndId()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var exception = new EntityNotFoundException("Computer", id);

        // Assert
        exception.EntityType.Should().Be("Computer");
        exception.EntityId.Should().Be(id);
        exception.Code.Should().Be("ENTITY_NOT_FOUND");
        exception.Message.Should().Contain("Computer");
        exception.Message.Should().Contain(id.ToString());
    }

    [Fact]
    public void EntityNotFoundException_ForGeneric_ShouldCreateCorrectException()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var exception = EntityNotFoundException.For<TestEntity>(id);

        // Assert
        exception.EntityType.Should().Be("TestEntity");
        exception.EntityId.Should().Be(id);
    }

    [Fact]
    public void BusinessRuleException_ShouldContainRuleName()
    {
        // Arrange & Act
        var exception = new BusinessRuleException("MinimumAge", "User must be at least 18 years old");

        // Assert
        exception.RuleName.Should().Be("MinimumAge");
        exception.Code.Should().Be("BUSINESS_RULE_VIOLATION");
        exception.Message.Should().Contain("18 years");
    }

    [Fact]
    public void ConcurrencyException_ShouldContainEntityTypeAndId()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var exception = new ConcurrencyException("Computer", id);

        // Assert
        exception.EntityType.Should().Be("Computer");
        exception.EntityId.Should().Be(id);
        exception.Code.Should().Be("CONCURRENCY_CONFLICT");
        exception.Message.Should().Contain("concurrency conflict");
    }

    [Fact]
    public void ConcurrencyException_ForGeneric_ShouldCreateCorrectException()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var exception = ConcurrencyException.For<TestEntity>(id);

        // Assert
        exception.EntityType.Should().Be("TestEntity");
        exception.EntityId.Should().Be(id);
    }

    private class TestEntity { }
}
