using eCommerce.UsersService.Application.DTOs;
using eCommerce.UsersService.Domain.Entities;

namespace eCommerce.UsersService.Application.DTOs
{
    public static partial class AddExternalUserDTOMapper
    {
        public static ApplicationUser AdaptToApplicationUser(this SyncExternalUserDTO src)
        {
            return ApplicationUser.NewExternal(src.Id, src.AuthProvider, src.Email, src.PersonName);
        }
        public static ApplicationUser AdaptTo(this SyncExternalUserDTO src, ApplicationUser p1)
        {
            return ApplicationUser.NewExternal(src.Id, src.AuthProvider, src.Email, src.PersonName);
        }
    }
}