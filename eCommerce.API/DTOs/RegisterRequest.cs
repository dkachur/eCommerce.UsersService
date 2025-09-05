using eCommerce.Application.DTOs;
using eCommerce.Domain.Enums;
using Mapster;

namespace eCommerce.API.DTOs;

[AdaptTo(typeof(RegisterDTO)), GenerateMapper]
public record RegisterRequest(
    string Email, 
    string Password,
    string PersonName,
    GenderOptions Gender);
