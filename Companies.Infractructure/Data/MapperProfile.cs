using AutoMapper;
using Companis.Shared.DTOs.AuthDtos;
using Companis.Shared.DTOs.CompanyDtos;
using Companis.Shared.DTOs.EmployeeDtos;
using Domain.Models.Entities;

namespace Companies.Infractructure.Data;

public class MapperProfile : Profile
{
    public MapperProfile()
    {
        CreateMap<Company, CompanyDto>()
            .ForMember(dest => dest.Address, opt =>
              opt.MapFrom(src =>
              $"{src.Address}{(string.IsNullOrEmpty(src.Country) ? string.Empty : ", ")}{src.Country}"));

        CreateMap<CompanyCreateDto, Company>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<CompanyUpdateDto, Company>()
            .ForMember(dest => dest.Employees, opt => opt.Ignore());


        CreateMap<ApplicationUser, EmployeeDto>();
        CreateMap<EmployeeCreateDto, ApplicationUser>();
        CreateMap<EmployeeUpdateDto, ApplicationUser>().ReverseMap();

        CreateMap<UserRegistrationDto, ApplicationUser>();
    }
}
