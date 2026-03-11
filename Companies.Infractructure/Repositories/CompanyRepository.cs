using Companies.Infractructure.Data;
using Companis.Shared.Request;
using Domain.Contracts.Repositories;
using Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Companies.Infractructure.Repositories;

public class CompanyRepository : RepositoryBase<Company>, ICompanyRepository
{

    public CompanyRepository(ApplicationDbContext context) : base(context) { }


    public async Task<Company?> GetCompanyAsync(Guid id, bool include = false, bool trackChanges = false)
    {
        return include ?
            await FindByCondition(c => c.Id == id, trackChanges).Include(c => c.Employees).FirstOrDefaultAsync() :
            await FindByCondition(c => c.Id == id, trackChanges).FirstOrDefaultAsync();
    }

    public async Task<PagedList<Company>> GetCompaniesAsync(CompanyRequestParams requestParams, bool trackChanges = false)
    {
        IQueryable<Company> companies = requestParams.IncludeEmployees ? FindAll(trackChanges).Include(c => c.Employees) :
                                                           FindAll(trackChanges);

        return await PagedList<Company>.CreateAsync(companies, requestParams.PageNumber, requestParams.PageSize);
    }
}
