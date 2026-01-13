using PcInventory.Application.DTOs;
using PcInventory.Domain.Entities;

namespace PcInventory.Application.Abstractions.Services;

/// <summary>
/// Service for generating JWT authentication tokens.
/// </summary>
public interface IJwtTokenGenerator
{
    /// <summary>
    /// Generates a JWT token for the specified user.
    /// </summary>
    /// <param name="user">The user to generate a token for.</param>
    /// <returns>An authentication response containing the token and expiration.</returns>
    AuthResponse GenerateToken(User user);
}
