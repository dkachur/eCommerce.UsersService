using eCommerce.Domain.Entities;

namespace eCommerce.Application.RepositoryContracts;

/// <summary>
/// Represents data access logic for managing User entities.
/// </summary>
public interface IUsersRepository
{
    /// <summary>
    /// Inserts a new city object into the data storage.
    /// </summary>
    /// <param name="user"><see cref="ApplicationUser"/> to insert.</param>
    /// <returns>The <see cref="ApplicationUser"/> object if insertion is successful; otherwise <c>null</c>.</returns>
    Task<ApplicationUser?> AddUser(ApplicationUser user);

    /// <summary>
    /// Retrieves a application user object with specified email and password.
    /// </summary>
    /// <param name="email">A user email address.</param>
    /// <param name="password">A user password.</param>
    /// <returns>The <see cref="ApplicationUser"/> object if found; otherwise, <c>null</c>.</returns>
    Task<ApplicationUser?> GetUser(string email, string password);
}
