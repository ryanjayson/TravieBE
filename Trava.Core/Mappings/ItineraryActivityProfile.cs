using AutoMapper;
using Trava.Domain.Entities;
using Trava.Core.Dto;

public class ItineraryActivityProfile : Profile
{
    public ItineraryActivityProfile()
    {
        CreateMap<ItineraryActivity, ItineraryActivityDto>()
            //.ForMember(dest => dest.PrimaryType, opt => opt.MapFrom(src => src.Type))
            .ReverseMap();
    }
}
