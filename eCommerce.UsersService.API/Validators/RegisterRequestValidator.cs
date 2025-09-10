using eCommerce.UsersService.API.DTOs;
using eCommerce.UsersService.Domain.Enums;
using FluentValidation;

namespace eCommerce.UsersService.API.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(r => r.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(r => r.Password)
            .NotEmpty()
            .Length(5, 50);

        RuleFor(r => r.PersonName)
            .NotEmpty()
            .Length(1, 50);

        RuleFor(r => r.Gender)
            .Must(IsValidGender)
            .WithMessage("'Gender' must be 'Male', 'Female', 'Other' or empty");
    }

    private static bool IsValidGender(string? gender) =>
        string.IsNullOrEmpty(gender) || Enum.TryParse<GenderOptions>(gender, true, out _);
}

