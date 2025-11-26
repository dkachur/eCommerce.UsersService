using eCommerce.UsersService.Application.DTOs;
using eCommerce.UsersService.Domain.Entities;

namespace eCommerce.UsersService.Application.Extensions;

public static class RegisterDTOExtensions
{
    public static ApplicationUser ToApplicationUser(this RegisterDTO dto, string hashedPassword)
    {
        return ApplicationUser.NewInternal(
            dto.Email,
            hashedPassword,
            dto.PersonName,
            dto.Gender?.ToString());
    }
}

