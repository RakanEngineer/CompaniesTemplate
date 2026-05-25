using Companies.Presentation.Controllers;
using Companis.Shared.DTOs.CompanyDtos;
using Companis.Shared.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service.Contracts;

namespace Controller.Tests;

public class CompaniesControllerTests
{
    private readonly Mock<IServiceManager> serviceManager = new();
    private readonly Mock<ICompanyService> companyService = new();

    public CompaniesControllerTests()
    {
        serviceManager.SetupGet(x => x.CompanyService).Returns(companyService.Object);
    }

    [Fact]
    public async Task GetCompany_ReturnsCompaniesAndPaginationHeader()
    {
        var metadata = new MetaData(currentPage: 1, totalPages: 1, pageSize: 2, totalCount: 1);
        var companies = new[]
        {
            new CompanyDto
            {
                Id = Guid.NewGuid(),
                Name = "Acme",
                Address = "Main street 1, Sweden"
            }
        };
        var controller = new CompaniesController(serviceManager.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            }
        };

        serviceManager.SetupGet(x => x.CompanyService).Returns(companyService.Object);
        companyService
            .Setup(x => x.GetCompaniesAsync(It.IsAny<CompanyRequestParams>(), false))
            .ReturnsAsync((companies, metadata));

        var result = await controller.GetCompany(new CompanyRequestParams());

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var value = Assert.IsAssignableFrom<IEnumerable<CompanyDto>>(ok.Value);
        Assert.Single(value);
        Assert.True(controller.Response.Headers.ContainsKey("X-Pagination"));
    }

    [Fact]
    public async Task PostCompany_ReturnsCreatedCompany()
    {
        var created = new CompanyDto
        {
            Id = Guid.NewGuid(),
            Name = "Acme",
            Address = "Main street 1, Sweden"
        };
        var createDto = new CompanyCreateDto
        {
            Name = "Acme",
            Address = "Main street 1",
            Country = "Sweden"
        };
        var controller = new CompaniesController(serviceManager.Object);

        companyService
            .Setup(x => x.CreateCompanyAsync(createDto))
            .ReturnsAsync(created);

        var result = await controller.PostCompany(createDto);

        var createdAt = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(CompaniesController.GetCompany), createdAt.ActionName);
        Assert.Equal(created.Id, ((CompanyDto)createdAt.Value!).Id);
    }
}
