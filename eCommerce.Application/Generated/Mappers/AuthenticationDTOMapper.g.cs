using System;
using eCommerce.Application.DTOs;
using eCommerce.Domain.Entities;
using eCommerce.Domain.Enums;

namespace eCommerce.Application.DTOs
{
    public static partial class AuthenticationDTOMapper
    {
        public static AuthenticationDTO AdaptToAuthenticationDTO(this ApplicationUser p1)
        {
            return p1 == null ? null : new AuthenticationDTO(p1.Id, p1.Email, p1.PersonName, Enum.Parse<GenderOptions>(p1.Gender, true), null);
        }
        public static AuthenticationDTO AdaptTo(this ApplicationUser p2, AuthenticationDTO p3)
        {
            if (p2 == null)
            {
                return null;
            }
            AuthenticationDTO result = new AuthenticationDTO(p2.Id, p2.Email, p2.PersonName, Enum.Parse<GenderOptions>(p2.Gender, true), null);
            return result;
            
        }
    }
}