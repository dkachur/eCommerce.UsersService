using eCommerce.UsersService.Application.DTOs;
using Mapster;

namespace eCommerce.UsersService.API.DTOs;

[AdaptTo(typeof(SyncExternalUserDTO)), GenerateMapper]
public record SyncExternalUserRequest(
    Guid Id,
    string AuthProvider,
    string Email,
    string PersonName);