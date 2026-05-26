using AutoMapper;
using Template.Shared.DTOs.TemplateItems;
using Template.Shared.Request;
using Domain.Contracts.Repositories;
using Domain.Models.Entities;
using Domain.Models.Exceptions;
using Service.Contracts;

namespace Template.Services;

public class TemplateItemService : ITemplateItemService
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public TemplateItemService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<(IEnumerable<TemplateItemDto> Items, MetaData MetaData)> GetItemsAsync(TemplateItemRequestParams requestParams, bool trackChanges = false)
    {
        var pagedList = await unitOfWork.TemplateItemRepository.GetItemsAsync(requestParams, trackChanges);
        var itemDtos = mapper.Map<IEnumerable<TemplateItemDto>>(pagedList.Items);

        return (itemDtos, pagedList.MetaData);
    }

    public async Task<TemplateItemDto> GetItemAsync(Guid id, bool trackChanges = false)
    {
        var item = await unitOfWork.TemplateItemRepository.GetItemAsync(id, trackChanges);

        if (item is null) throw new TemplateItemNotFoundException(id);

        return mapper.Map<TemplateItemDto>(item);
    }

    public async Task<TemplateItemDto> CreateItemAsync(TemplateItemCreateDto dto)
    {
        var item = mapper.Map<TemplateItem>(dto);

        unitOfWork.TemplateItemRepository.Create(item);
        await unitOfWork.CompleteAsync();

        return mapper.Map<TemplateItemDto>(item);
    }

    public async Task UpdateItemAsync(Guid id, TemplateItemUpdateDto dto)
    {
        if (id != dto.Id) throw new TemplateItemIdMismatchException(id, dto.Id);

        var item = await unitOfWork.TemplateItemRepository.GetItemAsync(id, trackChanges: true);

        if (item is null) throw new TemplateItemNotFoundException(id);

        mapper.Map(dto, item);
        item.UpdatedAtUtc = DateTime.UtcNow;

        await unitOfWork.CompleteAsync();
    }

    public async Task DeleteItemAsync(Guid id)
    {
        var item = await unitOfWork.TemplateItemRepository.GetItemAsync(id);

        if (item is null) throw new TemplateItemNotFoundException(id);

        unitOfWork.TemplateItemRepository.Delete(item);
        await unitOfWork.CompleteAsync();
    }
}
