using System;
using eCommerce.Application.DTOs;
using eCommerce.Domain.Entities;
using eCommerce.Domain.Enums;

namespace eCommerce.Domain.Entities
{
    public static partial class ApplicationUserMapper
    {
        public static AuthenticationDTO AdaptToAuthenticationDTO(this ApplicationUser p1)
        {
            return p1 == null ? null : new AuthenticationDTO(p1.Id, p1.Email, p1.PersonName, p1.Gender != null ? (GenderOptions?)Enum.Parse<GenderOptions>(p1.Gender, true) : null, null);
        }
    }
}