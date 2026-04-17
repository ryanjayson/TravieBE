using Trava.Domain.Entities;
using Trava.Domain.Interfaces.Repositories;

namespace Trava.Core.Interfaces.Repositories;

public interface IItineraryActivityRepository : IGenericRepository<ItineraryActivity>
{
    Task<string?> GetLastActivityOrderBySection(int sectionId);
}
