using System;
using eCommerce.UsersService.API.DTOs;
using eCommerce.UsersService.Application.DTOs;
using eCommerce.UsersService.Domain.Enums;

namespace eCommerce.UsersService.API.DTOs
{
    public static partial class RegisterRequestMapper
    {
        public static RegisterDTO AdaptToRegisterDTO(this RegisterRequest p1)
        {
            return p1 == null ? null : new RegisterDTO(p1.Email, p1.Password, p1.PersonName, !string.IsNullOrEmpty(p1.Gender) ? (GenderOptions?)Enum.Parse<GenderOptions>(p1.Gender, true) : null);
        }
        public static RegisterDTO AdaptTo(this RegisterRequest p2, RegisterDTO p3)
        {
            if (p2 == null)
            {
                return null;
            }
            RegisterDTO result = new RegisterDTO(p2.Email, p2.Password, p2.PersonName, !string.IsNullOrEmpty(p2.Gender) ? (GenderOptions?)Enum.Parse<GenderOptions>(p2.Gender, true) : null);
            return result;
            
        }
    }
}