using Template.Shared.DTOs.TemplateItems;
using Template.Shared.Authorization;
using Template.Shared.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using System.Text.Json;

namespace Template.Presentation.Controllers;

[Route("api/v1/template-items")]
[ApiController]
public class TemplateItemsController : ControllerBase
{
    private readonly IServiceManager serviceManager;

    public TemplateItemsController(IServiceManager serviceManager)
    {
        this.serviceManager = serviceManager;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TemplateItemDto>>> GetItems([FromQuery] TemplateItemRequestParams requestParams)
    {
        var pagedResult = await serviceManager.TemplateItemService.GetItemsAsync(requestParams);

        Response.Headers["X-Pagination"] = JsonSerializer.Serialize(pagedResult.MetaData);

        return Ok(pagedResult.Items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TemplateItemDto>> GetItem(Guid id) =>
        Ok(await serviceManager.TemplateItemService.GetItemAsync(id));

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.CanWrite)]
    public async Task<ActionResult<TemplateItemDto>> CreateItem(TemplateItemCreateDto dto)
    {
        var createdDto = await serviceManager.TemplateItemService.CreateItemAsync(dto);

        return CreatedAtAction(nameof(GetItem), new { id = createdDto.Id }, createdDto);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.CanWrite)]
    public async Task<IActionResult> UpdateItem(Guid id, TemplateItemUpdateDto dto)
    {
        await serviceManager.TemplateItemService.UpdateItemAsync(id, dto);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.CanWrite)]
    public async Task<IActionResult> DeleteItem(Guid id)
    {
        await serviceManager.TemplateItemService.DeleteItemAsync(id);

        return NoContent();
    }
}
