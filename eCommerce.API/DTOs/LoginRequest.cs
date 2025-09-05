using eCommerce.Application.DTOs;
using Mapster;

namespace eCommerce.API.DTOs;

[AdaptTo(typeof(LoginDTO)), GenerateMapper]
public record LoginRequest(
    string Email, 
    string Password);
