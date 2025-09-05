using eCommerce.Domain.Enums;

namespace eCommerce.Domain.Entities;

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
    /// Gets the password of the user.
    /// </summary>
    public string Password { get; private set; }

    /// <summary>
    /// Gets the full name of the user.
    /// </summary>
    public string PersonName { get; private set; }

    /// <summary>
    /// Gets the gender of the user.
    /// </summary>
    public GenderOptions Gender { get; private set; }

    /// <summary>
    /// Creates a new user with the specified details.
    /// </summary>
    public static ApplicationUser New(string email, string password, string personName, GenderOptions gender)
        => new()
        {
            Id = Guid.NewGuid(),
            Email = email,
            Password = password,
            PersonName = personName,
            Gender = gender
        };

    /// <summary>
    /// Reconstructs a user with the specified details (e.g., when loading from storage).
    /// </summary>
    public static ApplicationUser Restore(Guid id, string email, string password, string personName, GenderOptions gender)
    => new()
    {
        Id = id,
        Email = email,
        Password = password,
        PersonName = personName,
        Gender = gender
    };

    /// <summary>
    /// Required by EF Core.
    /// </summary>
    private ApplicationUser() { }
}
