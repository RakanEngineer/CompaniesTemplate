using Template.Infrastructure.Data;
using Template.Shared.Request;
using Domain.Contracts.Repositories;
using Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Template.Infrastructure.Repositories;

public class TemplateItemRepository : RepositoryBase<TemplateItem>, ITemplateItemRepository
{
    public TemplateItemRepository(ApplicationDbContext context) : base(context) { }

    public async Task<TemplateItem?> GetItemAsync(Guid id, bool trackChanges = false) =>
        await FindByCondition(item => item.Id == id, trackChanges).FirstOrDefaultAsync();

    public async Task<PagedList<TemplateItem>> GetItemsAsync(TemplateItemRequestParams requestParams, bool trackChanges = false)
    {
        IQueryable<TemplateItem> items = FindAll(trackChanges).OrderBy(item => item.Name);

        if (!string.IsNullOrWhiteSpace(requestParams.SearchTerm))
        {
            var searchTerm = requestParams.SearchTerm.Trim();
            items = items.Where(item => item.Name.Contains(searchTerm) ||
                                        (item.Description != null && item.Description.Contains(searchTerm)));
        }

        return await PagedList<TemplateItem>.CreateAsync(items, requestParams.PageNumber, requestParams.PageSize);
    }
}
