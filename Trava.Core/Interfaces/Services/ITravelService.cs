using Trava.Core.Dto;
using Trava.Domain.Entities;
using Trava.Utility;

namespace Trava.Core.Interfaces.Services;

public interface ITravelService
{
    Task<ServiceResult<TravelDto>> AddOrUpdateTravel(TravelDto model);
    Task<ServiceResult<TravelPlanDto>> GetTravel(int id);
    Task<ServiceResult<IEnumerable<TravelDto>>> GetTravelByUser(string userId);

}

