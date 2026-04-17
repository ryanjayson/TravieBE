using Trava.Domain.Entities;
using Trava.Domain.Enums;
using Trava.Domain.Interfaces.Repositories;

namespace Trava.Core.Interfaces.Repositories;

public interface ITravelRepository : IGenericRepository<Travel>
{
    Task<IEnumerable<Travel>> GetByStatusAsync(Status status);
    Task<IEnumerable<Travel>> GetByStatusesAsync(IEnumerable<Status> statuses);

    Task<Travel> GetTravelByIdAsync(
        int travelId,
        bool includeSections = true,
        CancellationToken cancellationToken = default);

   Task<IEnumerable<Travel>> GetByTravelsByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default);


}
