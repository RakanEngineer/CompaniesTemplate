using FluentValidation;
using Template.Shared.DTOs.TemplateItems;

namespace Template.Shared.Validation;

public class TemplateItemUpdateDtoValidator : TemplateItemManipulationDtoValidator<TemplateItemUpdateDto>
{
    public TemplateItemUpdateDtoValidator()
    {
        RuleFor(dto => dto.Id)
            .NotEmpty();
    }
}
