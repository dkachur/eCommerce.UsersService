using eCommerce.API.DTOs;
using eCommerce.Application.DTOs;
using eCommerce.Domain.Enums;
using Mapster;

namespace eCommerce.API;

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

        config.NewConfig<AuthenticationDTO, AuthResponse>()
            .ConstructUsing(src => new AuthResponse(
                src.Id,
                src.Email,
                src.PersonName,
                src.Gender,
                src.Token));
    }
}
