using eCommerce.Domain.Entities;
using eCommerce.Domain.Enums;
using Mapster;

namespace eCommerce.Application.DTOs;

/// <summary>
/// Data transfer object that represents user registration information.
/// </summary>
/// <param name="Email">The email address of the user.</param>
/// <param name="Password">The password of the user.</param>
/// <param name="PersonName">The full name of the user.</param>
/// <param name="Gender">The gender of the user.</param>
[AdaptTo(typeof(ApplicationUser)), GenerateMapper]
public record RegisterDTO(
    string Email,
    string Password,
    string PersonName,
    GenderOptions Gender);