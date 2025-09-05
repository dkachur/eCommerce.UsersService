using eCommerce.Application.DTOs;
using eCommerce.Domain.Entities;

namespace eCommerce.Application.DTOs
{
    public static partial class AuthenticationDTOMapper
    {
        public static AuthenticationDTO AdaptToAuthenticationDTO(this ApplicationUser p1)
        {
            return p1 == null ? null : new AuthenticationDTO(p1.Id, p1.Email, p1.PersonName, p1.Gender, null) {};
        }
        public static AuthenticationDTO AdaptTo(this ApplicationUser p2, AuthenticationDTO p3)
        {
            if (p2 == null)
            {
                return null;
            }
            AuthenticationDTO result = new AuthenticationDTO(p2.Id, p2.Email, p2.PersonName, p2.Gender, null) {};
            return result;
            
        }
    }
}