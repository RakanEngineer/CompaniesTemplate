using AutoMapper;
using Companies.Services;
using Companis.Shared.DTOs.CompanyDtos;
using Controller.Tests.Helpers;
using Domain.Contracts.Repositories;
using Domain.Models.Entities;
using Domain.Models.Exceptions;
using Moq;

namespace Controller.Tests;

public class CompanyServiceTests
{
    private readonly IMapper mapper = MapperFactory.Create();
    private readonly Mock<IUnitOfWork> unitOfWork = new();
    private readonly Mock<ICompanyRepository> companyRepository = new();

    public CompanyServiceTests()
    {
        unitOfWork.SetupGet(x => x.CompanyRepository).Returns(companyRepository.Object);
    }

    [Fact]
    public async Task GetCompanyAsync_WhenCompanyIsMissing_ThrowsNotFound()
    {
        var id = Guid.NewGuid();
        var service = new CompanyService(unitOfWork.Object, mapper);

        companyRepository
            .Setup(x => x.GetCompanyAsync(id, false, false))
            .ReturnsAsync((Company?)null);

        await Assert.ThrowsAsync<CompanyNotFoundException>(() => service.GetCompanyAsync(id, includeEmployees: false));
    }

    [Fact]
    public async Task UpdateCompanyAsync_WhenIdsDiffer_ThrowsBadRequest()
    {
        var service = new CompanyService(unitOfWork.Object, mapper);
        var dto = new CompanyUpdateDto
        {
            Id = Guid.NewGuid(),
            Name = "Acme",
            Address = "Main street 1",
            Country = "Sweden"
        };

        await Assert.ThrowsAsync<CompanyIdMismatchException>(() => service.UpdateCompanyAsync(Guid.NewGuid(), dto));
    }

}
