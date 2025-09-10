using eCommerce.UsersService.Domain.Entities;
using eCommerce.UsersService.Domain.Enums;
using Mapster;

namespace eCommerce.UsersService.Application.DTOs;

/// <summary>
/// Data transfer object that represents user authentication information.
/// </summary>
/// <param name="Id">The ID of the user.</param>
/// <param name="Email">The email address of the user.</param>
/// <param name="PersonName">The full name of the user.</param>
/// <param name="Gender">The gender of the user.</param>
/// <param name="Token">The access token for user account.</param>
[AdaptFrom(typeof(ApplicationUser))]
public record AuthenticationDTO(
    Guid Id,
    string Email,
    string PersonName,
    GenderOptions? Gender,
    string? Token);
