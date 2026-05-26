using Template.Presentation.Controllers;
using Template.Shared.DTOs.TemplateItems;
using Template.Shared.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service.Contracts;

namespace Controller.Tests;

public class TemplateItemsControllerTests
{
    private readonly Mock<IServiceManager> serviceManager = new();
    private readonly Mock<ITemplateItemService> templateItemService = new();

    public TemplateItemsControllerTests()
    {
        serviceManager.SetupGet(x => x.TemplateItemService).Returns(templateItemService.Object);
    }

    [Fact]
    public async Task GetItems_ReturnsItemsAndPaginationHeader()
    {
        var metadata = new MetaData(currentPage: 1, totalPages: 1, pageSize: 2, totalCount: 1);
        var items = new[]
        {
            new TemplateItemDto
            {
                Id = Guid.NewGuid(),
                Name = "Sample item",
                Description = "Reusable starter resource",
                CreatedAtUtc = DateTime.UtcNow
            }
        };
        var controller = new TemplateItemsController(serviceManager.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };

        templateItemService
            .Setup(x => x.GetItemsAsync(It.IsAny<TemplateItemRequestParams>(), false))
            .ReturnsAsync((items, metadata));

        var result = await controller.GetItems(new TemplateItemRequestParams());

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var value = Assert.IsAssignableFrom<IEnumerable<TemplateItemDto>>(ok.Value);
        Assert.Single(value);
        Assert.True(controller.Response.Headers.ContainsKey("X-Pagination"));
    }

    [Fact]
    public async Task CreateItem_ReturnsCreatedItem()
    {
        var created = new TemplateItemDto
        {
            Id = Guid.NewGuid(),
            Name = "Sample item",
            Description = "Reusable starter resource",
            CreatedAtUtc = DateTime.UtcNow
        };
        var createDto = new TemplateItemCreateDto
        {
            Name = "Sample item",
            Description = "Reusable starter resource"
        };
        var controller = new TemplateItemsController(serviceManager.Object);

        templateItemService
            .Setup(x => x.CreateItemAsync(createDto))
            .ReturnsAsync(created);

        var result = await controller.CreateItem(createDto);

        var createdAt = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(TemplateItemsController.GetItem), createdAt.ActionName);
        Assert.Equal(created.Id, ((TemplateItemDto)createdAt.Value!).Id);
    }
}
