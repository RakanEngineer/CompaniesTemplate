using AutoMapper;
using Companis.Shared.DTOs.CompanyDtos;
using Companis.Shared.Request;
using Domain.Contracts.Repositories;
using Domain.Models.Entities;
using Domain.Models.Exceptions;
using Service.Contracts;

namespace Companies.Services;

public class CompanyService : ICompanyService
{
    private IUnitOfWork uow;
    private readonly IMapper mapper;

    public CompanyService(IUnitOfWork uow, IMapper mapper)
    {
        this.uow = uow;
        this.mapper = mapper;
    }

    public async Task<(IEnumerable<CompanyDto> companyDtos, MetaData metaData)> GetCompaniesAsync(CompanyRequestParams requestParams, bool trackChanges = false)
    {
        var pagedList = await uow.CompanyRepository.GetCompaniesAsync(requestParams, trackChanges);
        var companyDtos = mapper.Map<IEnumerable<CompanyDto>>(pagedList.Items);
        return (companyDtos, pagedList.MetaData);
    }

    public async Task<CompanyDto> GetCompanyAsync(Guid id, bool includeEmployees, bool trackChanges = false)
    {
        var company = await uow.CompanyRepository.GetCompanyAsync(id, includeEmployees, trackChanges);

        if (company is null) throw new CompanyNotFoundException(id);

        return mapper.Map<CompanyDto>(company);
    }

    public async Task<CompanyDto> CreateCompanyAsync(CompanyCreateDto dto)
    {
        var company = mapper.Map<Company>(dto);

        uow.CompanyRepository.Create(company);
        await uow.CompleteAsync();

        return mapper.Map<CompanyDto>(company);
    }

    public async Task UpdateCompanyAsync(Guid id, CompanyUpdateDto dto)
    {
        if (id != dto.Id) throw new CompanyIdMismatchException(id, dto.Id);

        var existingCompany = await uow.CompanyRepository.GetCompanyAsync(id, trackChanges: true);

        if (existingCompany is null) throw new CompanyNotFoundException(id);

        mapper.Map(dto, existingCompany);

        await uow.CompleteAsync();
    }

    public async Task DeleteCompanyAsync(Guid id)
    {
        var company = await uow.CompanyRepository.GetCompanyAsync(id);

        if (company is null) throw new CompanyNotFoundException(id);

        uow.CompanyRepository.Delete(company);
        await uow.CompleteAsync();
    }
}