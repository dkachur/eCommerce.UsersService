using eCommerce.UsersService.Domain.Enums;

namespace eCommerce.UsersService.Domain.Entities;

/// <summary>
/// Represents an application user.
/// </summary>
public class ApplicationUser
{
    /// <summary>
    /// Gets the unique identifier of the user.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets the flag indicating whether this user account is external.
    /// </summary>
    public bool IsExternal { get; private set; }

    /// <summary>
    /// Gets the authentication provider name.
    /// </summary>
    public string? AuthProvider { get; private set; }

    /// <summary>
    /// Gets the email address of the user.
    /// </summary>
    public string Email { get; private set; }

    /// <summary>
    /// Gets the password hash of the user.
    /// </summary>
    public string? PasswordHash { get; private set; }

    /// <summary>
    /// Gets the full name of the user.
    /// </summary>
    public string PersonName { get; private set; }

    /// <summary>
    /// Gets the gender of the user.
    /// </summary>
    public string? Gender { get; private set; }

    /// <summary>
    /// Creates a new internal user with the specified details.
    /// </summary>
    public static ApplicationUser NewInternal(string email, string passwordHash, string personName, string? gender)
        => new()
        {
            Id = Guid.NewGuid(),
            IsExternal = false,
            Email = email,
            PasswordHash = passwordHash,
            PersonName = personName,
            Gender = gender
        };

    /// <summary>
    /// Creates a new external user with the specified details. 
    /// Use this when authentication is done through external sevices (e.g., Microsoft), so user dont need password.
    /// </summary>
    public static ApplicationUser NewExternal(Guid externalId, string authProviderName, string email, string personName)
        => new()
        {
            Id = externalId,
            IsExternal = true,
            AuthProvider = authProviderName,
            Email = email,
            PersonName = personName,
            Gender = GenderOptions.Other.ToString()
        };

    /// <summary>
    /// Reconstructs a user with the specified details (e.g., when loading from storage).
    /// </summary>
    public static ApplicationUser Restore(Guid id, bool isExternal, string authProvider, string email, string passwordHash, string personName, string gender)
        => new()
        {
            Id = id,
            IsExternal = isExternal,
            AuthProvider = authProvider,
            Email = email,
            PasswordHash = passwordHash,
            PersonName = personName,
            Gender = gender
        };

    /// <summary>
    /// Required by EF Core.
    /// </summary>
    private ApplicationUser() { }
}
