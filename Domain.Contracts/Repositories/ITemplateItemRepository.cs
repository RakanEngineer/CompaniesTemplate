using Template.Shared.Request;
using Domain.Models.Entities;

namespace Domain.Contracts.Repositories;

public interface ITemplateItemRepository : IRepositoryBase<TemplateItem>
{
    Task<PagedList<TemplateItem>> GetItemsAsync(TemplateItemRequestParams requestParams, bool trackChanges = false);
    Task<TemplateItem?> GetItemAsync(Guid id, bool trackChanges = false);
}
