using Companis.Shared.DTOs.CompanyDtos;
using Companis.Shared.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using System.Text.Json;

namespace Companies.Presentation.Controllers
{
    [Route("api/companies")]
    [ApiController]
    [EnableCors("AllowAll")]
    public class CompaniesController : ControllerBase
    {
        private readonly IServiceManager serviceManager;

        public CompaniesController(IServiceManager serviceManager)
        {
            this.serviceManager = serviceManager;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CompanyDto>>> GetCompany([FromQuery] CompanyRequestParams requestParams)
        {
            var pagedResult = await serviceManager.CompanyService.GetCompaniesAsync(requestParams);

            Response.Headers["X-Pagination"] = JsonSerializer.Serialize(pagedResult.metaData);

            return Ok(pagedResult.companyDtos);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CompanyDto>> GetCompany(Guid id, bool includeEmployees) =>
                Ok(await serviceManager.CompanyService.GetCompanyAsync(id, includeEmployees));

        [HttpPost]
        [Authorize(Policy = "CanEdit")]
        public async Task<ActionResult<CompanyDto>> PostCompany(CompanyCreateDto dto)
        {
            var createdDto = await serviceManager.CompanyService.CreateCompanyAsync(dto);

            return CreatedAtAction(nameof(GetCompany), new { id = createdDto.Id }, createdDto);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Policy = "CanEdit")]
        public async Task<IActionResult> PutCompany(Guid id, CompanyUpdateDto dto)
        {
            await serviceManager.CompanyService.UpdateCompanyAsync(id, dto);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Policy = "CanEdit")]
        public async Task<IActionResult> DeleteCompany(Guid id)
        {
            await serviceManager.CompanyService.DeleteCompanyAsync(id);

            return NoContent();
        }
    }
}
