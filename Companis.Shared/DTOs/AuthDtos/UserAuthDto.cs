using System.ComponentModel.DataAnnotations;

namespace Companis.Shared.DTOs.AuthDtos;

public record UserAuthDto
{
    [Required]
    public string UserName { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}
