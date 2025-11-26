using FluentResults;

namespace eCommerce.UsersService.Application.Errors;

/// <summary>
/// Represents an error that occurs during database related operations.
/// </summary>
/// <param name="message">The error message.</param>
public class PersistenceError(string message) : Error(message) { }