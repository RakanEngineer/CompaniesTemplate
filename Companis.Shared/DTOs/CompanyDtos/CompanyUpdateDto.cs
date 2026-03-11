using System.ComponentModel.DataAnnotations;

namespace Companis.Shared.DTOs.CompanyDtos;

public record CompanyUpdateDto : CompanyManipulationDto
{
    [Required]
    public Guid Id { get; init; }
}
