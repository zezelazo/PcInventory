using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Application.Abstractions.Services;
using PcInventory.Application.Common;
using PcInventory.Application.DTOs;
using PcInventory.Domain.Constants;
using PcInventory.Domain.Entities;

namespace PcInventory.Infrastructure.Services;

public sealed class AuthService : IAuthService
{
    private readonly IInventoryDbContext _db;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IPasswordValidator _passwordValidator;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IInventoryDbContext db,
        IPasswordHasher<User> passwordHasher,
        IPasswordValidator passwordValidator,
        IJwtTokenGenerator jwtTokenGenerator,
        ILogger<AuthService> logger)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _passwordValidator = passwordValidator;
        _jwtTokenGenerator = jwtTokenGenerator;
        _logger = logger;
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedEmail))
            return Result<AuthResponse>.ValidationError("Email is required");

        if (string.IsNullOrWhiteSpace(request.Password))
            return Result<AuthResponse>.ValidationError("Password is required");

        var passwordValidation = _passwordValidator.ValidatePassword(request.Password);
        if (!passwordValidation.IsSuccess)
            return Result<AuthResponse>.ValidationError(passwordValidation.Error!);

        var role = string.IsNullOrWhiteSpace(request.Role) ? Roles.User : request.Role.Trim();
        if (!Roles.All.Contains(role))
            return Result<AuthResponse>.ValidationError($"Invalid role '{role}'");

        if (role == Roles.Admin)
        {
            var adminExists = await _db.Users.AnyAsync(x => x.Role == Roles.Admin, cancellationToken);
            if (adminExists)
                return Result<AuthResponse>.Conflict("An admin user already exists");
        }

        var exists = await _db.Users.AnyAsync(x => x.Email == normalizedEmail, cancellationToken);
        if (exists)
            return Result<AuthResponse>.Conflict("User already exists");

        var user = new User(normalizedEmail, string.Empty, role);
        user.SetPasswordHash(_passwordHasher.HashPassword(user, request.Password));

        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {UserId} registered successfully with role {Role}", user.Id, role);

        return Result<AuthResponse>.Success(_jwtTokenGenerator.GenerateToken(user));
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedEmail))
            return Result<AuthResponse>.ValidationError("Email is required");

        var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);
        if (user is null)
        {
            _logger.LogWarning("Login attempt for non-existent user: {Email}", normalizedEmail);
            return Result<AuthResponse>.Unauthorized("Invalid credentials");
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Failed login attempt for user: {UserId}", user.Id);
            return Result<AuthResponse>.Unauthorized("Invalid credentials");
        }

        _logger.LogInformation("User {UserId} logged in successfully", user.Id);

        return Result<AuthResponse>.Success(_jwtTokenGenerator.GenerateToken(user));
    }

    public async Task<Result> ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.CurrentPassword))
            return Result.ValidationError("Current password is required");

        if (string.IsNullOrWhiteSpace(request.NewPassword))
            return Result.ValidationError("New password is required");

        var passwordValidation = _passwordValidator.ValidatePassword(request.NewPassword);
        if (!passwordValidation.IsSuccess)
            return Result.ValidationError(passwordValidation.Error!);

        var user = await _db.Users.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
        if (user is null)
        {
            _logger.LogWarning("Change password attempt for non-existent user: {UserId}", userId);
            return Result.NotFound("User not found");
        }

        var verifyResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword);
        if (verifyResult == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Change password failed - incorrect current password for user: {UserId}", userId);
            return Result.Unauthorized("Current password is incorrect");
        }

        user.SetPasswordHash(_passwordHasher.HashPassword(user, request.NewPassword));
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {UserId} changed password successfully", userId);

        return Result.Success();
    }
}
