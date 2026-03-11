using Companis.Shared.DTOs.CompanyDtos;
using Companis.Shared.Request;

namespace Service.Contracts;

public interface ICompanyService
{
    Task<(IEnumerable<CompanyDto> companyDtos, MetaData metaData)> GetCompaniesAsync(CompanyRequestParams requestParams, bool trackChanges = false);
    Task<CompanyDto> GetCompanyAsync(Guid id, bool includeEmployees, bool trackChanges = false);
    Task<CompanyDto> CreateCompanyAsync(CompanyCreateDto dto);
    Task UpdateCompanyAsync(Guid id, CompanyUpdateDto dto);
    Task DeleteCompanyAsync(Guid id);
}