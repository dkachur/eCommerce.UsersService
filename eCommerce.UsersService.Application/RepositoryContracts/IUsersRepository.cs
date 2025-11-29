using eCommerce.UsersService.Application.DTOs;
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
    Task<ApplicationUser?> AddUserAsync(ApplicationUser user);

    /// <summary>
    /// Retrieves an application user object with specified email.
    /// </summary>
    /// <param name="email">A user email address.</param>
    /// <returns>The <see cref="ApplicationUser"/> object if found; otherwise, <c>null</c>.</returns>
    Task<ApplicationUser?> GetUserAsync(string email);

    /// <summary>
    /// Retrieves an application user object with specified ID.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <returns>The <see cref="ApplicationUser"/> object if found; otherwise, <c>null</c>.</returns>
    Task<ApplicationUser?> GetUserAsync(Guid userId);

    /// <summary>
    /// Retrieves an application user objects with specified IDs.
    /// </summary>
    /// <param name="userIds">The unique identifiers of the users.</param>
    /// <returns>The list of the <see cref="ApplicationUser"/> objects if found; otherwise, an empty list.</returns>
    Task<List<ApplicationUser>> GetUsersByIdsAsync(IEnumerable<Guid> userIds);

    /// <summary>
    /// Retrieves an application user objects with specified ID or email address.
    /// </summary>
    /// <param name="id">The unique identifier of the user.</param>
    /// <param name="email">The email of the user.</param>
    /// <returns>The list of the <see cref="ApplicationUser"/> objects if found; otherwise, an empty list.</returns>
    Task<List<ApplicationUser>> GetUsersByIdOrEmail(Guid id, string email);

    /// <summary>
    /// Updates an external application user object with specified ID and email address.
    /// </summary>
    /// <param name="user">The external user to update.</param>
    /// <returns>The flag indicating whether external user was updated or not.</returns>
    Task<bool> UpdateExternalUser(ApplicationUser user);
}
