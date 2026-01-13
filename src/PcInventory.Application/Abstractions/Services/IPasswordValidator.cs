using PcInventory.Application.Common;

namespace PcInventory.Application.Abstractions.Services;

/// <summary>
/// Service for validating password complexity requirements.
/// </summary>
public interface IPasswordValidator
{
    /// <summary>
    /// Validates that a password meets all complexity requirements.
    /// </summary>
    /// <param name="password">The password to validate.</param>
    /// <returns>A result indicating success or containing validation error messages.</returns>
    Result ValidatePassword(string password);
}
