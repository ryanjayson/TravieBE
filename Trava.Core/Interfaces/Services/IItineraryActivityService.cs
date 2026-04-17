using Trava.Core.Dto;
using Trava.Core.Interfaces.Repositories;
using Trava.Domain.Entities;
using Trava.Utility;

namespace Trava.Core.Interfaces.Services;

public interface IItineraryActivityService
{
    Task<ServiceResult<ItineraryActivityDto>> AddOrUpdateItineraryActivity(ItineraryActivityDto model);
    Task<ServiceResult<ItineraryActivityDto>> GetItineraryActivity(int id);
    Task<ServiceResult<ItineraryActivity>> DeleteItineraryActivity (int id);
    Task UpdateSortPosition(ItinerarySectionOrActivityUpdateSortDto request);
}
