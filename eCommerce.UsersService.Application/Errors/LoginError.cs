using FluentResults;

namespace eCommerce.UsersService.Application.Errors;

/// <summary>
/// Represents an error that occurs during login process.
/// </summary>
/// <param name="message">The error message.</param>
public class LoginError(string message) : Error(message) { }

