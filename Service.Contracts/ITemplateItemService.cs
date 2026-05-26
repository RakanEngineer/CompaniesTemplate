using Template.Shared.DTOs.TemplateItems;
using Template.Shared.Request;

namespace Service.Contracts;

public interface ITemplateItemService
{
    Task<(IEnumerable<TemplateItemDto> Items, MetaData MetaData)> GetItemsAsync(TemplateItemRequestParams requestParams, bool trackChanges = false);
    Task<TemplateItemDto> GetItemAsync(Guid id, bool trackChanges = false);
    Task<TemplateItemDto> CreateItemAsync(TemplateItemCreateDto dto);
    Task UpdateItemAsync(Guid id, TemplateItemUpdateDto dto);
    Task DeleteItemAsync(Guid id);
}
