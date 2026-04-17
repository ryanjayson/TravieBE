using Trava.Core.Dto;
using Trava.Domain.Entities;
using Trava.Utility;

namespace Trava.Core.Interfaces.Services;

public interface IItinerarySectionsService
{
    Task<ServiceResult<ItinerarySectionDto>> AddOrUpdateItinerarySection(ItinerarySectionDto model);
    Task<ServiceResult<ItinerarySection>> DeleteItinerarySection(int id);
    Task UpdateSortPosition(ItinerarySectionOrActivityUpdateSortDto request);

}
