using eCommerce.UsersService.Application.DTOs;
using Mapster;

namespace eCommerce.UsersService.API.DTOs;

/// <summary>
/// Represents the user login request.
/// </summary>
/// <param name="Email">The email address of the user.</param>
/// <param name="Password">The password of the user.</param>
[AdaptTo(typeof(LoginDTO)), GenerateMapper]
public record LoginRequest(
    string Email, 
    string Password);
