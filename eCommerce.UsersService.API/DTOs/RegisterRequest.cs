using eCommerce.UsersService.Application.DTOs;
using Mapster;

namespace eCommerce.UsersService.API.DTOs;

/// <summary>
/// Represents the user register request.
/// </summary>
/// <param name="Email">The email address of the user.</param>
/// <param name="Password">The password of the user.</param>
/// <param name="PersonName">The person name of the user.</param>
/// <param name="Gender">The gender of the user ("Male", "Female", "Other") or null/empty if unspecified.</param>
[AdaptTo(typeof(RegisterDTO)), GenerateMapper]
public record RegisterRequest(
    string Email, 
    string Password,
    string PersonName,
    string? Gender);
