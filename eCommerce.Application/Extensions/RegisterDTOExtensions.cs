using eCommerce.Application.DTOs;
using eCommerce.Domain.Entities;

namespace eCommerce.Application.Extensions;

public static class RegisterDTOExtensions
{
    public static ApplicationUser ToApplicationUser(this RegisterDTO dto, string hashedPassword)
    {
        return ApplicationUser.New(
            dto.Email,
            hashedPassword,
            dto.PersonName,
            dto.Gender?.ToString());
    }
}

