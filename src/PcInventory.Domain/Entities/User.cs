using PcInventory.Domain.Common;
using PcInventory.Domain.Constants;

namespace PcInventory.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string Role { get; private set; } = Roles.User;

    // Navigation
    public ICollection<Computer> Computers { get; private set; } = new List<Computer>();

    private User() { }

    public User(string email, string passwordHash, string role)
    {
        UpdateEmail(email);
        SetPasswordHash(passwordHash);
        SetRole(role);
    }

    public void UpdateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required", nameof(email));

        Email = email.Trim().ToLowerInvariant();
    }

    public void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("PasswordHash is required", nameof(passwordHash));

        PasswordHash = passwordHash;
    }

    public void SetRole(string role)
    {
        if (string.IsNullOrWhiteSpace(role))
            throw new ArgumentException("Role is required", nameof(role));

        if (!Roles.All.Contains(role))
            throw new ArgumentException($"Invalid role '{role}'", nameof(role));

        Role = role;
    }
}
