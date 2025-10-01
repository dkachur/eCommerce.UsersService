using eCommerce.UsersService.Application.DTOs;
using eCommerce.UsersService.Domain.Entities;

namespace eCommerce.UsersService.Application.DTOs
{
    public static partial class UserDTOMapper
    {
        public static UserDTO AdaptToUserDTO(this ApplicationUser p1)
        {
            return p1 == null ? null : new UserDTO(p1.Id, p1.Email, p1.PersonName, p1.Gender) {UserId = p1.Id};
        }
        public static UserDTO AdaptTo(this ApplicationUser p2, UserDTO p3)
        {
            if (p2 == null)
            {
                return null;
            }
            UserDTO result = new UserDTO(p2.Id, p2.Email, p2.PersonName, p2.Gender) {UserId = p2.Id};
            return result;
            
        }
    }
}