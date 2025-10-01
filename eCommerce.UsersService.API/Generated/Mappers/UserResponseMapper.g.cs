using eCommerce.UsersService.API.DTOs;
using eCommerce.UsersService.Application.DTOs;

namespace eCommerce.UsersService.API.DTOs
{
    public static partial class UserResponseMapper
    {
        public static UserResponse AdaptToUserResponse(this UserDTO p1)
        {
            return p1 == null ? null : new UserResponse(p1.UserId, p1.Email, p1.PersonName, p1.Gender) {};
        }
        public static UserResponse AdaptTo(this UserDTO p2, UserResponse p3)
        {
            if (p2 == null)
            {
                return null;
            }
            UserResponse result = new UserResponse(p2.UserId, p2.Email, p2.PersonName, p2.Gender) {};
            return result;
            
        }
    }
}