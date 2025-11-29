using eCommerce.UsersService.API.DTOs;
using FluentValidation;

namespace eCommerce.UsersService.API.Validators;

public class SyncExternalUserRequestValidator: AbstractValidator<SyncExternalUserRequest>
{
    public SyncExternalUserRequestValidator()
    {
        RuleFor(r => r.Id)
           .NotEmpty();

        RuleFor(r => r.Email)
           .NotEmpty()
           .EmailAddress();

        RuleFor(r => r.AuthProvider)
            .NotEmpty();

        RuleFor(r => r.PersonName)
            .NotEmpty()
            .Length(1, 50);
    }
}
