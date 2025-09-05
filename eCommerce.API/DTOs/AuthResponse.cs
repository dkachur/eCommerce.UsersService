using eCommerce.Application.DTOs;
using eCommerce.Domain.Enums;
using Mapster;

namespace eCommerce.API.DTOs;

[AdaptFrom(typeof(AuthenticationDTO)), GenerateMapper]
public record AuthResponse(
    Guid Id,
    string Email,
    string PersonName,
    GenderOptions Gender,
    string Token);

