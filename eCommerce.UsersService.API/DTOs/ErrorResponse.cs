namespace eCommerce.UsersService.API.DTOs;

/// <summary>
/// Represents the error response with error message.
/// </summary>
/// <param name="Message">The error message.</param>
public record ErrorResponse(string? Message);
