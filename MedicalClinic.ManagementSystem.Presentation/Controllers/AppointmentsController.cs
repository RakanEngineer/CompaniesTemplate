using System.Text.Json;
using MedicalClinic.ManagementSystem.Service.Contracts;
using MedicalClinic.ManagementSystem.Shared.Authorization;
using MedicalClinic.ManagementSystem.Shared.DTOs.Appointments;
using MedicalClinic.ManagementSystem.Shared.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicalClinic.ManagementSystem.Presentation.Controllers;

[Route("api/v1/appointments")]
[ApiController]
public class AppointmentsController : ControllerBase
{
    private readonly IServiceManager serviceManager;

    public AppointmentsController(IServiceManager serviceManager)
    {
        this.serviceManager = serviceManager;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAppointments([FromQuery] AppointmentRequestParams requestParams)
    {
        var pagedResult = await serviceManager.AppointmentService.GetAppointmentsAsync(requestParams);
        Response.Headers["X-Pagination"] = JsonSerializer.Serialize(pagedResult.MetaData);
        return Ok(pagedResult.Items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AppointmentDto>> GetAppointment(Guid id) =>
        Ok(await serviceManager.AppointmentService.GetAppointmentAsync(id));

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.CanWrite)]
    public async Task<ActionResult<AppointmentDto>> CreateAppointment(AppointmentCreateDto dto)
    {
        var createdDto = await serviceManager.AppointmentService.CreateAppointmentAsync(dto);
        return CreatedAtAction(nameof(GetAppointment), new { id = createdDto.Id }, createdDto);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.CanWrite)]
    public async Task<IActionResult> UpdateAppointment(Guid id, AppointmentUpdateDto dto)
    {
        await serviceManager.AppointmentService.UpdateAppointmentAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AuthorizationPolicies.CanWrite)]
    public async Task<IActionResult> DeleteAppointment(Guid id)
    {
        await serviceManager.AppointmentService.DeleteAppointmentAsync(id);
        return NoContent();
    }
}
