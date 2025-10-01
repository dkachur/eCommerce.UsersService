using eCommerce.UsersService.Domain.Entities;

namespace eCommerce.UsersService.Application.RepositoryContracts;

/// <summary>
/// Represents data access logic for managing User entities.
/// </summary>
public interface IUsersRepository
{
    /// <summary>
    /// Inserts a new user object into the data storage.
    /// </summary>
    /// <param name="user"><see cref="ApplicationUser"/> to insert.</param>
    /// <returns>The <see cref="ApplicationUser"/> object if insertion is successful; otherwise <c>null</c>.</returns>
    Task<ApplicationUser?> AddUser(ApplicationUser user);

    /// <summary>
    /// Retrieves a application user object with specified email.
    /// </summary>
    /// <param name="email">A user email address.</param>
    /// <returns>The <see cref="ApplicationUser"/> object if found; otherwise, <c>null</c>.</returns>
    Task<ApplicationUser?> GetUser(string email);

    /// <summary>
    /// Retrieves a application user object with specified id.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <returns>The <see cref="ApplicationUser"/> object if found; otherwise, <c>null</c>.</returns>
    Task<ApplicationUser?> GetUser(Guid userId);
}
