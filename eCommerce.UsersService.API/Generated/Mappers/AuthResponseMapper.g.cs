using eCommerce.UsersService.API.DTOs;
using eCommerce.UsersService.Application.DTOs;

namespace eCommerce.UsersService.API.DTOs
{
    public static partial class AuthResponseMapper
    {
        public static AuthResponse AdaptToAuthResponse(this AuthenticationDTO p1)
        {
            return p1 == null ? null : new AuthResponse(p1.Id, p1.Email, p1.PersonName, p1.Gender, p1.Token);
        }
        public static AuthResponse AdaptTo(this AuthenticationDTO p2, AuthResponse p3)
        {
            if (p2 == null)
            {
                return null;
            }
            AuthResponse result = new AuthResponse(p2.Id, p2.Email, p2.PersonName, p2.Gender, p2.Token);
            return result;
            
        }
    }
}