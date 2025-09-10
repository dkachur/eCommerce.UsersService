using eCommerce.UsersService.Application.DTOs;
using eCommerce.UsersService.Domain.Enums;
using Mapster;

namespace eCommerce.UsersService.API.DTOs;

/// <summary>
/// Represents the authorization response.
/// </summary>
/// <param name="Id">The ID of the user.</param>
/// <param name="Email">The email address of the user.</param>
/// <param name="PersonName">The person name of the user.</param>
/// <param name="Gender">The gender of the user.</param>
/// <param name="Token">The access token.</param>
[AdaptFrom(typeof(AuthenticationDTO)), GenerateMapper]
public record AuthResponse(
    Guid Id,
    string Email,
    string PersonName,
    GenderOptions? Gender,
    string? Token);

