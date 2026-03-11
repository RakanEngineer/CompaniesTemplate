using Companis.Shared.DTOs.EmployeeDtos;

namespace Companis.Shared.DTOs.CompanyDtos;


public record CompanyCreateDto : CompanyManipulationDto
{
    public IEnumerable<EmployeeCreateDto>? Employees { get; init; }
}

