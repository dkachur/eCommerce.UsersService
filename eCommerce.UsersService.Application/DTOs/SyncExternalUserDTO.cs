using eCommerce.UsersService.Domain.Entities;
using Mapster;

namespace eCommerce.UsersService.Application.DTOs;

[AdaptTo(typeof(ApplicationUser)), AdaptTo(typeof(UserDTO)), GenerateMapper]
public record SyncExternalUserDTO(
    Guid Id,
    string AuthProvider,
    string Email,
    string PersonName);