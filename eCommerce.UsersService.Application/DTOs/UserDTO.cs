using eCommerce.UsersService.Domain.Entities;
using Mapster;

namespace eCommerce.UsersService.Application.DTOs;

[AdaptFrom(typeof(ApplicationUser)), GenerateMapper]
public record UserDTO(
    Guid UserId,
    string Email,
    string PersonName,
    string Gender);
