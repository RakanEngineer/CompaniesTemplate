using FluentValidation;
using Template.Shared.DTOs.TemplateItems;

namespace Template.Shared.Validation;

public abstract class TemplateItemManipulationDtoValidator<T> : AbstractValidator<T>
    where T : TemplateItemManipulationDto
{
    protected TemplateItemManipulationDtoValidator()
    {
        RuleFor(dto => dto.Name)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100);

        RuleFor(dto => dto.Description)
            .MaximumLength(500);
    }
}
