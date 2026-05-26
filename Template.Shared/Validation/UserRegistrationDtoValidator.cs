using FluentValidation;
using Template.Shared.Authorization;
using Template.Shared.DTOs.AuthDtos;

namespace Template.Shared.Validation;

public class UserRegistrationDtoValidator : AbstractValidator<UserRegistrationDto>
{
    public UserRegistrationDtoValidator()
    {
        RuleFor(dto => dto.DisplayName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(dto => dto.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(dto => dto.UserName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(dto => dto.Password)
            .NotEmpty()
            .MinimumLength(8);

        RuleFor(dto => dto.Role)
            .Must(role => role is TemplateRoles.User or TemplateRoles.Admin)
            .WithMessage("Role must be User or Admin.");
    }
}
