using AutoMapper;
using Template.Services;
using Template.Shared.DTOs.TemplateItems;
using Controller.Tests.Helpers;
using Domain.Contracts.Repositories;
using Domain.Models.Entities;
using Domain.Models.Exceptions;
using Moq;

namespace Controller.Tests;

public class TemplateItemServiceTests
{
    private readonly IMapper mapper = MapperFactory.Create();
    private readonly Mock<IUnitOfWork> unitOfWork = new();
    private readonly Mock<ITemplateItemRepository> templateItemRepository = new();

    public TemplateItemServiceTests()
    {
        unitOfWork.SetupGet(x => x.TemplateItemRepository).Returns(templateItemRepository.Object);
    }

    [Fact]
    public async Task GetItemAsync_WhenItemIsMissing_ThrowsNotFound()
    {
        var id = Guid.NewGuid();
        var service = new TemplateItemService(unitOfWork.Object, mapper);

        templateItemRepository
            .Setup(x => x.GetItemAsync(id, false))
            .ReturnsAsync((TemplateItem?)null);

        await Assert.ThrowsAsync<TemplateItemNotFoundException>(() => service.GetItemAsync(id));
    }

    [Fact]
    public async Task UpdateItemAsync_WhenIdsDiffer_ThrowsBadRequest()
    {
        var service = new TemplateItemService(unitOfWork.Object, mapper);
        var dto = new TemplateItemUpdateDto
        {
            Id = Guid.NewGuid(),
            Name = "Sample item",
            Description = "Reusable starter resource"
        };

        await Assert.ThrowsAsync<TemplateItemIdMismatchException>(() => service.UpdateItemAsync(Guid.NewGuid(), dto));
    }
}
