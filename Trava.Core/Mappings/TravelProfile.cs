using AutoMapper;
using Trava.Domain.Entities;
using Trava.Core.Dto;
using System.Reflection;

public class TravelProfile : Profile
{
    public TravelProfile()
    {
        CreateMap<Travel, TravelDto>()
            .ReverseMap();

        CreateMap<Travel, TravelPlanDto>()
                .ForMember(dest => dest.Travel, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.ItinerarySection, opt => opt.MapFrom(src => src.ItinerarySections))
            .ReverseMap();
    }
}
