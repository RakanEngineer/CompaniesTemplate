using Companis.Shared.DTOs.EmployeeDtos;
using System.ComponentModel.DataAnnotations;

namespace Companis.Shared.DTOs.AuthDtos;

public record UserRegistrationDto : EmployeeManipulationDto
{
    [Required]
    public Guid CompanyId { get; init; }

    [Required]
    public string Password { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string UserName { get; init; } = string.Empty;

    [Required]
    public string Role { get; init; } = string.Empty;
}
