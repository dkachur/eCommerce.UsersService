using eCommerce.UsersService.API.DTOs;
using eCommerce.UsersService.Application.DTOs;

namespace eCommerce.UsersService.API.DTOs
{
    public static partial class SyncExternalUserRequestMapper
    {
        public static SyncExternalUserDTO AdaptToSyncExternalUserDTO(this SyncExternalUserRequest p1)
        {
            return p1 == null ? null : new SyncExternalUserDTO(p1.Id, p1.AuthProvider, p1.Email, p1.PersonName) {};
        }
        public static SyncExternalUserDTO AdaptTo(this SyncExternalUserRequest p2, SyncExternalUserDTO p3)
        {
            if (p2 == null)
            {
                return null;
            }
            SyncExternalUserDTO result = new SyncExternalUserDTO(p2.Id, p2.AuthProvider, p2.Email, p2.PersonName) {};
            return result;
            
        }
    }
}