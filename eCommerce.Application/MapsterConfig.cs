using eCommerce.Application.DTOs;
using eCommerce.Domain.Entities;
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
                src.Gender));

    }
}
