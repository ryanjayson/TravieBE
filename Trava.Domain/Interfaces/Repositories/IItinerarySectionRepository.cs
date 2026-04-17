using Trava.Domain.Entities;
using Trava.Domain.Interfaces.Repositories;


namespace Trava.Core.Interfaces.Repositories;

public interface IItinerarySectionRepository : IGenericRepository<ItinerarySection>
{
    Task<IEnumerable<ItinerarySection>> GetByTravelIdAsync(int tripId);
    Task<string?> GetLastActivityOrderBySection(int sectionId);

}
