using AutoMapper;
using Companis.Shared.DTOs.EmployeeDtos;
using Domain.Contracts.Repositories;
using Domain.Models.Exceptions;
using Service.Contracts;

namespace Companies.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IUnitOfWork uow;
    private readonly IMapper mapper;

    public EmployeeService(IUnitOfWork uow, IMapper mapper)
    {
        this.uow = uow;
        this.mapper = mapper;
    }
    public async Task<IEnumerable<EmployeeDto>> GetEmployeesAsync(Guid companyId, bool trackChanges = false)
    {
        var companyExists = await uow.CompanyRepository.GetCompanyAsync(companyId, trackChanges);
        if (companyExists is null) throw new CompanyNotFoundException(companyId);

        var employees = await uow.EmployeeRepository.GetEmployeesAsync(companyId, trackChanges);
        return mapper.Map<IEnumerable<EmployeeDto>>(employees);
    }
}
