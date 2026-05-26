using System.ComponentModel.DataAnnotations;

namespace Template.Shared.DTOs.TemplateItems;

public record TemplateItemUpdateDto : TemplateItemManipulationDto
{
    [Required]
    public Guid Id { get; init; }
}
