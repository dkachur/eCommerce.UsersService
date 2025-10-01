using System;
using eCommerce.UsersService.Application.DTOs;
using eCommerce.UsersService.Domain.Entities;
using eCommerce.UsersService.Domain.Enums;

namespace eCommerce.UsersService.Domain.Entities
{
    public static partial class ApplicationUserMapper
    {
        public static AuthenticationDTO AdaptToAuthenticationDTO(this ApplicationUser p1)
        {
            return p1 == null ? null : new AuthenticationDTO(p1.Id, p1.Email, p1.PersonName, p1.Gender != null ? (GenderOptions?)Enum.Parse<GenderOptions>(p1.Gender, true) : null, null);
        }
    }
}