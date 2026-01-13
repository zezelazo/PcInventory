using System.Text.RegularExpressions;
using PcInventory.Application.Abstractions.Services;
using PcInventory.Application.Common;

namespace PcInventory.Infrastructure.Services;

/// <summary>
/// Validates password complexity requirements.
/// </summary>
public sealed class PasswordValidator : IPasswordValidator
{
    private const int MinLength = 8;

    public Result ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return Result.ValidationError("Password is required");

        var errors = new List<string>();

        if (password.Length < MinLength)
            errors.Add($"Password must be at least {MinLength} characters long");

        if (!Regex.IsMatch(password, @"[A-Z]"))
            errors.Add("Password must contain at least one uppercase letter");

        if (!Regex.IsMatch(password, @"[a-z]"))
            errors.Add("Password must contain at least one lowercase letter");

        if (!Regex.IsMatch(password, @"[0-9]"))
            errors.Add("Password must contain at least one digit");

        if (!Regex.IsMatch(password, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]"))
            errors.Add("Password must contain at least one special character");

        if (errors.Count > 0)
            return Result.ValidationError(string.Join(". ", errors));

        return Result.Success();
    }
}
