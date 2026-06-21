using System.Text.Json;
using MedicalClinic.ManagementSystem.Service.Contracts;
using MedicalClinic.ManagementSystem.Shared.Authorization;
using MedicalClinic.ManagementSystem.Shared.DTOs.Patients;
using MedicalClinic.ManagementSystem.Shared.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicalClinic.ManagementSystem.Presentation.Controllers;

[Route("api/v1/patients")]
[ApiController]
public class PatientsController : ControllerBase
{
    private readonly IServiceManager serviceManager;

    public PatientsController(IServiceManager serviceManager)
    {
        this.serviceManager = serviceManager;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetPatients([FromQuery] PatientRequestParams requestParams)
    {
        var pagedResult = await serviceManager.PatientService.GetPatientsAsync(requestParams);
        Response.Headers["X-Pagination"] = JsonSerializer.Serialize(pagedResult.MetaData);
        return Ok(pagedResult.Items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PatientDto>> GetPatient(Guid id) =>
        Ok(await serviceManager.PatientService.GetPatientAsync(id));

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.CanWrite)]
    public async Task<ActionResult<PatientDto>> CreatePatient(PatientCreateDto dto)
    {
        var createdDto = await serviceManager.PatientService.CreatePatientAsync(dto);
        return CreatedAtAction(nameof(GetPatient), new { id = createdDto.Id }, createdDto);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.CanWrite)]
    public async Task<IActionResult> UpdatePatient(Guid id, PatientUpdateDto dto)
    {
        await serviceManager.PatientService.UpdatePatientAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.CanWrite)]
    public async Task<IActionResult> DeletePatient(Guid id)
    {
        await serviceManager.PatientService.DeletePatientAsync(id);
        return NoContent();
    }
}
