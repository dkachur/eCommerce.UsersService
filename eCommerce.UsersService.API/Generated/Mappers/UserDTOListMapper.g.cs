using System.Collections.Generic;
using eCommerce.UsersService.API.DTOs;
using eCommerce.UsersService.Application.DTOs;

namespace System.Collections.Generic
{
    public static partial class UserDTOListMapper
    {
        public static List<UserResponse> AdaptToUserResponseList(this List<UserDTO> p1)
        {
            if (p1 == null)
            {
                return null;
            }
            List<UserResponse> result = new List<UserResponse>(p1.Count);
            
            int i = 0;
            int len = p1.Count;
            
            while (i < len)
            {
                UserDTO item = p1[i];
                result.Add(item == null ? null : new UserResponse(item.UserId, item.Email, item.PersonName, item.Gender) {});
                i++;
            }
            return result;
            
        }
    }
}