using eCommerce.UsersService.API.DTOs;
using eCommerce.UsersService.Application.DTOs;

namespace eCommerce.UsersService.API.DTOs
{
    public static partial class LoginRequestMapper
    {
        public static LoginDTO AdaptToLoginDTO(this LoginRequest p1)
        {
            return p1 == null ? null : new LoginDTO(p1.Email, p1.Password) {};
        }
        public static LoginDTO AdaptTo(this LoginRequest p2, LoginDTO p3)
        {
            if (p2 == null)
            {
                return null;
            }
            LoginDTO result = new LoginDTO(p2.Email, p2.Password) {};
            return result;
            
        }
    }
}