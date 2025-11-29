using eCommerce.UsersService.API.DTOs;
using eCommerce.UsersService.Application.DTOs;
using eCommerce.UsersService.Domain.Enums;
using Mapster;

namespace eCommerce.UsersService.API;

/// <summary>
/// Mapster configuration.
/// </summary>
public class MapsterConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<RegisterRequest, RegisterDTO>()
            .ConstructUsing(src => new RegisterDTO(
                src.Email,
                src.Password,
                src.PersonName,
                !string.IsNullOrEmpty(src.Gender) ? Enum.Parse<GenderOptions>(src.Gender, true) : null));

        config.NewConfig<SyncExternalUserRequest, SyncExternalUserDTO>();

        config.NewConfig<AuthenticationDTO, AuthResponse>()
            .ConstructUsing(src => new AuthResponse(
                src.Id,
                src.Email,
                src.PersonName,
                src.Gender,
                src.Token));

        config.NewConfig<List<UserDTO>, List<UserResponse>>()
            .GenerateMapper(MapType.Map);
    }
}
