using FluentResults;

namespace eCommerce.UsersService.Application.Errors;

/// <summary>
/// Represents an error that occrus when user already exists.
/// </summary>
/// <param name="errorMessage">The error message.</param>
public class UserAlreadyExistsError(string errorMessage) : Error(errorMessage)
{
    public static UserAlreadyExistsError WithId(Guid userId)
        => new($"User with id '{userId}' already exists.");

    public static UserAlreadyExistsError WithEmail(string email)
    => new($"User with email '{email}' already exists.");
}
