using System.Collections.Generic;
using eCommerce.UsersService.Application.DTOs;
using eCommerce.UsersService.Domain.Entities;

namespace System.Collections.Generic
{
    public static partial class ApplicationUserListMapper
    {
        public static List<UserDTO> AdaptToUserDTOList(this List<ApplicationUser> p1)
        {
            if (p1 == null)
            {
                return null;
            }
            List<UserDTO> result = new List<UserDTO>(p1.Count);
            
            int i = 0;
            int len = p1.Count;
            
            while (i < len)
            {
                ApplicationUser item = p1[i];
                result.Add(item == null ? null : new UserDTO(item.Id, item.Email, item.PersonName, item.Gender) {UserId = item.Id});
                i++;
            }
            return result;
            
        }
    }
}