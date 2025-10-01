using eCommerce.UsersService.Application.DTOs;
using Mapster;

namespace eCommerce.UsersService.API.DTOs;

[AdaptFrom(typeof(UserDTO)), GenerateMapper]
public record UserResponse(
    Guid UserId,
    string Email,
    string PersonName,
    string Gender);