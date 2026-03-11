using Companis.Shared.Request;
using Domain.Models.Entities;

namespace Domain.Contracts.Repositories;

public interface ICompanyRepository : IRepositoryBase<Company>
{
    Task<PagedList<Company>> GetCompaniesAsync(CompanyRequestParams requestParams, bool trackChanges = false);
    Task<Company?> GetCompanyAsync(Guid id, bool include = false, bool trackChanges = false);
}