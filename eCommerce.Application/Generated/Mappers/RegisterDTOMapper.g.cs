using eCommerce.Application.DTOs;
using eCommerce.Domain.Entities;

namespace eCommerce.Application.DTOs
{
    public static partial class RegisterDTOMapper
    {
        public static ApplicationUser AdaptToApplicationUser(this RegisterDTO src)
        {
            return ApplicationUser.New(src.Email, src.Password, src.PersonName, src.Gender);
        }
        public static ApplicationUser AdaptTo(this RegisterDTO src, ApplicationUser p1)
        {
            return ApplicationUser.New(src.Email, src.Password, src.PersonName, src.Gender);
        }
    }
}