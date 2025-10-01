using FluentResults;

namespace eCommerce.UsersService.Application.Errors;

/// <summary>
/// Represents an error that occrus when user is not found.
/// </summary>
/// <param name="message">The error message.</param>
public class UserNotFoundError(string message) : Error(message) 
{
    public static UserNotFoundError WithId(Guid userId)
        => new($"User with id '{userId}' does not exist.");
}