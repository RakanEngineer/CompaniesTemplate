using AutoMapper;
using Template.Shared.DTOs.AuthDtos;
using Template.Shared.DTOs.TemplateItems;
using Domain.Models.Entities;

namespace Template.Infrastructure.Data;

public class MapperProfile : Profile
{
    public MapperProfile()
    {
        CreateMap<TemplateItem, TemplateItemDto>();
        CreateMap<TemplateItemCreateDto, TemplateItem>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());
        CreateMap<TemplateItemUpdateDto, TemplateItem>()
            .ForMember(dest => dest.CreatedAtUtc, opt => opt.Ignore());

        CreateMap<UserRegistrationDto, ApplicationUser>();
    }
}
