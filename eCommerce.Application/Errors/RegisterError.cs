using FluentResults;

namespace eCommerce.Application.Errors;

/// <summary>
/// Represents an error that occurs during registration process.
/// </summary>
/// <param name="message">The error message.</param>
public class RegisterError(string message) : Error(message) { }

