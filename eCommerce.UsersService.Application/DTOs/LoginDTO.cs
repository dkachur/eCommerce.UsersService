namespace eCommerce.UsersService.Application.DTOs;

/// <summary>
/// Data transfer object that represents user login information.
/// </summary>
/// <param name="Email">The email address of the user.</param>
/// <param name="Password">The password of the user.</param>
public record LoginDTO(
    string Email,
    string Password);