using FluentResults;

namespace eCommerce.UsersService.Application.Errors;

/// <summary>
/// Represents an error that occrus when user with specified email already registered using local registration.
/// </summary>
/// <param name="errorMessage">The error message.</param>
public class UserRegisteredUsingLocalError(string errorMessage) : Error(errorMessage)
{
    public static UserRegisteredUsingLocalError WithIdAndEmail(Guid id, string email)
        => new($"User with ID '{id}' and email '${email}' already registered using local authentication with password");
}
