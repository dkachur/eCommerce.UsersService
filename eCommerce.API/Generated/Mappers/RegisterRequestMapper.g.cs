using eCommerce.API.DTOs;
using eCommerce.Application.DTOs;

namespace eCommerce.API.DTOs
{
    public static partial class RegisterRequestMapper
    {
        public static RegisterDTO AdaptToRegisterDTO(this RegisterRequest p1)
        {
            return p1 == null ? null : new RegisterDTO(p1.Email, p1.Password, p1.PersonName, p1.Gender) {};
        }
        public static RegisterDTO AdaptTo(this RegisterRequest p2, RegisterDTO p3)
        {
            if (p2 == null)
            {
                return null;
            }
            RegisterDTO result = new RegisterDTO(p2.Email, p2.Password, p2.PersonName, p2.Gender) {};
            return result;
            
        }
    }
}