using eCommerce.Application.DTOs;
using eCommerce.Domain.Entities;
using eCommerce.Domain.Enums;
using Mapster;

namespace eCommerce.Application;

/// <summary>
/// Mapster configuration.
/// </summary>
internal class MapsterConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<RegisterDTO, ApplicationUser>()
            .MapWith(src => ApplicationUser.New(
                src.Email,
                src.Password,
                src.PersonName,
                src.Gender.ToString()));

        config.NewConfig<ApplicationUser, AuthenticationDTO>()
            .ConstructUsing(src => new AuthenticationDTO(
                src.Id,
                src.Email,
                src.PersonName,
                src.Gender != null ? Enum.Parse<GenderOptions>(src.Gender, true) : null,
                null))
            .GenerateMapper(MapType.Map);
    }
}
