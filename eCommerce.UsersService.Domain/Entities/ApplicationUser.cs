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
    /// Gets the email address of the user.
    /// </summary>
    public string Email { get; private set; }

    /// <summary>
    /// Gets the password hash of the user.
    /// </summary>
    public string PasswordHash { get; private set; }

    /// <summary>
    /// Gets the full name of the user.
    /// </summary>
    public string PersonName { get; private set; }

    /// <summary>
    /// Gets the gender of the user.
    /// </summary>
    public string? Gender { get; private set; }

    /// <summary>
    /// Creates a new user with the specified details.
    /// </summary>
    public static ApplicationUser New(string email, string passwordHash, string personName, string? gender)
        => new()
        {
            Id = Guid.NewGuid(),
            Email = email,
            PasswordHash = passwordHash,
            PersonName = personName,
            Gender = gender
        };

    /// <summary>
    /// Reconstructs a user with the specified details (e.g., when loading from storage).
    /// </summary>
    public static ApplicationUser Restore(Guid id, string email, string passwordHash, string personName, string gender)
        => new()
        {
            Id = id,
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
