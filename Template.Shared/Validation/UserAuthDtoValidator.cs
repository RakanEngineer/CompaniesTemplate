using FluentValidation;
using Template.Shared.DTOs.AuthDtos;

namespace Template.Shared.Validation;

public class UserAuthDtoValidator : AbstractValidator<UserAuthDto>
{
    public UserAuthDtoValidator()
    {
        RuleFor(dto => dto.UserName)
            .NotEmpty();

        RuleFor(dto => dto.Password)
            .NotEmpty();
    }
}
