using System.Text.Json;
using MedicalClinic.ManagementSystem.Service.Contracts;
using MedicalClinic.ManagementSystem.Shared.Authorization;
using MedicalClinic.ManagementSystem.Shared.DTOs.MedicalRecords;
using MedicalClinic.ManagementSystem.Shared.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicalClinic.ManagementSystem.Presentation.Controllers;

[Route("api/v1/medical-records")]
[ApiController]
public class MedicalRecordsController : ControllerBase
{
    private readonly IServiceManager serviceManager;

    public MedicalRecordsController(IServiceManager serviceManager)
    {
        this.serviceManager = serviceManager;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MedicalRecordDto>>> GetMedicalRecords([FromQuery] MedicalRecordRequestParams requestParams)
    {
        var pagedResult = await serviceManager.MedicalRecordService.GetMedicalRecordsAsync(requestParams);
        Response.Headers["X-Pagination"] = JsonSerializer.Serialize(pagedResult.MetaData);
        return Ok(pagedResult.Items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MedicalRecordDto>> GetMedicalRecord(Guid id) =>
        Ok(await serviceManager.MedicalRecordService.GetMedicalRecordAsync(id));

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.CanWrite)]
    public async Task<ActionResult<MedicalRecordDto>> CreateMedicalRecord(MedicalRecordCreateDto dto)
    {
        var createdDto = await serviceManager.MedicalRecordService.CreateMedicalRecordAsync(dto);
        return CreatedAtAction(nameof(GetMedicalRecord), new { id = createdDto.Id }, createdDto);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.CanWrite)]
    public async Task<IActionResult> UpdateMedicalRecord(Guid id, MedicalRecordUpdateDto dto)
    {
        await serviceManager.MedicalRecordService.UpdateMedicalRecordAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.CanWrite)]
    public async Task<IActionResult> DeleteMedicalRecord(Guid id)
    {
        await serviceManager.MedicalRecordService.DeleteMedicalRecordAsync(id);
        return NoContent();
    }
}
