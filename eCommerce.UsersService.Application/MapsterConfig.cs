using eCommerce.UsersService.Application.DTOs;
using eCommerce.UsersService.Domain.Entities;
using eCommerce.UsersService.Domain.Enums;
using Mapster;

namespace eCommerce.UsersService.Application;

/// <summary>
/// Mapster configuration.
/// </summary>
internal class MapsterConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<RegisterDTO, ApplicationUser>()
            .MapWith(src => ApplicationUser.NewInternal(
                src.Email,
                src.Password,
                src.PersonName,
                src.Gender.ToString()));

        config.NewConfig<SyncExternalUserDTO, ApplicationUser>()
            .MapWith(src => ApplicationUser.NewExternal(
                src.Id,
                src.AuthProvider,
                src.Email,
                src.PersonName));

        config.NewConfig<ApplicationUser, AuthenticationDTO>()
            .ConstructUsing(src => new AuthenticationDTO(
                src.Id,
                src.Email,
                src.PersonName,
                src.Gender != null ? Enum.Parse<GenderOptions>(src.Gender, true) : null,
                null))
            .GenerateMapper(MapType.Map);

        config.NewConfig<ApplicationUser, UserDTO>()
            .Map(dest => dest.UserId, src => src.Id);

        config.NewConfig<List<ApplicationUser>, List<UserDTO>>()
            .GenerateMapper(MapType.Map);
    }
}
