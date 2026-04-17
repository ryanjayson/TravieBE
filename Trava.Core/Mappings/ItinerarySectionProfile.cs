using AutoMapper;
using Trava.Domain.Entities;
using Trava.Core.Dto;

public class ItinerarySectionProfile : Profile
{
    public ItinerarySectionProfile()
    {
        //CreateMap<ItinerarySection, ItinerarySectionDto>();
        //CreateMap<ItinerarySectionDto, ItinerarySection>();
        CreateMap<ItinerarySection, ItinerarySectionDto>()
            .ReverseMap();

        CreateMap<ItinerarySection, TravelSectionsDto>()
            .ReverseMap();

        CreateMap<ItineraryActivity, ItineraryActivityDto>();

    }
}
