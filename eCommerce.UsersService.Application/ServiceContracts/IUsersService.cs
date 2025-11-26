using eCommerce.UsersService.Application.DTOs;
using FluentResults;

namespace eCommerce.UsersService.Application.ServiceContracts;

/// <summary>
/// Defines methods for user registration and authentication operations.
/// </summary>
public interface IUsersService
{
    /// <summary>
    /// Creates a new user and adds it to the storage.
    /// </summary>
    /// <param name="registerDto">The user registration data.</param>
    /// <returns>
    /// A result containing an <see cref="AuthenticationDTO"/> with registered user data if successful;
    /// otherwise, a result containing an error.
    /// </returns>
    Task<Result<AuthenticationDTO>> RegisterAsync(RegisterDTO registerDto);

    /// <summary>
    /// Authenticates a user using the provided login data.
    /// </summary>
    /// <param name="loginDto">The user login data.</param>
    /// <returns>
    /// A result containing an <see cref="AuthenticationDTO"/> with user data if login is successful;
    /// otherwise, a result containing an error.
    /// </returns>
    Task<Result<AuthenticationDTO>> LoginAsync(LoginDTO loginDto);

    /// <summary>
    /// Retrieves a user with specified IDs.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <returns>
    /// A result containing an <see cref="UserDTO"/> with user data if found;
    /// otherwise, a result containing an error.
    /// </returns>
    Task<Result<UserDTO>> GetUserAsync(Guid userId);

    /// <summary>
    /// Retrieves users with specified IDs.
    /// </summary>
    /// <param name="userIds">The unique identifiers of users to retrieve.</param>
    /// <returns>
    /// A result containing a list of <see cref="UserDTO"/> corresponding to the specified IDs;
    /// otherwise, a result containing an error.
    /// </returns>
    Task<Result<List<UserDTO>>> GetUsersByIdsAsync(IEnumerable<Guid> userIds);

    /// <summary>
    /// Syncs external user.
    /// </summary>
    /// <param name="externalUser">The DTO containing details about external user account.</param>
    /// <returns>
    /// A result containing an <see cref="SyncUserResultDTO"/> with user data and sync result status if operation is successful;
    /// otherwise, a result containing an error.
    /// </returns>
    Task<Result<SyncUserResultDTO>> SyncExternalUserAsync(SyncExternalUserDTO externalUser);
}

